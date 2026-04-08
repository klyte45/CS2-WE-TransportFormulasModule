using Game.Prefabs;
using System.Collections.Generic;
using Unity.Entities;
using WE_TFM.Psl;
using WE_TFM.Systems;

namespace WE_TFM.BuiltinFn
{
  [ModFormulaCategory(PslRegistration.FormulaCategoryKey)]
  public static class WE_TFM_LineStatusFn
  {
    [ModFormula(typeof(List<Entity>), RequiredUpdateGroups = new[] { WE_TFM_UpdateGroups.LineStatus })]
    public static List<Entity> GetCityLines(TransportType tt, bool acceptCargo, bool acceptPassenger)
      => WE_TFM_LineStatusSystem.Instance.GetCityLines(tt, acceptCargo, acceptPassenger);
  }
}