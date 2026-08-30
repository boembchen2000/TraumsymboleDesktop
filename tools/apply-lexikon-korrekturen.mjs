import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const scriptDirectory = path.dirname(fileURLToPath(import.meta.url));
const projectDirectory = path.dirname(scriptDirectory);
const correctionsPath = path.join(scriptDirectory, "traumsymbole-korrekturen.json");
const lexiconPath = path.join(projectDirectory, "wwwroot", "data", "traumsymbole.json");

const corrections = JSON.parse(fs.readFileSync(correctionsPath, "utf8"));
const entries = JSON.parse(fs.readFileSync(lexiconPath, "utf8"));

function findAll(symbol) {
  return entries
    .map((entry, index) => ({ entry, index }))
    .filter(({ entry }) => entry.symbol === symbol);
}

for (const [oldSymbol, newSymbol] of Object.entries(corrections.renames)) {
  const oldMatches = findAll(oldSymbol);
  const newMatches = findAll(newSymbol);

  if (oldMatches.length === 1 && newMatches.length === 0) {
    oldMatches[0].entry.symbol = newSymbol;
  } else if (oldMatches.length === 0 && newMatches.length === 1) {
    // Bereits angewendet; dadurch bleibt das Werkzeug wiederholt ausführbar.
  } else {
    throw new Error(`Umbenennung ${oldSymbol} -> ${newSymbol} ist nicht eindeutig.`);
  }
}

for (const symbol of corrections.remove) {
  for (let index = entries.length - 1; index >= 0; index -= 1) {
    if (entries[index].symbol === symbol) {
      entries.splice(index, 1);
    }
  }
}

for (const correction of corrections.entries) {
  const matches = findAll(correction.symbol);
  if (matches.length > 1) {
    throw new Error(`Begriff ${correction.symbol} ist mehrfach vorhanden.`);
  }

  if (matches.length === 1) {
    Object.assign(matches[0].entry, correction);
  } else {
    entries.push(correction);
  }
}

const duplicates = [...new Set(
  entries
    .map((entry) => entry.symbol)
    .filter((symbol, index, all) => all.indexOf(symbol) !== index),
)];
if (duplicates.length > 0) {
  throw new Error(`Doppelte Begriffe: ${duplicates.join(", ")}`);
}

const collator = new Intl.Collator("de-DE", { sensitivity: "base", numeric: true });
entries.sort((left, right) => collator.compare(left.symbol, right.symbol));

fs.writeFileSync(lexiconPath, `${JSON.stringify(entries)}\n`, "utf8");
console.log(`Korrekturen ${corrections.version} angewendet: ${entries.length} Begriffe.`);
