using System;
using System.Collections.Generic;

namespace WE_TFM.Bridge
{
  [Obsolete("Don't reference methods on this class directly. Always use reverse patch to access them, and don't use this mod DLL as hard dependency of your own mod.", true)]
  public static class WE_TFMUpdateGroupsBridge
  {
    public static Dictionary<string, uint> GetUpdateGroupIds()
      => new Dictionary<string, uint>
      {
        ["LineStatus"] = Psl.WE_TFM_UpdateGroups.LineStatus,
        ["BuildingLines"] = Psl.WE_TFM_UpdateGroups.BuildingLines,
        ["PlatformMapping"] = Psl.WE_TFM_UpdateGroups.PlatformMapping,
        ["WaypointConnections"] = Psl.WE_TFM_UpdateGroups.WaypointConnections,
        ["IncomingVehicles"] = Psl.WE_TFM_UpdateGroups.IncomingVehicles,
      };
  }
}