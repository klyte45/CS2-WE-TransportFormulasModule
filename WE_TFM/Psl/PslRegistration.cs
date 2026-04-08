using Belzont.Utils;
using BridgeWE;
using System;
using System.Reflection;
using Unity.Entities;

namespace WE_TFM.Psl
{
  public static class PslRegistration
  {
    public const string FormulaCategoryKey = "K45::we_tfm.formulaCategory[transport]";

    private static bool s_loggedSubscribeMissing;

    public static void Register()
    {
      try
      {
        var asm = typeof(WE_TFMMod).Assembly;
        if (!WEUpdateGroupBridge.RegisterUpdateGroupNamespace(asm, WE_TFM_UpdateGroups.Namespace))
        {
          LogUtils.DoWarnLog("PSL: failed to claim namespace 0x{0:X4}", WE_TFM_UpdateGroups.Namespace);
          return;
        }

        foreach (var id in WE_TFM_UpdateGroups.AllGroups)
          WEUpdateGroupBridge.RegisterUpdateGroup(asm, id, WE_TFM_UpdateGroups.HexKey(id));

        RegisterFormulas(asm);
        WePslListener.Register(asm);
      }
      catch (NotImplementedException)
      {
        LogUtils.DoWarnLog("PSL: UpdateGroupBridge not patched (Write Everywhere too old?); skipping registration.");
      }
      catch (Exception ex)
      {
        LogUtils.DoWarnLog("PSL: registration failed: {0}", ex.Message);
      }
    }

    public static void Refresh(params uint[] groups)
    {
      try { WEUpdateGroupBridge.RefreshGroup(groups); }
      catch (NotImplementedException) { /* WE too old */ }
    }

    public static void RefreshEntity(Entity subject, params uint[] groups)
    {
      if (subject == Entity.Null)
      {
        Refresh(groups);
        return;
      }
      try { WEUpdateGroupBridge.RefreshGroup(subject, groups); }
      catch (NotImplementedException) { /* WE too old */ }
    }

    public static void RefreshBuildingLinesSubjects(Entity subject)
    {
      var world = World.DefaultGameObjectInjectionWorld;
      if (world == null || subject == Entity.Null)
      {
        Refresh(WE_TFM_UpdateGroups.BuildingLines);
        return;
      }
      var em = world.EntityManager;
      var owner = Utils.EntityUtils.FindTopOwnership(subject, em);
      RefreshEntity(owner, WE_TFM_UpdateGroups.BuildingLines);
      if (owner != subject)
        RefreshEntity(subject, WE_TFM_UpdateGroups.BuildingLines);
    }

    public static bool TrySubscribe(Assembly owner, uint b, uint f, Action<uint, uint, Entity> callback)
    {
      try
      {
        return WEUpdateGroupBridge.SubscribeUpdateGroupRefresh(owner, b, f, callback);
      }
      catch (NotImplementedException)
      {
        if (!s_loggedSubscribeMissing)
        {
          s_loggedSubscribeMissing = true;
          LogUtils.DoWarnLog("PSL: SubscribeUpdateGroupRefresh not available; cache invalidation uses timers only.");
        }
        return false;
      }
    }

    private static void RegisterFormulas(Assembly assembly)
    {
      foreach (var type in assembly.GetTypes())
      {
        var cat = type.GetCustomAttribute<ModFormulaCategoryAttribute>();
        if (cat == null) continue;
        if (!WEUpdateGroupBridge.RegisterFormulaUtilityClass(type, cat.Category)) continue;

        foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
        {
          var formula = method.GetCustomAttribute<ModFormulaAttribute>();
          if (formula == null) continue;
          WEUpdateGroupBridge.RegisterFormulaRequiredUpdateGroups(method, formula.RequiredUpdateGroups ?? Array.Empty<uint>());
        }
      }
    }
  }
}