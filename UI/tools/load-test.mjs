// Chirper & UI Restrictions for Cities: Skylines II
// Copyright (C) 2026 CityGecko
// Licensed under the GNU General Public License v3 or later. See LICENSE.

// Loads the built UI module outside the game and registers it. Every game part the module extends is checked
// against the game's own index.js (module and export, or SCSS class).
// Usage: node tools/load-test.mjs <ChirperUIRestrictions.mjs> <Cities2_Data/Content/Game/UI/index.js>
import { readFileSync } from "fs";
import { pathToFileURL } from "url";
import { resolve } from "path";
import { createRequire } from "module";

const game = readFileSync(process.argv[3], "utf8");
const moduleText = (path) => {
    const start = game.indexOf(`.add("${path}"`);
    if (start < 0) throw new Error(`the game has no module ${path}`);
    return game.slice(start, game.indexOf("}});", start));
};
const anything = () => new Proxy(function () {}, { get: (_, key) => (key === Symbol.toPrimitive ? () => "" : anything()), apply: () => anything() });
globalThis.window = globalThis;
globalThis.document ??= { currentScript: null, getElementsByTagName: () => [] };
for (const name of ["cs2/l10n", "cs2/ui", "ReactDOM"]) globalThis[name] = anything();
const React = createRequire(import.meta.url)("react");
globalThis.React = React;
// All options not ticked: everything hidden.
globalThis["cs2/api"] = { bindValue: (group, name) => `${group}.${name}`, useValue: () => false };
globalThis["cs2/modding"] = {
    getModule: (path, name) => {
        if (!moduleText(path).includes(`get ${name}()`)) throw new Error(`${path} does not export ${name}`);
        return name === "images" ? { journal: "Media/Game/Icons/Journal.svg", lifepath: "Media/Game/Icons/Lifepath.svg", chirper: "Media/Game/Icons/Chirper.svg" } : anything();
    },
};

const done = [];
let rightMenu;
let advisor;
const module = await import(pathToFileURL(resolve(process.argv[2])).href);
module.default({
    extend: (path, what, change) => {
        const text = moduleText(path);
        if (typeof what === "object") {
            // SCSS: the classes object is defined just before the module is added.
            const scss = game.slice(Math.max(0, game.indexOf(`.add("${path}"`) - 3000), game.indexOf(`.add("${path}"`));
            for (const [name, value] of Object.entries(what)) {
                if (!scss.includes(`${name}:"`)) throw new Error(`${path} has no class ${name}`);
                if (!value) throw new Error(`our class for ${name} is empty`);
                done.push(`${name}+=${value}`);
            }
        } else {
            if (!text.includes(`get ${what}()`)) throw new Error(`${path} does not export ${what}`);
            const extended = change(function () {});
            if (typeof extended !== "function") throw new Error(`extending ${what} gives no component`);
            if (what === "RightMenu") rightMenu = change;
            if (what === "useAdvisorPanelAvailable") advisor = change;
            done.push(what);
        }
    },
});
if (done.length !== 6) throw new Error(`expected 6 extensions, got ${done.length}`);
// Right menu as the game builds it (shortened): the journal and lifepath buttons go, the others stay, the menu gets the hide class.
const button = (src) => React.createElement("button", { src });
const tag = (src) => React.createElement("ui-tag", { uiTag: src, children: button(src) });
const Menu = ({ className }) => React.createElement("div", { className }, [false, React.createElement("div", { key: "c", className: "anchor" }), tag("Media/Game/Icons/Lifepath.svg"), tag("Media/Game/Icons/Journal.svg"), tag("Media/Game/Icons/Notifications.svg"), false]);
const menu = rightMenu(Menu)({ className: "game" });
const kids = React.Children.toArray(menu.props.children);
if (kids.length !== 2 || kids.some((k) => /Journal|Lifepath/.test(k.props.children?.props?.src ?? ""))) throw new Error("journal or lifepath button not filtered out");
if (!/game .+/.test(menu.props.className)) throw new Error("the menu has no hide class: " + menu.props.className);
if (advisor(() => true)() !== false) throw new Error("the advisor stays available");
done.push("journal+lifepath filtered, advisor off, menu class " + menu.props.className);
console.log("LOAD_OK", done.join(", "));
