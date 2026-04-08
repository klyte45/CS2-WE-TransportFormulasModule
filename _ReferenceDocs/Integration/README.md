# WE_TFM integration — module maker reference

This folder documents how **other mods** use the **WE Transport Formula Module** without a hard dependency on `WE_TFM.dll`.

The pattern matches Write Everywhere: **stub types in your assembly**, **Harmony ReversePatch** at runtime, and **shareable blittable structs** copied into your repo so layouts and C# agree on memory layout.

## When you need this

- You ship **Write Everywhere layouts** that show **lines, platforms, or destinations** at stations — depend on WE_TFM and call its bridges or formulae.
- You only need **vanilla WE builtins** (route number, color, etc.) — you may not need WE_TFM unless your signage mod already references TFM bridges or components.
- You add **custom WE formulae** in your mod but read TFM **components** on entities — copy shareable structs and use `WE_TFMComponentGetterBridge` or the documented component getter names.

## Document index

- [01-what-tfm-provides.md](01-what-tfm-provides.md) — features, maturity (stable vs experimental), runtime systems
- [02-bridge-setup.md](02-bridge-setup.md) — copy kit, reverse patch, bridge catalog
- [03-formulae-and-psl.md](03-formulae-and-psl.md) — TFM formula category, update groups (`0xF463`), layouts
- [04-shareable-types.md](04-shareable-types.md) — `LineDescriptor`, ECS components, layout typing

## Hard rules

1. **Do not** add a project reference to `WE_TFM.dll`. Use `_BridgesToCopyToProjects/` stubs and patchers.
2. **Do not** change field order or names in copied **Shareable** structs; add new structs for new data.
3. Require **Write Everywhere** and **WE_TFM** enabled; fail soft (warn, skip features) if reverse patch cannot find bridge types.
4. For **PSL**, read Write Everywhere’s [Pseudo-Static Layouts](https://github.com/klyte45/CS2-WriteEverywhere/tree/master/_ReferenceDocs/PseudoStaticLayouts) docs first. TFM adds **namespace `0xF463`** groups and listens to WE route/name/vehicle refresh events to invalidate caches.
5. Treat **incoming vehicle** APIs and `IncomingVehicles` PSL group as **experimental** until your mod tests them in-game.

## Copy kit location

[`_BridgesToCopyToProjects/`](../../_BridgesToCopyToProjects/) — bridge static classes, generic patcher helpers, and shareable component mirrors.

WE_TFM registers its PSL update groups and formulae when it successfully reverse-patches Write Everywhere’s update-group bridge. Older Write Everywhere builds without subscribe APIs still work; cache invalidation falls back to timers.