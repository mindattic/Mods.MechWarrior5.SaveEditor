/** Line glyphs on a 16 x 16 grid, the Glyph.* geometries of MechWarrior5.Shared.Wpf's Base.xaml. */
const glyphs = {
  company: "M2,14 L8,2 L14,14 Z M8,6 L5,12 L11,12 Z",
  mech: "M5,1 H11 V4 H13 V8 H11 V10 L13,15 H10 L8,11 L6,15 H3 L5,10 V8 H3 V4 H5 Z",
  inventory: "M1,4 L8,1 L15,4 V12 L8,15 L1,12 Z M1,4 L8,7 L15,4 M8,7 V15",
  pilot: "M8,1 A3.5,3.5 0 1 1 7.99,1 Z M2,15 C2,10 5,8.5 8,8.5 C11,8.5 14,10 14,15 Z",
  faction: "M3,1 V15 M3,2 H13 L10.5,5.5 L13,9 H3",
  open: "M1,3 H6 L8,5 H15 V14 H1 Z",
  save: "M2,1 H12 L15,4 V15 H1 V1 Z M4,1 V5 H11 V1 M4,9 H12 V15 H4 Z",
  search: "M6.5,1 A5.5,5.5 0 1 1 6.49,1 Z M10.5,10.5 L15,15",
  check: "M2,8 L6,12 L14,3",
  close: "M2,2 L14,14 M14,2 L2,14",
  minimize: "M2,12 H14",
  maximize: "M2,2 H14 V14 H2 Z",
  repair: "M10,1 A4,4 0 0 0 6,6 L1,11 L1,14 L4,14 L9,9 A4,4 0 0 0 14,4 L11,6 L9,5 L9.5,2 Z",
  trash: "M2,4 H14 M6,4 V2 H10 V4 M3.5,4 L4.5,15 H11.5 L12.5,4",
  reset: "M3,8 A5,5 0 1 0 5,4 M5,1 V4.5 H1.5",
  plus: "M8,2 V14 M2,8 H14",
  snowflake: "M8,1 V15 M2,4.5 L14,11.5 M2,11.5 L14,4.5 M6,2 L8,4 L10,2 M6,14 L8,12 L10,14",
  link: "M6,10 L10,6 M7,4 L9,2 A3,3 0 0 1 14,7 L12,9 M9,12 L7,14 A3,3 0 0 1 2,9 L4,7",
  restore: "M2,5 H11 V14 H2 Z M5,5 V2 H14 V11 H11",
} as const;

export type GlyphName = keyof typeof glyphs;

export interface GlyphProps {
  readonly name: GlyphName;
  /** Width and height in px. Default 14. */
  readonly size?: number;
}

/** A line glyph in the text colour around it; decoration only, so the control holding it carries the name. */
export function Glyph({ name, size = 14 }: GlyphProps) {
  return (
    <svg className="hud-glyph" viewBox="0 0 16 16" width={size} height={size} aria-hidden="true">
      <path d={glyphs[name]} />
    </svg>
  );
}
