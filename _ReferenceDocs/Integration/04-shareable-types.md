# 04 — Shareable types and ECS names

Copied structs under `_BridgesToCopyToProjects/Components/Shareable/` must stay **blittable**, **explicit layout**, and **field-compatible** with WE_TFM’s originals.

## LineDescriptor

Used by building line bridge APIs. Fields include:

- `Entity`, `TransportType`, cargo/passenger flags
- `Acronym`, `Number`, `Color`, `SmallName`

Your layouts referencing line rows through formulae typically marshal this struct as the generic `T` in `GetLines<T>` / `GetFilteredLines<T>`.

## Components on entities (formula / getter names)

Common attachments (use these names in Write Everywhere component getters or via `WE_TFMComponentGetterBridge`):

- **`WE_TFM_LineStatus`** — on route entities (operation status, intervals, type flags)
- **`WE_TFM_PlatformData`** — on platform entities (numbers per type)
- **`WE_TFM_PlatformMappingLink`** — buffer on station building (route ↔ platform pairs)
- **`WE_TFM_WaypointDestinationConnections`** — buffer on waypoint entities (destination rows)
- **`WE_TFM_VehicleIncomingDetailData`** / **`WE_TFM_VehicleIncomingOrderData`** — platform / vehicle incoming UI **(experimental)**

`WE_TFMComponentGetterBridge` maps each to `TryGetComponent_*` in the copy kit.

## Enums

`LineOperationStatus`, `VehicleStatusDescription`, and related enums live in `WE_TFM/Enums/`. If your layouts use numeric casts, copy enum values or reference them through formulae instead of duplicating.

## Stability policy

- **Do not** add fields to existing shareable structs in the copy kit without bumping a documented layout version in your mod.
- Prefer **new components** for new data; coordinate with WE_TFM upstream before relying on new fields in the base mod.