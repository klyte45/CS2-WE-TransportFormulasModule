# 02 — Bridge setup (soft dependency)

## Copy into your project

1. Copy **`_BridgesToCopyToProjects/Components/Shareable/`** into your project (keep struct layout identical; fix namespace to match your mod).
2. Copy **`_BridgesToCopyToProjects/WE_TFMBridge/`** (stubs + `Patcher` / `PatchGenericMethod`).
3. Wire **`Patcher`** into your Harmony bootstrap **after** you patch Write Everywhere (WE_TFM must be loaded; patch targets live in the `WE_TFM` assembly).

Do not reference `WE_TFM.dll` from your `.csproj`.

## Reverse patch targets

Your patcher resolves types in the **loaded WE_TFM mod** by name, same idea as Write Everywhere’s `UpdateGroupBridge` reverse patch.

Stub classes in the copy kit mirror these exported surfaces:

**Data bridges**

- `WE_TFMLineStatusBridge` — `GetCityLines(TransportType, bool acceptCargo, bool acceptPassenger)`
- `WE_TFMBuildingLineCacheBridge` — generic `GetLines`, `GetFilteredLines`, `GetLineByIndex` (unmanaged `T` must match your mirrored `LineDescriptor` layout)
- `WE_TFMPlatformMappingBridge` — `GetCacheVersion()`
- `WE_TFMIncomingVehicleBridge` — generic `GetIncomingDetailInformation<T>(Entity platform)` **(experimental)**

**ECS accessors**

- `WE_TFMComponentGetterBridge` — `TryGetComponent_*` / buffer getters for shareable types on entities

**PSL ids (optional)**

- `WE_TFMUpdateGroupsBridge` — `GetUpdateGroupIds()` returns named TFM group constants for your layouts or constants class

Obsolete attributes on WE_TFM bridge types are intentional — your stubs are different types in your namespace.

## Failure modes

- **WE_TFM not enabled** — patch fails; log and disable transport-specific layouts or show a player-visible warning from your mod.
- **Bridge method missing** — API drift between WE_TFM versions; log method name and guard call sites.
- **Generic line descriptors** — `T` in building line APIs must be your copied `LineDescriptor` struct; mismatch causes silent corruption.

## Usage from C#

After patching, call static methods on **your** stub types (same signatures as the copy kit). Example shape:

```csharp
var lines = MyModule_WE_TFMBuildingLineCacheBridge.GetLines<MyLineDescriptor>(stopEntity, iterateToOwner: true);
```

## Usage from Write Everywhere formulae

When WE_TFM is loaded it registers **BuiltinFn** classes with Write Everywhere. Formulae appear under category key **`K45::we_tfm.formulaCategory[transport]`** (localize in WE_TFM i18n). Prefer those formulae in XML when you do not need a custom C# wrapper.

Your mod does **not** need to re-register those classes unless you ship duplicate stubs — only register your **own** formulae and PSL groups under **your** namespace per WE docs.