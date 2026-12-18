# TypeScript reference cases

These cases record the selected TypeScript reference at commit `c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc`. They are observations of that reference, not claims of .NET parity or visual equivalence.

## Shared format

Each case has a case ID, revision, input, execution conditions, captured expected observations, and evidence. Record values, errors, page geometry and PDF observations only where applicable; mark everything else unavailable or unobserved. Captured assertions may express a pattern or property rather than the complete output. Do not infer unmeasured coordinates, rendered appearance or behavior from a passing assertion.

## Case ID: whitespace-schema-layout-pdf

- Revision: `c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc`.
- Input: the default `whitespaceProject()` fixture, with `schemaVersion` removed; the error probe copies this project and sets `schemaVersion` to 2. The layout uses the original project and `pdfMeasureText`.
- Environment: Node 26.3.1 on macOS, clean export of the pinned revision, with the local engine link described below.
- Captured value: validation of the input without `schemaVersion` returned `schemaVersion` 1.
- Captured error: validation with `schemaVersion` 2 threw an error matching `Unsupported report schema version`; the full message and error type were not captured.
- Captured layout geometry: width `8.267716535433072`, height `11.692913385826772`, and 2 pages. Coordinates and individual placements were not measured.
- Captured PDF observation: 1,908 bytes, beginning with `%PDF-`. The byte count describes this run only; byte-for-byte stability was not established. PDF page dimensions and visual appearance were not observed.
- Native saving and browser chart rasterization were not exercised.

Evidence: the recorded execution and complete smoke script are in `docs/reference-baseline.md`, sections “Execution and limits” and “Additional smoke test”. The layout width and height fields are defined in [runtime/engine/types.ts L176–177](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/engine/types.ts#L176-L177). Fixture construction is in [runtime/tests/fixtures/footerWhitespace.ts L1–22](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/tests/fixtures/footerWhitespace.ts#L1-L22); validation is in [runtime/engine/validation.ts L356–371](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/engine/validation.ts#L356-L371); PDF serialization is in [runtime/adapters/pdf.ts L203–210](https://github.com/LuigimonSoft/IntelligentReportsStudio/blob/c579f87c93e368b5c9b5b77b0fda58ca6ad09ddc/runtime/adapters/pdf.ts#L203-L210).

From the export root, create `pdf-smoke.mjs` with the following contents:

```js
import {whitespaceProject} from './runtime/tests/fixtures/footerWhitespace.ts';
import {compileReport,validateProject} from './runtime/engine/index.ts';
import {pdfMeasureText,pdfBytes} from './runtime/adapters/pdf.ts';
import assert from 'node:assert/strict';
const p=whitespaceProject();
delete p.schemaVersion;
assert.equal(validateProject(p).schemaVersion,1);
assert.throws(()=>validateProject({...p,schemaVersion:2}),/Unsupported report schema version/);
const layout=compileReport(p.report,p.datasets,{measureText:pdfMeasureText});
console.log(layout.width,layout.height,layout.pages.length);
const bytes=await pdfBytes(layout);
assert.equal(Buffer.from(bytes.subarray(0,5)).toString(),'%PDF-');
console.log(layout.pages.length,bytes.length,'bytes, %PDF-');
```

Run from the export root:

```sh
cd runtime
mkdir -p node_modules/@reportstudio
ln -s ../../engine node_modules/@reportstudio/mini-reports
node --permission --allow-fs-read=.. ../pdf-smoke.mjs
```

A fresh run with the added geometry output printed:

```text
8.267716535433072 11.692913385826772 2
2 1908 bytes, %PDF-
```

Other runtime versions and environments are unobserved.
