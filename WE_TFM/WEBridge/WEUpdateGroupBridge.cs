using System;
using System.Collections.Generic;
using System.Reflection;
using Unity.Entities;

namespace BridgeWE
{
  public static class WEUpdateGroupBridge
  {
    public static bool RegisterUpdateGroupNamespace(Assembly mainAssembly, ushort ns)
      => throw new NotImplementedException("Stub only!");

    public static bool RegisterUpdateGroup(Assembly mainAssembly, uint updateGroupId, string localeEntryKey)
      => throw new NotImplementedException("Stub only!");

    public static void RefreshGroup(params uint[] updateGroupIds)
      => throw new NotImplementedException("Stub only!");

    public static void RefreshGroupByMask(uint b, uint f)
      => throw new NotImplementedException("Stub only!");

    public static void RefreshGroup(Entity subject, params uint[] updateGroupIds)
      => throw new NotImplementedException("Stub only!");

    public static void RefreshGroupByMask(Entity subject, uint b, uint f)
      => throw new NotImplementedException("Stub only!");

    public static Dictionary<uint, string> GetRegisteredUpdateGroups()
      => throw new NotImplementedException("Stub only!");

    public static bool RegisterFormulaUtilityClass(Type utilityClass, string category)
      => throw new NotImplementedException("Stub only!");

    public static bool UnregisterFormulaUtilityClass(Type utilityClass)
      => throw new NotImplementedException("Stub only!");

    public static bool RegisterFormulaRequiredUpdateGroups(MethodInfo method, uint[] groups)
      => throw new NotImplementedException("Stub only!");

    public static bool SubscribeUpdateGroupRefresh(Assembly owner, uint b, uint f, Action<uint, uint, Entity> callback)
      => throw new NotImplementedException("Stub only!");

    public static void UnsubscribeUpdateGroupRefresh(Assembly owner)
      => throw new NotImplementedException("Stub only!");
  }
}