import { statSync } from "node:fs";
import { resolve } from "node:path";

/** The first argument that names a file, as a full path: the save to open, as MW5SaveEditor.exe takes it. */
export function savePath(args: readonly string[]): string | undefined {
  return args.map((arg) => resolve(arg)).find((path) => statSync(path, { throwIfNoEntry: false })?.isFile());
}
