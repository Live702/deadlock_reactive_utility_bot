/** What the content script hands the panel: the page's readable text, one block per structural unit. */
export interface Block {
  kind: 'prose' | 'heading' | 'code' | 'row' | 'markdown' | 'quote';
  /** The block's text as it sits on the page. Every offset below and in Chunk is into this string. */
  src: string;
  /** For code: csharp, typescript, typescriptreact, javascript, javascriptreact, or '' when unknown. */
  lang?: string;
  /** For a table row: where each cell sits in src. */
  cells?: { start: number; end: number }[];
  /** For a table row under a header row: the header texts. */
  header?: string[];
  /** For the header row of a table. */
  headerRow?: boolean;
}

/** A place on the page: a block and an offset into its src. */
export interface Point {
  block: number;
  offset: number;
}

export type ContentRequest =
  | { type: 'wtts-extract' }
  | { type: 'wtts-caret' }
  | { type: 'wtts-selection' }
  | { type: 'wtts-mark'; block: number; start: number; end: number; scroll: boolean }
  | { type: 'wtts-word'; block: number; start: number; end: number }
  | { type: 'wtts-set-caret'; block: number; offset: number }
  | { type: 'wtts-clear' };

export interface ExtractResult {
  blocks: Block[];
  title: string;
  url: string;
}

export interface SelectionResult {
  /** Undefined when nothing is selected or the selection is outside every block. */
  from?: Point;
  to?: Point;
}

/** From the background to the panel: what the user asked for from the page, menu or keyboard. */
export interface PanelCommand {
  type: 'wtts-command';
  action: 'begin' | 'read' | 'selection' | 'pause' | 'back' | 'forward';
  tabId?: number;
  at: number;
}
