# 01 — What WE_TFM provides

## Role

WE_TFM sits between **vanilla transport simulation** and **Write Everywhere layouts**. It:

- Computes and caches **line lists** at buildings and stops.
- Maintains **per-route line status** components on transport lines.
- Builds **platform ↔ route** mapping at stations with multiple platforms.
- Fills **waypoint destination connection** buffers used for per-platform destination boards.
- Optionally tracks **incoming vehicle** presentation data per platform.
- Registers **PSL update groups** under namespace **`0xF463`** and invalidates caches when Write Everywhere promotes matching **builtin** route / name / vehicle groups.

Dependent mods consume this through **bridges** (C#) and/or **WE formulae** (picker category **Transport (TFM)** / key `K45::we_tfm.formulaCategory[transport]`).

## Feature maturity

**Stable — used heavily by signage-style mods**

- `GetLines` / `GetFilteredLines` / `GetLineByIndex` (building line cache)
- `GetCityLines` (line status system)
- `WE_TFM_LineStatus` on route entities
- Platform mapping and `WE_TFM_PlatformData` on platform entities
- `WE_TFM_WaypointDestinationConnections` buffers on waypoints
- PSL groups: `LineStatus`, `BuildingLines`, `PlatformMapping`, `WaypointConnections`

**Experimental — limited downstream testing**

- `GetIncomingDetailInformation` and `WE_TFM_VehicleIncomingDetailData` / order data on platforms
- PSL group: `IncomingVehicles` (`0xF4630301`)
- Vehicle path watch pipeline — not a supported public layout contract; do not build new signage on it without testing

Document experimental usage in your mod’s release notes until you have in-game coverage.

## Runtime systems (orientation)

You normally do not reference these types from your mod; they explain **when data updates**:

- **Building line cache** — TTL cache invalidated on WE route presentation events and topology rebuilds.
- **Line status** — periodic refresh; marks lines dirty on path events.
- **Platform mapping** — maps stops to platforms; resorts when connections change.
- **Waypoint connections** — rebuilds destination buffers from route topology and platform links.
- **Route / connected-route watches** — mark dirty state when paths or `ConnectedRoute` buffers update (platform reassignment).
- **Incoming vehicle** — updates detail blobs on a short interval when vehicles are dirty.

## Mod settings API

`WE_TFMData.ResetConnections` (settings UI) clears all waypoint connection buffers immediately. Route topology edits (WE PSL, route/stop ECS watches, path events) schedule the same clear after a short frame cooldown that resets on each new edit — then `WE_TFM_WaypointConnectionsSystem` rebuilds city-wide.

`WE_TFMData.ResetPlatformPlacingCache` clears **platform mapping** (`WE_TFM_PlatformData`, `WE_TFM_PlatformMappingLink`) and rescans stops; use when platform numbering/grouping is wrong after edits. It does not clear waypoint destination buffers — pair with **Reset connections** if per-platform destination boards are still stale.

## Dependencies

- **Write Everywhere** — required; WE_TFM patches WE bridges on load.
- Your mod — soft dependency only via reverse patch.