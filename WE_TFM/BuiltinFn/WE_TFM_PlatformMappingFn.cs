using WE_TFM.Psl;

namespace WE_TFM.BuiltinFn
{
  [ModFormulaCategory(PslRegistration.FormulaCategoryKey)]
  public static class WE_TFM_PlatformMappingFn
  {
    [ModFormula(typeof(uint), RequiredUpdateGroups = new[] { WE_TFM_UpdateGroups.PlatformMapping, WE_TFM_UpdateGroups.WaypointConnections })]
    public static uint GetCacheVersion() => WE_TFM_PlatformMappingSystem.CacheVersion;
  }
}