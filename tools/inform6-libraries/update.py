#!/usr/bin/env python3
"""Brings the Inform 6 libraries Quiddity includes up to their newest releases.

The libraries are kept, unmodified, in upstream/inform6-libraries, each in its own folder,
and libraries.json there records the release (tag and commit) each was taken from. This
finds each library's newest release, and if it is not the one recorded, replaces the
library's files with that release's and records it.

    tools/inform6-libraries/update.py            update any library with a newer release
    tools/inform6-libraries/update.py --force    take every library's newest release again

Prints a line for each library updated, as "standard 6.12.7 -> 6.12.8", and nothing else
if none was. Uses GITHUB_TOKEN, if it is set, for GitHub's API.
"""

import fnmatch
import io
import json
import os
import re
import shutil
import sys
import tarfile
import urllib.parse
import urllib.request

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..")
LIBRARIES = os.path.join(ROOT, "upstream", "inform6-libraries")
PINS = os.path.join(LIBRARIES, "libraries.json")


def fetch(url):
    headers = {"User-Agent": "quiddity-inform6-libraries"}
    if "api.github.com" in url and os.environ.get("GITHUB_TOKEN"):
        headers["Authorization"] = "Bearer " + os.environ["GITHUB_TOKEN"]
    with urllib.request.urlopen(urllib.request.Request(url, headers=headers), timeout=120) as response:
        return response.read()


def newest(library):
    """The newest release of a library: its tag and commit, and the URL of its archive."""
    host, project = library["source"].split(":", 1)
    if host == "gitlab":
        api = "https://gitlab.com/api/v4/projects/" + urllib.parse.quote(project, safe="")
        tags = json.loads(fetch(api + "/repository/tags?per_page=100"))
        pattern = re.compile(library["tags"])
        releases = [t for t in tags if pattern.fullmatch(t["name"])]
        best = max(releases, key=lambda t: [int(n) for n in re.findall(r"\d+", t["name"])])
        return best["name"], best["commit"]["id"], api + "/repository/archive.tar.gz?sha=" + urllib.parse.quote(best["name"])
    if host == "github":
        api = "https://api.github.com/repos/" + project
        tag = json.loads(fetch(api + "/releases/latest"))["tag_name"]
        commit = json.loads(fetch(api + "/commits/" + urllib.parse.quote(tag)))["sha"]
        return tag, commit, api + "/tarball/" + urllib.parse.quote(tag)
    raise ValueError("unknown source: " + library["source"])


def install(key, library, archive):
    """Replaces a library's folder with the files of a release's archive it keeps."""
    folder = os.path.join(LIBRARIES, key)
    kept = {}
    with tarfile.open(fileobj=io.BytesIO(archive), mode="r:gz") as tar:
        for member in tar.getmembers():
            if not member.isfile():
                continue
            within = member.name.split("/", 1)[1] if "/" in member.name else member.name
            if any(fnmatch.fnmatchcase(within, pattern) for pattern in library["files"]):
                name = os.path.basename(within)
                if name in kept:
                    raise ValueError(f"{key}: two files are named {name}")
                kept[name] = tar.extractfile(member).read()
    for wanted in library["files"]:
        if not any(fnmatch.fnmatchcase(name, os.path.basename(wanted)) for name in kept):
            raise ValueError(f"{key}: the release has nothing matching {wanted}")
    if os.path.isdir(folder):
        shutil.rmtree(folder)
    os.makedirs(folder)
    for name, data in sorted(kept.items()):
        with open(os.path.join(folder, name), "wb") as f:
            f.write(data)


def main():
    force = "--force" in sys.argv[1:]
    with open(PINS, encoding="utf-8") as f:
        pins = json.load(f)
    for key, library in pins.items():
        tag, commit, archive = newest(library)
        if tag == library.get("tag") and not force:
            continue
        install(key, library, fetch(archive))
        print(f"{key} {library.get('tag') or 'none'} -> {tag}")
        library["tag"], library["commit"] = tag, commit
    with open(PINS, "w", encoding="utf-8", newline="\n") as f:
        json.dump(pins, f, indent=2)
        f.write("\n")


if __name__ == "__main__":
    main()
