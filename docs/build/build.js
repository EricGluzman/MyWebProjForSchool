// Builds the CarZone project document (.docx) from a content file.
// Usage: node build.js <content.js> <output.docx>
// The same renderer is used for the English (LTR) and Hebrew (RTL) versions.
const fs = require("fs");
const path = require("path");
const {
  Document, Packer, Paragraph, TextRun, ImageRun, Table, TableRow, TableCell,
  AlignmentType, LevelFormat, WidthType, BorderStyle, ShadingType, PageBreak,
  Header, Footer, PageNumber, Bookmark, InternalHyperlink, HeadingLevel,
  TableLayoutType, VerticalAlign, LineRuleType,
} = require("docx");

const [, , contentPath, outPath] = process.argv;
const content = require(path.resolve(contentPath));
const RTL = content.meta.rtl === true;
const FONT = "Arial";
const MONO = "Consolas";
const BLUE = "1F4E79";
const ORANGE = "C55A11";
const PAGE_W = 11906, PAGE_H = 16838, MARGIN = 1300; // A4
const CONTENT_W = PAGE_W - 2 * MARGIN; // DXA
const DIAGRAMS = path.resolve(path.dirname(path.resolve(contentPath)), "..", "diagrams");

// ---------- inline text: **bold**, `code`, and bidi splitting ----------
const HEB = /[\u0590-\u05FF]/;
// A run of Latin text: starts with a letter/digit, may contain spaces between Latin words.
const LATIN = /[A-Za-z0-9][\w.#<>\/\\\-+=:@&*'"(){}\[\]%,?!]*(?:[ ]+[A-Za-z0-9(][\w.#<>\/\\\-+=:@&*'"(){}\[\]%,?!]*)*/g;

function trimLatin(seg) {
  // Keep closing brackets/punctuation in the RTL run unless they balance an opener inside.
  let s = seg;
  for (;;) {
    const last = s[s.length - 1];
    const opens = (s.match(/\(/g) || []).length, closes = (s.match(/\)/g) || []).length;
    if (/[.,:;!?'"%-]/.test(last) && s.length > 1 && !/^\d/.test(s.slice(-2))) { s = s.slice(0, -1); continue; }
    if (last === ")" && closes > opens) { s = s.slice(0, -1); continue; }
    if ((last === "]" || last === "}") && s.indexOf(last === "]" ? "[" : "{") < 0) { s = s.slice(0, -1); continue; }
    break;
  }
  return s;
}

function bidiChunks(text) {
  // Returns [{text, rtl}] so Hebrew runs are RTL and embedded English stays LTR.
  if (!RTL) return [{ text, rtl: false }];
  const out = [];
  let i = 0;
  LATIN.lastIndex = 0;
  let m;
  while ((m = LATIN.exec(text)) !== null) {
    let seg = trimLatin(m[0]);
    if (!/[A-Za-z]/.test(seg)) { continue; } // pure numbers stay with the Hebrew text
    if (m.index > i) out.push({ text: text.slice(i, m.index), rtl: true });
    out.push({ text: seg, rtl: false });
    i = m.index + seg.length;
    LATIN.lastIndex = i;
  }
  if (i < text.length) out.push({ text: text.slice(i), rtl: true });
  return out.filter((c) => c.text.length);
}

function runs(text, base = {}) {
  const result = [];
  const parts = String(text).split(/(\*\*[^*]+\*\*|`[^`]+`)/g).filter((p) => p !== "");
  for (const part of parts) {
    let opts = { ...base };
    let t = part;
    if (part.startsWith("**") && part.endsWith("**")) { t = part.slice(2, -2); opts.bold = true; }
    if (part.startsWith("`") && part.endsWith("`")) {
      t = part.slice(1, -1);
      result.push(new TextRun({ text: t, font: MONO, size: (base.size || 22) - 2, color: "7B2C00", rightToLeft: false }));
      continue;
    }
    for (const c of bidiChunks(t)) {
      result.push(new TextRun({ ...opts, text: c.text, font: FONT, rightToLeft: c.rtl }));
    }
  }
  return result;
}

// RTL paragraphs get no explicit alignment: they then align to their start (the right side)
// in both Word and LibreOffice. An explicit "right" is read differently by the two programs.
const align = RTL ? undefined : AlignmentType.LEFT;
function para(text, opts = {}) {
  return new Paragraph({
    bidirectional: RTL,
    alignment: opts.alignment || align,
    spacing: { after: opts.after ?? 120, before: opts.before ?? 0, line: 276, lineRule: LineRuleType.AUTO },
    keepNext: opts.keepNext,
    children: runs(text, opts.run || {}),
    ...(opts.extra || {}),
  });
}

// ---------- block renderers ----------
let bookmarkCount = 0;
const tocEntries = [];

function heading(level, text, pageBreakBefore = false) {
  const id = "sec" + (++bookmarkCount);
  if (level === 1) tocEntries.push({ id, text });
  const hl = level === 1 ? HeadingLevel.HEADING_1 : level === 2 ? HeadingLevel.HEADING_2 : HeadingLevel.HEADING_3;
  const children = level === 1
    ? [new Bookmark({ id, children: runs(text) })]
    : runs(text);
  return new Paragraph({ heading: hl, bidirectional: RTL, alignment: align, pageBreakBefore, children });
}

function bulletList(items, ref, level = 0) {
  const out = [];
  for (const it of items) {
    const [text, sub] = Array.isArray(it) ? it : [it, null];
    out.push(new Paragraph({
      bidirectional: RTL, alignment: align,
      numbering: { reference: ref, level },
      spacing: { after: 60, line: 276, lineRule: LineRuleType.AUTO },
      children: runs(text),
    }));
    if (sub) out.push(...bulletList(sub, ref, level + 1));
  }
  return out;
}

const border = { style: BorderStyle.SINGLE, size: 4, color: "A6A6A6" };
const borders = { top: border, bottom: border, left: border, right: border };

function table(block) {
  const total = CONTENT_W;
  const w = block.widths.map((p) => Math.round((p / 100) * total));
  w[w.length - 1] = total - w.slice(0, -1).reduce((a, b) => a + b, 0);
  const ltrCols = block.ltrCols || [];
  const mkCell = (text, i, isHead, shade) => new TableCell({
    borders,
    width: { size: w[i], type: WidthType.DXA },
    verticalAlign: VerticalAlign.CENTER,
    shading: isHead ? { fill: block.headColor || BLUE, type: ShadingType.CLEAR, color: "auto" }
      : shade ? { fill: "F2F6FA", type: ShadingType.CLEAR, color: "auto" } : undefined,
    margins: { top: 60, bottom: 60, left: 100, right: 100 },
    children: String(text).split("\n").map((line) => {
      const ltr = !isHead && ltrCols.includes(i);
      return new Paragraph({
        bidirectional: RTL && !ltr,
        alignment: ltr ? AlignmentType.LEFT : (block.center && block.center.includes(i) ? AlignmentType.CENTER : align),
        spacing: { after: 0, line: 252, lineRule: LineRuleType.AUTO },
        children: ltr
          ? [new TextRun({ text: line.replace(/`/g, ""), font: MONO, size: 18, rightToLeft: false })]
          : runs(line, isHead ? { bold: true, color: "FFFFFF", size: 20 } : { size: 20 }),
      });
    }),
  });
  const rows = [];
  if (block.head) rows.push(new TableRow({ tableHeader: true, cantSplit: true, children: block.head.map((h, i) => mkCell(h, i, true)) }));
  block.rows.forEach((r, ri) => rows.push(new TableRow({ cantSplit: true, children: r.map((c, i) => mkCell(c, i, false, ri % 2 === 1)) })));
  return [new Table({
    width: { size: total, type: WidthType.DXA },
    columnWidths: w,
    layout: TableLayoutType.FIXED,
    visuallyRightToLeft: RTL,
    rows,
  }), new Paragraph({ spacing: { after: 120 }, children: [] })];
}

function codeBlock(block) {
  const lines = block.lines;
  return lines.map((line, i) => new Paragraph({
    bidirectional: false,
    alignment: AlignmentType.LEFT,
    shading: { fill: "F3F3F3", type: ShadingType.CLEAR, color: "auto" },
    border: {
      left: { style: BorderStyle.SINGLE, size: 18, color: ORANGE, space: 6 },
      ...(i === 0 ? { top: { style: BorderStyle.SINGLE, size: 2, color: "F3F3F3", space: 2 } } : {}),
      ...(i === lines.length - 1 ? { bottom: { style: BorderStyle.SINGLE, size: 2, color: "F3F3F3", space: 2 } } : {}),
    },
    indent: { left: 120 },
    spacing: { after: i === lines.length - 1 ? 160 : 0, line: 240, lineRule: LineRuleType.AUTO },
    keepLines: true,
    keepNext: i < lines.length - 1 && lines.length < 25,
    children: [new TextRun({ text: line === "" ? " " : line, font: MONO, size: 17, rightToLeft: false })],
  }));
}

function note(block) {
  const colors = { tip: ["E2EFDA", "548235"], warn: ["FCE4D6", "C00000"], info: ["DEEAF6", BLUE] };
  const [fill, line] = colors[block.kind || "info"];
  const side = RTL ? "right" : "left";
  const mk = (children, first, last) => new Paragraph({
    bidirectional: RTL, alignment: align,
    shading: { fill, type: ShadingType.CLEAR, color: "auto" },
    border: { [side]: { style: BorderStyle.SINGLE, size: 24, color: line, space: 8 } },
    indent: { [side]: 160 },
    spacing: { before: first ? 80 : 0, after: last ? 200 : 40, line: 276, lineRule: LineRuleType.AUTO },
    keepNext: !last,
    children,
  });
  const out = [];
  const lines = Array.isArray(block.text) ? block.text : [block.text];
  if (block.title) out.push(mk(runs(block.title, { bold: true, color: line }), true, false));
  lines.forEach((l, i) => out.push(mk(runs(l), !block.title && i === 0, i === lines.length - 1)));
  return out;
}

function pngSize(file) {
  const b = fs.readFileSync(file);
  return { w: b.readUInt32BE(16), h: b.readUInt32BE(20), data: b };
}

function image(block) {
  const file = path.join(DIAGRAMS, block.src);
  const { w, h, data } = pngSize(file);
  const maxW = (block.width || 6.2) * 96, maxH = 8.2 * 96;
  let width = maxW, height = (h / w) * maxW;
  if (height > maxH) { height = maxH; width = (w / h) * maxH; }
  return [
    new Paragraph({ alignment: AlignmentType.CENTER, keepNext: true, spacing: { before: 120, after: 60 },
      children: [new ImageRun({ type: "png", data, transformation: { width: Math.round(width), height: Math.round(height) },
        altText: { title: block.caption || block.src, description: block.caption || block.src, name: block.src } })] }),
    new Paragraph({ bidirectional: RTL, alignment: AlignmentType.CENTER, spacing: { after: 200 },
      children: runs(block.caption || "", { italics: true, size: 19, color: "595959" }) }),
  ];
}

function render(blocks) {
  const out = [];
  let firstH1 = true;
  for (const b of blocks) {
    switch (b.t) {
      case "h1":
        out.push(heading(1, b.text, !firstH1));
        firstH1 = false; break;
      case "h2": out.push(heading(2, b.text)); break;
      case "h3": out.push(heading(3, b.text)); break;
      case "p": out.push(para(b.text, b)); break;
      case "bullets": out.push(...bulletList(b.items, "bullets")); break;
      case "numbers": out.push(...bulletList(b.items, "num" + (b.list || 1))); break;
      case "table": out.push(...table(b)); break;
      case "code": out.push(...codeBlock(b)); break;
      case "note": out.push(...note(b)); break;
      case "img": out.push(...image(b)); break;
      case "pb": out.push(new Paragraph({ children: [new PageBreak()] })); break;
      default: throw new Error("Unknown block " + b.t);
    }
  }
  return out;
}

// ---------- cover + table of contents ----------
function cover(meta) {
  const c = (text, opts) => para(text, { alignment: AlignmentType.CENTER, ...opts });
  return [
    new Paragraph({ spacing: { before: 2200 }, children: [] }),
    c(meta.kicker, { run: { size: 24, color: ORANGE, bold: true }, after: 200 }),
    c(meta.title, { run: { size: 72, bold: true, color: BLUE }, after: 120 }),
    c(meta.subtitle, { run: { size: 32, color: "404040" }, after: 600 }),
    new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 600 },
      border: { bottom: { style: BorderStyle.SINGLE, size: 12, color: ORANGE, space: 1 } }, children: [] }),
    ...meta.coverLines.map((l) => c(l, { run: { size: 24 }, after: 100 })),
    new Paragraph({ children: [new PageBreak()] }),
  ];
}

function toc(meta) {
  const out = [new Paragraph({ heading: HeadingLevel.HEADING_1, bidirectional: RTL, alignment: align, children: runs(meta.tocTitle) })];
  tocEntries.forEach((e) => {
    out.push(new Paragraph({
      bidirectional: RTL, alignment: align, spacing: { after: 80 },
      children: [new InternalHyperlink({ anchor: e.id, children: runs(e.text, { color: BLUE, size: 23 }) })],
    }));
  });
  out.push(para(meta.tocNote, { run: { italics: true, size: 18, color: "7F7F7F" }, before: 200 }));
  out.push(new Paragraph({ children: [new PageBreak()] }));
  return out;
}

// ---------- document ----------
const body = render(content.blocks); // fills tocEntries
const numberingLevels = (fmt) => [0, 1, 2].map((level) => ({
  level, format: fmt === "bullet" ? LevelFormat.BULLET : LevelFormat.DECIMAL,
  text: fmt === "bullet" ? ["•", "◦", "▪"][level] : `%${level + 1}.`,
  alignment: AlignmentType.LEFT,
  style: { paragraph: { indent: { left: 500 + level * 400, hanging: 300 } } },
}));

const doc = new Document({
  creator: "CarZone",
  title: content.meta.title + " - " + content.meta.subtitle,
  styles: {
    default: { document: { run: { font: FONT, size: 22 } } },
    paragraphStyles: [
      { id: "Heading1", name: "Heading 1", basedOn: "Normal", next: "Normal", quickFormat: true,
        run: { font: FONT, size: 34, bold: true, color: BLUE },
        paragraph: { spacing: { before: 120, after: 200 }, keepNext: true, outlineLevel: 0,
          border: { bottom: { style: BorderStyle.SINGLE, size: 8, color: ORANGE, space: 4 } } } },
      { id: "Heading2", name: "Heading 2", basedOn: "Normal", next: "Normal", quickFormat: true,
        run: { font: FONT, size: 27, bold: true, color: BLUE },
        paragraph: { spacing: { before: 280, after: 120 }, keepNext: true, outlineLevel: 1 } },
      { id: "Heading3", name: "Heading 3", basedOn: "Normal", next: "Normal", quickFormat: true,
        run: { font: FONT, size: 23, bold: true, color: ORANGE },
        paragraph: { spacing: { before: 200, after: 80 }, keepNext: true, outlineLevel: 2 } },
    ],
  },
  numbering: {
    config: [
      { reference: "bullets", levels: numberingLevels("bullet") },
      ...[1, 2, 3, 4, 5, 6, 7, 8, 9].map((n) => ({ reference: "num" + n, levels: numberingLevels("num") })),
    ],
  },
  sections: [{
    properties: { page: { size: { width: PAGE_W, height: PAGE_H }, margin: { top: MARGIN, bottom: MARGIN, left: MARGIN, right: MARGIN } }, titlePage: true },
    headers: {
      default: new Header({ children: [new Paragraph({ bidirectional: RTL, alignment: RTL ? undefined : AlignmentType.RIGHT,
        children: runs(content.meta.header, { size: 18, color: "7F7F7F" }) })] }),
      first: new Header({ children: [] }),
    },
    footers: {
      default: new Footer({ children: [new Paragraph({ alignment: AlignmentType.CENTER, children: [
        new TextRun({ children: [PageNumber.CURRENT], font: FONT, size: 18, color: "7F7F7F" }),
        new TextRun({ text: " / ", font: FONT, size: 18, color: "7F7F7F" }),
        new TextRun({ children: [PageNumber.TOTAL_PAGES], font: FONT, size: 18, color: "7F7F7F" }),
      ] })] }),
      first: new Footer({ children: [] }),
    },
    children: [...cover(content.meta), ...toc(content.meta), ...body],
  }],
});

Packer.toBuffer(doc).then((buf) => { fs.writeFileSync(outPath, buf); console.log("Wrote", outPath); });
