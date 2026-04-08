using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.Entities;
using WE_TFM.Components.Shareable;
using WE_TFM.Psl;
using WE_TFM.Systems;

namespace WE_TFM.BuiltinFn
{
  [ModFormulaCategory(PslRegistration.FormulaCategoryKey)]
  public static class WE_TFM_BuildingLineFn
  {
    [ModFormula(typeof(object), RequiredUpdateGroups = new[] { WE_TFM_UpdateGroups.BuildingLines })]
    public static List<T> GetLines<T>(Entity selectedEntity, bool iterateToOwner) where T : unmanaged
      => [.. WE_TFM_BuildingLineCacheSystem.Instance.GetLines(selectedEntity, iterateToOwner).Select(x => Unsafe.As<LineDescriptor, T>(ref x))];

    [ModFormula(typeof(object), RequiredUpdateGroups = new[] { WE_TFM_UpdateGroups.BuildingLines })]
    public static List<T> GetFilteredLines<T>(Entity buildingEntity, string lineType, bool iterateToOwner, bool sortDescending) where T : unmanaged
      => [.. WE_TFM_BuildingLineCacheSystem.Instance.GetFilteredLines(buildingEntity, lineType, iterateToOwner, sortDescending).Select(x => Unsafe.As<LineDescriptor, T>(ref x))];

    [ModFormula(typeof(object), RequiredUpdateGroups = new[] { WE_TFM_UpdateGroups.BuildingLines })]
    public static T? GetLineByIndex<T>(Entity buildingEntity, string lineType, int index, bool iterateToOwner, bool sortDescending) where T : unmanaged
    {
      var result = WE_TFM_BuildingLineCacheSystem.Instance.GetLineByIndex(buildingEntity, lineType, index, iterateToOwner, sortDescending);
      if (result is null)
        return null;
      var x = result.Value;
      return Unsafe.As<LineDescriptor, T>(ref x);
    }
  }
}