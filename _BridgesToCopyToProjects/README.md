# WE Transport Formula Module — bridge copy kit

This folder contains **stubs and shareable structs** so other mods can call WE_TFM without referencing `WE_TFM.dll`.

**Player-oriented overview:** [WE_TFM/README.md](../WE_TFM/README.md)

**Full integration guide:** [_ReferenceDocs/Integration/README.md](../_ReferenceDocs/Integration/README.md)

## What to copy

- **`Components/Shareable/`** — blittable mirrors of TFM ECS structs (`LineDescriptor`, platform data, connection buffers, etc.). Field order is part of the contract; do not reorder or rename.
- **`WE_TFMBridge/`** — reverse-patch stubs (`WE_TFMLineStatusBridge`, `WE_TFMBuildingLineCacheBridge`, `WE_TFMPlatformMappingBridge`, `WE_TFMIncomingVehicleBridge`, `WE_TFMComponentGetterBridge`) plus `Patcher` helpers.

For **PSL update group ids**, copy or reverse-patch `WE_TFM/Bridge/WE_TFMUpdateGroupsBridge.cs` from the main WE_TFM project (not duplicated in this kit yet).

## Usage

1. Copy both folders into your mod repo and align namespaces with your project.
2. Run the **Patcher** during mod load (after Write Everywhere patches).
3. Call methods on **your** stub types, or use Write Everywhere formulae registered by WE_TFM under **`K45::we_tfm.formulaCategory[transport]`**.

See [02-bridge-setup.md](../_ReferenceDocs/Integration/02-bridge-setup.md) for failure modes and [04-shareable-types.md](../_ReferenceDocs/Integration/04-shareable-types.md) for type details.