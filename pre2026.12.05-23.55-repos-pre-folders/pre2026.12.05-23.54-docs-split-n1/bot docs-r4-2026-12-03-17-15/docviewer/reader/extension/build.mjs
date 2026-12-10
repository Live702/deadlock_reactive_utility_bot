// Builds the extension into dist/ (the folder for Edge's "Load unpacked").
// With --test, also builds the verbalizer for Node into out/ so the copied VS Code tests run against it.
import { build } from 'esbuild';
import { cpSync, rmSync, mkdirSync } from 'node:fs';

const test = process.argv.includes('--test');

rmSync('dist', { recursive: true, force: true });
mkdirSync('dist', { recursive: true });
cpSync('static', 'dist', { recursive: true });

await build({
  entryPoints: { background: 'src/background.ts', panel: 'src/panel.ts', content: 'src/content.ts' },
  outdir: 'dist',
  bundle: true,
  format: 'iife',
  platform: 'browser',
  target: 'chrome116',
  // web-tree-sitter's Node branch names these; it never runs in the browser.
  external: ['fs', 'fs/promises', 'path', 'url', 'module'],
  logLevel: 'warning',
});

if (test) {
  await build({
    entryPoints: { 'verbalize/index': 'src/verbalize/index.ts' },
    outdir: 'out',
    bundle: true,
    format: 'cjs',
    platform: 'node',
    target: 'node20',
    external: ['web-tree-sitter'],
    logLevel: 'warning',
  });
}
console.log(`built dist/${test ? ' and out/' : ''}`);
