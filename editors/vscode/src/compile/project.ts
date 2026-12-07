import * as fs from "node:fs";
import * as path from "node:path";
import * as crypto from "node:crypto";

/**
 * An Inform 7 project is a folder named Something.inform holding
 * Source/story.ni, a uuid.txt, and optionally Settings.plist written by the
 * Inform apps, which the language server reads for the story's format.
 * Building writes into its Build and Index folders.
 */
export interface Project {
  dir: string;
  name: string;
  source: string;
}

/** Walk up from a file or folder to the enclosing .inform folder, if any. */
export function findProjectDir(startPath: string): string | undefined {
  let p = path.resolve(startPath);
  for (let i = 0; i < 12 && p; i++) {
    if (/\.inform$/i.test(p) && fs.existsSync(path.join(p, "Source"))) {
      return p;
    }
    const parent = path.dirname(p);
    if (parent === p) {
      break;
    }
    p = parent;
  }
  return undefined;
}

/** List .inform folders directly inside a folder (one level), for a picker. */
export function listProjects(folder: string): string[] {
  try {
    return fs
      .readdirSync(folder, { withFileTypes: true })
      .filter((d) => d.isDirectory() && /\.inform$/i.test(d.name))
      .map((d) => path.join(folder, d.name))
      .filter((p) => fs.existsSync(path.join(p, "Source")));
  } catch {
    return [];
  }
}

export function loadProject(dir: string): Project {
  return {
    dir,
    name: path.basename(dir).replace(/\.inform$/i, ""),
    source: path.join(dir, "Source", "story.ni"),
  };
}

/**
 * A folder name for a story title: the title less the characters Windows,
 * macOS or Linux refuse in file names, and without the trailing dots and
 * spaces Windows drops. Empty if nothing usable is left.
 */
export function projectFolderName(title: string): string {
  return title
    .replace(/[<>:"/\\|?*\x00-\x1f]/g, "")
    .replace(/\s+/g, " ")
    .trim()
    .replace(/[. ]+$/, "");
}

/**
 * The opening of a new story: the bibliographic sentence and one room, so it
 * compiles at once. Inform text has no escape for a double quote, so any in
 * the title or author become single quotes.
 */
export function newStorySource(title: string, author: string): string {
  const clean = (s: string) => s.replace(/"/g, "'").trim();
  const byline = clean(author) ? ` by ${clean(author)}` : "";
  return `"${clean(title)}"${byline}\n\nThe Starting Room is a room.\n`;
}

/**
 * Create Title.inform inside a folder, holding Source/story.ni and uuid.txt,
 * and return the path of story.ni. The story is the given source, such as a
 * documentation example, or else the usual opening. Refuses to touch an
 * existing folder.
 */
export function createProject(
  parent: string,
  title: string,
  author: string,
  source?: string,
): string {
  const name = projectFolderName(title);
  if (!name) {
    throw new Error("The title has no characters usable in a folder name.");
  }
  const dir = path.join(parent, name + ".inform");
  if (fs.existsSync(dir)) {
    throw new Error(`${dir} already exists.`);
  }
  fs.mkdirSync(path.join(dir, "Source"), { recursive: true });
  const story = path.join(dir, "Source", "story.ni");
  fs.writeFileSync(story, source ?? newStorySource(title, author));
  fs.writeFileSync(path.join(dir, "uuid.txt"), crypto.randomUUID() + "\n");
  return story;
}
