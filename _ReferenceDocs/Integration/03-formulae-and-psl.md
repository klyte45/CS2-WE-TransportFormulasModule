# 03 — Formulae and PSL update groups

## TFM-owned namespace

WE_TFM owns PSL namespace **`0xF463`**. Do not register your own groups under `0xF463`.

Constants (hex keys are also picker locale keys):

- `0xF4630101` — **LineStatus** — city line lists and per-route status reads
- `0xF4630102` — **BuildingLines** — stop/building line cache
- `0xF4630201` — **PlatformMapping** — platform numbering / mapping rebuilds
- `0xF4630202` — **WaypointConnections** — destination connection buffers
- `0xF4630301` — **IncomingVehicles** — incoming vehicle detail **(experimental)**

`WE_TFMUpdateGroupsBridge.GetUpdateGroupIds()` exposes the same ids by name for reverse-patch consumers.

## Suggested layout membership

Use **`updateGroup`** on Write Everywhere text items (see WE layout XML docs) so PSL freezes until TFM refreshes the matching group:

- Boards listing **lines at this stop** → `BuildingLines` (prefer **entity-scoped** refresh: layouts whose `TargetEntity` is the station/building owner; TFM walks owner chain from stops).
- **City-wide line tables** → `LineStatus`
- **Per-platform destination rows** → `WaypointConnections` (often with `PlatformMapping` on the same item if you read cache version)
- **Next train / occupancy** → `IncomingVehicles` only after you validate in-game **(experimental)**

You may list multiple groups on one item; unfreeze happens when **any** listed group fires.

## How TFM refreshes groups

On load, WE_TFM registers groups and **subscribes** to selected Write Everywhere builtin promotions (route number/color, waypoints, destination, display name, vehicle family mask). Subscribers mark internal caches dirty and rebuild; **after** data is updated, TFM calls `RefreshGroup` for its own ids.

If the installed WE build lacks `SubscribeUpdateGroupRefresh`, TFM logs once and relies on **timers** and route watches — same as pre-PSL behavior.

## Integrating your mod’s own PSL groups

Follow Write Everywhere’s [04-registering-groups.md](https://github.com/klyte45/CS2-WriteEverywhere/blob/master/_ReferenceDocs/PseudoStaticLayouts/04-registering-groups.md) for **your** namespace. Use TFM groups only for data TFM owns; call `RefreshGroup` yourself only for **your** ids when **your** settings change.

Do not call `RefreshGroup` on WE system-protected ids (`0x00000XXX`); the WE bridge blocks them.

## Formula ↔ group hints

Registered TFM methods (see `WE_TFM/BuiltinFn/`) carry suggested `RequiredUpdateGroups`:

- `GetCityLines` → `LineStatus`
- Building line getters → `BuildingLines`
- `GetCacheVersion` → `PlatformMapping` + `WaypointConnections`
- `GetIncomingDetailInformation` → `IncomingVehicles` **(experimental)**

Use WE’s formula suggestion UI to union groups onto items, or set `updateGroup` explicitly in layout XML for stable, reviewable layouts.