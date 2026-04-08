using Game.Common;
using Game.Routes;
using Game.Tools;
using Belzont.Interfaces;
using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Entities;
using WE_TFM.Components;
using WE_TFM.Components.Shareable;

namespace WE_TFM.Systems
{
    public partial class WE_TFM_ApplyRouteWatchSystem : BelzontBasicSystem
    {

        private EntityQuery m_TempQuery;

        protected override AllowedPhase UpdatePhase => AllowedPhase.ToolUpdate;

        protected override void OnCreateWithBarrier()
        {
            m_TempQuery = base.GetEntityQuery(
        [
                new EntityQueryDesc
                {
                    All =
                    [
                        ComponentType.ReadOnly<Waypoint>(),
                        ComponentType.ReadOnly<Temp>(),
                        ComponentType.ReadOnly<Deleted>()
                    ],
                    Any =
                    [
                    ],
                    None = [
                    ]
                }
            ]);
            RequireForUpdate(m_TempQuery);
        }

        protected override void OnUpdate()
        {
            WE_TFM_PlatformMappingSystem.Instance?.RequestDebouncedGlobalConnectionsReset();

            new ClearIncomingOnToolApplyJob
            {
                m_cmdBuffer = Barrier.CreateCommandBuffer().AsParallelWriter(),
                m_EntityType = GetEntityTypeHandle(),
                m_TempType = GetComponentLookup<Temp>(true),
                m_WaypointConnectionData = GetComponentLookup<Connected>(true),
                m_WaypointIncomingData = GetComponentLookup<WE_TFM_VehicleIncomingOrderData>(true),
            }.ScheduleParallel(m_TempQuery, Dependency).Complete();
        }
        [BurstCompile]
        private struct ClearIncomingOnToolApplyJob : IJobChunk
        {
            public void Execute(in ArchetypeChunk chunk, int unfilteredChunkIndex, bool useEnabledMask, in v128 chunkEnabledMask)
            {
                NativeArray<Entity> entities = chunk.GetNativeArray(m_EntityType);
                for (int i = 0; i < entities.Length; i++)
                {
                    Entity entity = entities[i];
                    if (m_TempType.TryGetComponent(entity, out var temp))
                    {
                        if (m_WaypointConnectionData.TryGetComponent(entity, out var connected) && m_WaypointIncomingData.HasComponent(connected.m_Connected))
                        {
                            m_cmdBuffer.RemoveComponent<WE_TFM_VehicleIncomingOrderData>(unfilteredChunkIndex, connected.m_Connected);
                        }
                        if (m_WaypointConnectionData.TryGetComponent(temp.m_Original, out var connected2) && m_WaypointIncomingData.HasComponent(connected2.m_Connected))
                        {

                            m_cmdBuffer.RemoveComponent<WE_TFM_VehicleIncomingOrderData>(unfilteredChunkIndex, connected2.m_Connected);
                        }
                    }
                }
            }
            public EntityCommandBuffer.ParallelWriter m_cmdBuffer;
            [ReadOnly] public EntityTypeHandle m_EntityType;
            [ReadOnly] public ComponentLookup<Temp> m_TempType;
            [ReadOnly] public ComponentLookup<Connected> m_WaypointConnectionData;
            [ReadOnly] public ComponentLookup<WE_TFM_VehicleIncomingOrderData> m_WaypointIncomingData;
        }
    }
}