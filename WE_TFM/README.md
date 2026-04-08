# WE Transport Formula Module (WE_TFM)

**WE_TFM** is a companion mod for [Write Everywhere](https://github.com/klyte45/CS2-WriteEverywhere). It is **not** a standalone signs or content pack. You usually install it because another mod lists it as a dependency (for example **Station Signage** or similar transport-layout mods).

Those mods use Write Everywhere layouts and formulae; WE_TFM supplies **live public-transport data** (lines at a stop, platform numbering, connection lists, line health) and keeps that data reasonably fresh when you edit routes, colors, names, or platform assignments.

## Requirements

- **Cities: Skylines II**
- **Write Everywhere** — must be enabled and loaded before WE_TFM.
- The **content mod** you care about (signage, station boards, etc.) — follow that mod’s install instructions; it will tell you to enable WE_TFM when needed.

If Write Everywhere is missing or disabled, WE_TFM logs a warning and most features will not run.

## What it does (in plain terms)

WE_TFM runs in the background and maintains **caches and ECS components** that mirror transport state:

- Which **lines serve a building or stop**, with number, color, and type.
- **City-wide line lists** filtered by transport type and cargo/passenger flags, plus coarse **operation status** per line.
- **Multi-platform stations**: which routes use which platform, platform indices per transport type, and **destination connection lists** along each line’s waypoints.
- Hooks into Write Everywhere **Pseudo-Static Layouts (PSL)** so signs can **freeze** expensive formulae and **unfreeze** when routes, names, colors, topology, or platform assignments change (see Write Everywhere’s PSL docs for the general idea).

Timers still run as a safety net; route and platform changes also trigger targeted rebuilds when possible.

## Main features

**Line and stop data (widely used by dependent mods)**

- **Building / stop line lists** — lines connected to a stop or building (optional walk up the owner chain).
- **Filtered / sorted line lists** — by line type string, sort order, and index access for board rows.
- **City line catalog** — all lines of a given `TransportType` with cargo/passenger filters.
- **Per-line status** — operating / inactive / no vehicles / low usage style signals attached to route entities.

**Stations and platforms (used heavily where layouts show per-platform destinations)**

- **Platform mapping** — links routes to platform entities at a station building.
- **Waypoint destination connections** — for each stop along a line, which destinations appear on which platforms.
- **Cache version** — a monotonic counter layouts can use to detect mapping rebuilds.

**Experimental / lightly tested in downstream mods**

Treat these as **best-effort** until your target mod documents them:

- **Incoming vehicle detail** — distance, occupancy hints, and status text for “next train” style boards. Barely exercised in Station Signage today; APIs and PSL group `IncomingVehicles` may still move.
- **Vehicle dirty / path watch pipeline** — internal signaling for incoming data; prefer not to build new layouts only on this path without testing in-game.

If a feature is experimental, expect occasional stale UI until you reopen a tool, reload, or use the reset option below.

## In-game options

In the mod settings entry for **WE Transport Formula Module**:

- **Reset connections** — forces a rebuild of platform / waypoint destination data (same family of data as the internal “topology changed” path). Use if signs look wrong after heavy line or platform edits.
- **Reset platform placing cache** — clears platform ↔ stop mapping and rescans platforms from scratch. Use if platform numbers or grouping look wrong after moving or attaching stops.

## For players troubleshooting

1. Confirm **Write Everywhere** and **WE_TFM** are both enabled in the content manager.
2. Confirm the **dependent mod** (signage, etc.) is enabled and its version matches what the author expects.
3. After large line or platform changes, try **Reset connections** once before reporting a bug.
4. If only one board stays wrong, note whether it is **line list**, **destinations per platform**, or **incoming train** text — those use different pipelines (experimental incoming is the last).

## For mod authors (short)

Do **not** reference `WE_TFM.dll` at compile time. Copy bridge stubs and shareable structs from `_BridgesToCopyToProjects/`, reverse-patch at runtime (same pattern as Write Everywhere bridges), and optionally declare TFM **PSL update groups** on layouts so signs stay in sync.

Full integration guide (bridges, formulae, update group ids, shareable layouts):

- `_ReferenceDocs/Integration/README.md`

Write Everywhere PSL concepts and WE-side groups:

- [Pseudo-Static Layouts (PSL) reference](https://github.com/klyte45/CS2-WriteEverywhere/tree/master/_ReferenceDocs/PseudoStaticLayouts)