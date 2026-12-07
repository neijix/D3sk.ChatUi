// The design tokens of spec/chat-ui.json as custom properties on the chat's root: chat.css reads
// only these, so the web chat and D3sk.ChatUi.Avalonia's ChatTheme paint from the same numbers.
import spec from "./generated/spec.js";

const T = spec.tokens;
const kebab = (name) => name.replace(/[A-Z0-9]+/g, (match) => `-${match.toLowerCase()}`);
// A palette's own keys that are not colours: its scheme and the action / brand overrides.
const NOT_CHROME = new Set(["scheme", "actions", "brands"]);

const paletteOf = (paletteId) => T.palettes.values[paletteId] || T.palettes.values[T.palettes.default];

/** Palette ids in the order Settings lists them. */
export const PALETTES = Object.freeze([...T.palettes.order]);

/** "light" or "dark" (the default) for a palette id. */
export function schemeOf(paletteId) {
  return paletteOf(paletteId).scheme === "light" ? "light" : "dark";
}

/** { name: value } for one palette: chrome colours, action and brand colours, sizes and radii. */
export function themeProperties(paletteId) {
  const palette = paletteOf(paletteId);
  const props = {};
  for (const [name, value] of Object.entries(palette)) {
    if (!NOT_CHROME.has(name)) props[`--${kebab(name)}`] = value;
  }
  for (const [name, value] of Object.entries({ ...T.actions, ...palette.actions })) props[`--${kebab(name)}`] = value;
  for (const [name, value] of Object.entries({ ...T.brands, ...palette.brands })) props[`--brand-${kebab(name)}`] = value;
  const type = T.typography;
  props["--font-small"] = `${type.small}px`;
  props["--font-body"] = `${type.body}px`;
  props["--font-heading"] = `${type.heading}px`;
  props["--font-code"] = `${type.code}px`;
  props["--line-height"] = String(type.lineHeight);
  props["--font-family"] = type.fontFamily;
  props["--mono-family"] = type.monoFamily;
  for (const [name, value] of Object.entries(T.radius)) props[`--radius-${kebab(name)}`] = `${value}px`;
  for (const [name, value] of Object.entries(T.spacing)) props[`--${kebab(name)}`] = `${value}px`;
  return props;
}

/**
 * Sets a palette on `element` (call again to switch). An unknown id gives the default. The root
 * also gets `data-scheme` and `color-scheme`; a light palette opts AgentCliBridge's chat box into
 * its own light scheme (`data-acb-scheme`, vendor/acb/palette.css), a dark one leaves it as is.
 */
export function applyTheme(element, paletteId) {
  const id = T.palettes.values[paletteId] ? paletteId : T.palettes.default;
  for (const [name, value] of Object.entries(themeProperties(id))) element.style.setProperty(name, value);
  const scheme = schemeOf(id);
  element.dataset.theme = id;
  element.dataset.scheme = scheme;
  element.style.setProperty("color-scheme", scheme);
  if (scheme === "light") element.dataset.acbScheme = "light";
  else delete element.dataset.acbScheme;
  return id;
}

/** The colour of a brand's working mark; `paletteId` picks the palette's own brand colours. */
export function brandColor(brand, paletteId) {
  const own = paletteId ? paletteOf(paletteId).brands : undefined;
  return (own && own[brand]) || T.brands[brand] || (own && own.d3skhand) || T.brands.d3skhand;
}
