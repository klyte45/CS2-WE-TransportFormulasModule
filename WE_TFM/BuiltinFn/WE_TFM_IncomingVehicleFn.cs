using System.Runtime.CompilerServices;
using Unity.Entities;
using WE_TFM.Components.Shareable;
using WE_TFM.Formulas;
using WE_TFM.Psl;

namespace WE_TFM.BuiltinFn
{
  [ModFormulaCategory(PslRegistration.FormulaCategoryKey)]
  public static class WE_TFM_IncomingVehicleFn
  {
    [ModFormula(typeof(object), RequiredUpdateGroups = new[] { WE_TFM_UpdateGroups.IncomingVehicles })]
    public static T GetIncomingDetailInformation<T>(Entity platform) where T : unmanaged
    {
      var result = WE_TFM_IncomingVehicleSystem.Instance.GetIncomingDetailInformation(platform);
      return Unsafe.As<WE_TFM_VehicleIncomingDetailData, T>(ref result);
    }
  }
}