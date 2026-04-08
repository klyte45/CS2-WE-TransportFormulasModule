using System;
using System.Runtime.CompilerServices;
using Unity.Entities;
using WE_TFM.BuiltinFn;

namespace WE_TFM.Bridge
{
    [Obsolete("Don't reference methods on this class directly. Always use reverse patch to access them, and don't use this mod DLL as hard dependency of your own mod.", true)]
    public static class WE_TFMIncomingVehicleBridge
    {
        public static T GetIncomingDetailInformation<T>(Entity platform) where T : unmanaged
            => WE_TFM_IncomingVehicleFn.GetIncomingDetailInformation<T>(platform);
    }
}