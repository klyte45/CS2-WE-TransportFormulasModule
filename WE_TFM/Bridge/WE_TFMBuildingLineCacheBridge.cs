using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Entities;
using WE_TFM.BuiltinFn;

namespace WE_TFM.Bridge
{
    [Obsolete("Don't reference methods on this class directly. Always use reverse patch to access them, and don't use this mod DLL as hard dependency of your own mod.", true)]
    public static class WE_TFMBuildingLineCacheBridge
    {
        public static List<T> GetLines<T>(Entity selectedEntity, bool iterateToOwner) where T : unmanaged
            => WE_TFM_BuildingLineFn.GetLines<T>(selectedEntity, iterateToOwner);

        public static List<T> GetFilteredLines<T>(Entity buildingEntity, string lineType, bool iterateToOwner, bool sortDescending) where T : unmanaged
            => WE_TFM_BuildingLineFn.GetFilteredLines<T>(buildingEntity, lineType, iterateToOwner, sortDescending);

        public static T? GetLineByIndex<T>(Entity buildingEntity, string lineType, int index, bool iterateToOwner, bool sortDescending) where T : unmanaged
            => WE_TFM_BuildingLineFn.GetLineByIndex<T>(buildingEntity, lineType, index, iterateToOwner, sortDescending);
    }
}