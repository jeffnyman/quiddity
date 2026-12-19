#!/usr/bin/env python3
"""Brings the Inform 6 documentation Cosm includes up to its newest release.

The documentation is kept, unmodified, in upstream/inform6-documentation, one folder for
each zip a release of its source attaches (dm4-remix.zip makes dm4-remix, and so on), and
documentation.json there records the release (tag and commit) it was taken from. This finds
the newest release, and if it is not the one recorded, replaces the folders with that
release's zips, unpacked, and records it.

    tools/inform6-documentation/update.py            update if there is a newer release
    tools/inform6-documentation/update.py --force    take the newest release again

Prints a line if it updated, as "documentation v1.0.0 -> v1.1.0", and nothing else if not.
Uses GITHUB_TOKEN, if it is set, for GitHub's API.
"""

import io
import json
import os
import shutil
import sys
import urllib.parse
import urllib.request
import zipfile

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..")
FOLDER = os.path.join(ROOT, "upstream", "inform6-documentation")
PIN = os.path.join(FOLDER, "documentation.json")


def fetch(url):
    headers = {"User-Agent": "quiddity-inform6-documentation"}
    if "api.github.com" in url and os.environ.get("GITHUB_TOKEN"):
        headers["Authorization"] = "Bearer " + os.environ["GITHUB_TOKEN"]
    with urllib.request.urlopen(urllib.request.Request(url, headers=headers), timeout=120) as response:
        return response.read()


def main():
    force = "--force" in sys.argv[1:]
    with open(PIN, encoding="utf-8") as f:
        pin = json.load(f)
    host, project = pin["source"].split(":", 1)
    if host != "github":
        raise ValueError("unknown source: " + pin["source"])
    api = "https://api.github.com/repos/" + project
    release = json.loads(fetch(api + "/releases/latest"))
    tag = release["tag_name"]
    if tag == pin.get("tag") and not force:
        return
    commit = json.loads(fetch(api + "/commits/" + urllib.parse.quote(tag)))["sha"]
    assets = {a["name"]: a["browser_download_url"] for a in release["assets"]}
    unpacked = {}
    for name in pin["assets"]:
        if name not in assets:
            raise ValueError(f"release {tag} has no {name}")
        folder = os.path.splitext(name)[0]
        with zipfile.ZipFile(io.BytesIO(fetch(assets[name]))) as archive:
            files = {}
            for info in archive.infolist():
                if info.is_dir():
                    continue
                parts = info.filename.split("/")
                # Each zip holds one folder, named like the zip
                if len(parts) < 2 or parts[0] != folder or ".." in parts:
                    raise ValueError(f"{name}: {info.filename} is not in {folder}/")
                files["/".join(parts[1:])] = archive.read(info)
        if "index.html" not in files:
            raise ValueError(f"{name} has no {folder}/index.html")
        unpacked[folder] = files
    for folder, files in unpacked.items():
        target = os.path.join(FOLDER, folder)
        if os.path.isdir(target):
            shutil.rmtree(target)
        for path, data in sorted(files.items()):
            full = os.path.join(target, *path.split("/"))
            os.makedirs(os.path.dirname(full), exist_ok=True)
            with open(full, "wb") as f:
                f.write(data)
    old = pin.get("tag") or "none"
    pin["tag"], pin["commit"] = tag, commit
    with open(PIN, "w", encoding="utf-8", newline="\n") as f:
        json.dump(pin, f, indent=2)
        f.write("\n")
    if old != tag:
        print(f"documentation {old} -> {tag}")


if __name__ == "__main__":
    main()
