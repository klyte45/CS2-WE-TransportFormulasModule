using System.Reflection;
using Unity.Entities;
using WE_TFM.Components.Shareable;
using WE_TFM.Systems;

namespace WE_TFM.Psl
{
  internal static class WePslListener
  {
    public static void Register(Assembly owner)
    {
      SubscribeExact(owner, WE_TFM_UpdateGroups.WeListen.RouteNumber, OnLinePresentationChanged);
      SubscribeExact(owner, WE_TFM_UpdateGroups.WeListen.RouteColor, OnLinePresentationChanged);
      SubscribeExact(owner, WE_TFM_UpdateGroups.WeListen.EntityDisplayName, OnLinePresentationChanged);
      SubscribeExact(owner, WE_TFM_UpdateGroups.WeListen.RouteWaypoints, OnRouteTopologyChanged);
      SubscribeExact(owner, WE_TFM_UpdateGroups.WeListen.RouteDestination, OnRouteTopologyChanged);
      PslRegistration.TrySubscribe(owner, WE_TFM_UpdateGroups.WeListen.VehicleFamilyBase, WE_TFM_UpdateGroups.WeListen.VehicleFamilyMask, OnVehicleFamilyChanged);
    }

    private static void SubscribeExact(Assembly owner, uint id, System.Action<uint, uint, Entity> handler)
      => PslRegistration.TrySubscribe(owner, id, 0xffffffffu, handler);

    private static void OnLinePresentationChanged(uint b, uint f, Entity subject)
    {
      WE_TFM_LineStatusSystem.Instance?.InvalidateCityLinesCache();
      if (subject == Entity.Null)
        WE_TFM_BuildingLineCacheSystem.Instance?.FlushAll();
      else
        WE_TFM_BuildingLineCacheSystem.Instance?.EvictEntity(subject);

      PslRegistration.Refresh(WE_TFM_UpdateGroups.LineStatus);
      if (subject == Entity.Null)
        PslRegistration.Refresh(WE_TFM_UpdateGroups.BuildingLines);
      else
        PslRegistration.RefreshBuildingLinesSubjects(subject);
    }

    private static void OnRouteTopologyChanged(uint b, uint f, Entity subject)
    {
      WE_TFM_PlatformMappingSystem.Instance?.RequestDebouncedGlobalConnectionsReset();
    }

    private static void OnVehicleFamilyChanged(uint b, uint f, Entity subject)
    {
      if (subject == Entity.Null) return;
      var world = World.DefaultGameObjectInjectionWorld;
      if (world == null) return;
      var em = world.EntityManager;
      if (!em.Exists(subject)) return;
      if (!em.HasComponent<Game.Vehicles.PublicTransport>(subject))
        return;
      if (!em.HasComponent<WE_TFM_DirtyVehicle>(subject))
        em.AddComponent<WE_TFM_DirtyVehicle>(subject);
    }
  }
}