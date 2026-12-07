// The palettes as the web chat applies them: chrome colours, the optional light scheme and the
// per-palette action / brand overrides of spec/chat-ui.json.
import { test } from "node:test";
import assert from "node:assert/strict";
import { Window } from "happy-dom";
import { PALETTES, applyTheme, brandColor, schemeOf, themeProperties } from "../src/theme.js";

const rootOf = () => new Window({ url: "http://localhost/" }).document.createElement("div");

test("The palette list ends with the light one", () => {
  assert.deepEqual([...PALETTES], ["teal", "slate", "midnight", "ocean", "forest", "dusk", "light"]);
  assert.equal(schemeOf("light"), "light");
  assert.equal(schemeOf("teal"), "dark");
  assert.equal(schemeOf("nope"), "dark");
});

test("A palette's own keys are never custom properties", () => {
  const props = themeProperties("light");
  assert.ok(!("--scheme" in props) && !("--actions" in props) && !("--brands" in props));
  assert.equal(props["--bg"], "#ffffff");
});

test("applyTheme('light') sets the light scheme and the overridden action colours", () => {
  const root = rootOf();
  assert.equal(applyTheme(root, "light"), "light");
  assert.equal(root.dataset.scheme, "light");
  assert.equal(root.dataset.acbScheme, "light");
  assert.equal(root.style.getPropertyValue("color-scheme"), "light");
  assert.equal(root.style.getPropertyValue("--accent"), "#2b6cb0");
  assert.equal(root.style.getPropertyValue("--danger"), "#c62828");
  assert.equal(root.style.getPropertyValue("--ok"), "#2a7230");
  assert.equal(root.style.getPropertyValue("--warning"), "#8a5c00");
  assert.equal(root.style.getPropertyValue("--code-text"), "#7a4e00");
  assert.equal(root.style.getPropertyValue("--error-text"), "#b3261e");
  assert.equal(root.style.getPropertyValue("--brand-grok"), "#1f2328");
});

test("Switching back to a dark palette restores the dark scheme and colours", () => {
  const root = rootOf();
  applyTheme(root, "light");
  applyTheme(root, "slate");
  assert.equal(root.dataset.scheme, "dark");
  assert.equal(root.dataset.acbScheme, undefined);
  assert.equal(root.style.getPropertyValue("color-scheme"), "dark");
  assert.equal(root.style.getPropertyValue("--code-text"), "#d9b97c");
  assert.equal(root.style.getPropertyValue("--brand-grok"), "#e8edf0");
});

test("brandColor reads the palette's override, else the shared brand colour", () => {
  assert.equal(brandColor("grok"), "#e8edf0");
  assert.equal(brandColor("grok", "light"), "#1f2328");
  assert.equal(brandColor("gemini", "teal"), "#9b72cb");
});
