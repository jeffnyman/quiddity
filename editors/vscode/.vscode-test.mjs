import { defineConfig } from "@vscode/test-cli";

export default defineConfig({
  files: "out/test/**/*.test.js",
  // The samples, within the Quiddity repository, so that the extension finds
  // the language server built there
  workspaceFolder: "samples",
  mocha: {
    ui: "bdd",
    timeout: 180000,
  },
  launchArgs: ["--disable-extensions"],
});
