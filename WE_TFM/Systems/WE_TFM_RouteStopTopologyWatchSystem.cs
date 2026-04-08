using Belzont.Interfaces;
using Game;
using Game.Common;
using Game.Routes;
using Game.SceneFlow;
using Game.Tools;
using Unity.Entities;

namespace WE_TFM.Systems
{
    /// <summary>
    /// Detects create/update/delete on routes, route waypoints (stops), and platform connection buffers.
    /// WE PSL (<see cref="WE_TFM.Psl.WePslListener"/>) covers many edits but runs after WE observers;
    /// this runs in Mod2 so stop deletes and <see cref="ConnectedRoute"/> edits still schedule the same
    /// debounced city-wide connection reset as the options menu.
    /// </summary>
    public partial class WE_TFM_RouteStopTopologyWatchSystem : BelzontBasicSystem
    {
        private EntityQuery m_routesChanged;
        private EntityQuery m_routeStopsChanged;
        private EntityQuery m_connectedRouteUpdated;

        protected override AllowedPhase UpdatePhase => AllowedPhase.Modification2;

        public override int GetUpdateInterval(SystemUpdatePhase phase) => 1;

        protected override void OnCreateWithBarrier()
        {
            m_routesChanged = GetEntityQuery(new EntityQueryDesc
            {
                All =
                [
                    ComponentType.ReadOnly<Route>(),
                    ComponentType.ReadOnly<RouteWaypoint>(),
                ],
                Any =
                [
                    ComponentType.ReadOnly<Created>(),
                    ComponentType.ReadOnly<Updated>(),
                    ComponentType.ReadOnly<Deleted>(),
                ],
                None =
                [
                    ComponentType.ReadOnly<Temp>(),
                ],
            });
            m_routeStopsChanged = GetEntityQuery(new EntityQueryDesc
            {
                All =
                [
                    ComponentType.ReadOnly<Waypoint>(),
                    ComponentType.ReadOnly<Connected>(),
                ],
                Any =
                [
                    ComponentType.ReadOnly<Created>(),
                    ComponentType.ReadOnly<Updated>(),
                    ComponentType.ReadOnly<Deleted>(),
                ],
                None =
                [
                    ComponentType.ReadOnly<Temp>(),
                ],
            });
            m_connectedRouteUpdated = GetEntityQuery(new EntityQueryDesc
            {
                All =
                [
                    ComponentType.ReadOnly<ConnectedRoute>(),
                    ComponentType.ReadOnly<Updated>(),
                ],
                None =
                [
                    ComponentType.ReadOnly<Temp>(),
                ],
            });
            RequireAnyForUpdate(m_routesChanged, m_routeStopsChanged, m_connectedRouteUpdated);
        }

        protected override void OnUpdate()
        {
            if (GameManager.instance.isGameLoading) return;
            WE_TFM_PlatformMappingSystem.Instance?.RequestDebouncedGlobalConnectionsReset();
        }
    }
}