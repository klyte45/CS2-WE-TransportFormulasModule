using Colossal.Entities;
using Colossal.Serialization.Entities;
using Game;
using Game.Common;
using Game.Objects;
using Game.Pathfind;
using Game.Routes;
using Game.SceneFlow;
using Game.Tools;
using WE_TFM.BridgeWE;
using Belzont.Interfaces;
using WE_TFM.Utils;
using WE_TFM.Components;
using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Entities;
using WE_TFM.Components.Shareable;
using WE_TFM.Psl;

namespace WE_TFM.Systems
{
    public partial class WE_TFM_WaypointConnectionsSystem : BelzontBasicSystem, IDefaultSerializable
    {
        private EntityQuery m_PathReadyQuery;
        private EntityQuery m_unmappedOrPreDirtyStops;
        private EntityQuery m_dirtyStops;
        private ushort modificationIdx;
        public static WE_TFM_WaypointConnectionsSystem Instance { get; private set; }
        public static ushort ConnectionsVersion => Instance?.modificationIdx ?? 0;

        protected override AllowedPhase UpdatePhase => AllowedPhase.Modification3;

        /// <summary>Bump when waypoint connection buffers are cleared city-wide so PSL/version tracking matches a full rebuild.</summary>
        internal void NotifyCityConnectionsCleared() => modificationIdx++;

        private uint m_lastPslConnectionsVersion;

        private const uint CURRENT_VERSION = 0;
        public void Deserialize<TReader>(TReader reader) where TReader : IReader
        {
            reader.Read(out uint version);
            if (version > CURRENT_VERSION)
            {
                throw new System.Exception($"Unsupported version {version} for {nameof(WE_TFM_WaypointConnectionsSystem)}.");
            }
            reader.Read(out modificationIdx);
        }

        public override int GetUpdateInterval(SystemUpdatePhase phase) => 4;

        public void Serialize<TWriter>(TWriter writer) where TWriter : IWriter
        {
            writer.Write(CURRENT_VERSION);
            writer.Write(modificationIdx);
        }

        public void SetDefaults(Context context)
        {
            modificationIdx = 0;
        }

        protected override void OnCreateWithBarrier()
        {            
            Instance = this;            
            m_PathReadyQuery = GetEntityQuery([
                ComponentType.ReadOnly<Event>(),
                ComponentType.ReadOnly<PathUpdated>()
            ]);
            m_unmappedOrPreDirtyStops = GetEntityQuery(new EntityQueryDesc[]
            {
                new()
                {
                    All = [
                        ComponentType.ReadOnly<Waypoint>(),
                        ComponentType.ReadOnly<Connected>()
                    ],
                    None = [
                        ComponentType.ReadOnly<WE_TFM_WaypointDestinationConnections>(),
                        ComponentType.ReadOnly<WE_TFM_WaypointDestinationConnectionsToBeUpdated>(),
                        ComponentType.ReadOnly<Temp>(),
                        ComponentType.ReadOnly<Deleted>(),
                    ]
                },
                new()
                {
                    All = [
                        ComponentType.ReadOnly<Waypoint>(),
                        ComponentType.ReadOnly<Connected>(),
                        ComponentType.ReadOnly<WE_TFM_WaypointDestinationConnectionsDirtyPre>()
                    ],
                    None = [
                        ComponentType.ReadOnly<Temp>(),
                        ComponentType.ReadOnly<Deleted>(),
                    ]
                },
            });
            m_dirtyStops = GetEntityQuery(new EntityQueryDesc[]
            {
                new()
                {
                    All = [
                        ComponentType.ReadOnly<Waypoint>(),
                        ComponentType.ReadOnly<Connected>(),
                        ComponentType.ReadOnly<WE_TFM_WaypointDestinationConnectionsToBeUpdated>(),
                    ],
                    None = [
                        ComponentType.ReadOnly<Temp>(),
                        ComponentType.ReadOnly<Deleted>(),
                    ]
                }
            });
        }

        private bool HasConnectionWork()
        {
            if (!m_PathReadyQuery.IsEmptyIgnoreFilter) return true;
            if (!m_unmappedOrPreDirtyStops.IsEmptyIgnoreFilter) return true;
            if (!m_dirtyStops.IsEmptyIgnoreFilter) return true;
            return false;
        }

        protected override void OnUpdate()
        {
            if (GameManager.instance.isGameLoading) return;
            if (!HasConnectionWork()) return;
            if (!m_PathReadyQuery.IsEmpty)
            {
                new RouteModifiedJob
                {
                    m_PathUpdatedType = GetComponentTypeHandle<PathUpdated>(true),
                    m_routeWaypointLookup = GetBufferLookup<RouteWaypoint>(true),
                    m_OwnerLookup = GetComponentLookup<Owner>(true),
                    m_cmdBuffer = Barrier.CreateCommandBuffer().AsParallelWriter(),
                    frameRequest = ++modificationIdx
                }.ScheduleParallel(m_PathReadyQuery, Dependency).Complete();
            }
            if (!m_unmappedOrPreDirtyStops.IsEmpty)
            {
                new UnmappedRouteWaypointsJob
                {
                    entityTypeHandle = GetEntityTypeHandle(),
                    m_cmdBuffer = Barrier.CreateCommandBuffer().AsParallelWriter(),
                    frameRequest = modificationIdx
                }.ScheduleParallel(m_unmappedOrPreDirtyStops, Dependency).Complete();
            }
            if (!m_dirtyStops.IsEmpty)
            {
                new DirtyRouteWaypointUpdate
                {
                    entityTypeHandle = GetEntityTypeHandle(),
                    m_cmdBuffer = Barrier.CreateCommandBuffer().AsParallelWriter(),
                    frameRequest = modificationIdx,
                    m_ownerLookup = GetComponentLookup<Owner>(true),
                    m_routeWaypointLookup = GetBufferLookup<RouteWaypoint>(true),
                    m_connectedLookup = GetComponentLookup<Connected>(true),
                    m_connectedRouteLookup = GetBufferLookup<ConnectedRoute>(true),
                    m_dirtyLookup = GetComponentLookup<WE_TFM_WaypointDestinationConnectionsToBeUpdated>(true),
                    m_attachedLookup = GetComponentLookup<Attached>(true),
                    m_waypointLookup = GetComponentLookup<Waypoint>(true),
                    m_platformsLinkLookup = GetBufferLookup<WE_TFM_PlatformMappingLink>(true),
                    m_ConnectionsLookup = GetBufferLookup<WE_TFM_WaypointDestinationConnections>(true),
                    m_statusesLookup = GetComponentLookup<WE_TFM_LineStatus>(true)

                }.ScheduleParallel(m_dirtyStops, Dependency).Complete();
            }

            if (modificationIdx != m_lastPslConnectionsVersion)
            {
                m_lastPslConnectionsVersion = modificationIdx;
                PslRegistration.Refresh(WE_TFM_UpdateGroups.WaypointConnections);
            }
        }
        //Can't be bursted: Harmony patching needed to work
        private struct RouteModifiedJob : IJobChunk
        {
            public ComponentTypeHandle<PathUpdated> m_PathUpdatedType;

            public ComponentLookup<Owner> m_OwnerLookup;
            public BufferLookup<RouteWaypoint> m_routeWaypointLookup;

            public EntityCommandBuffer.ParallelWriter m_cmdBuffer;
            public uint frameRequest;

            public void Execute(in ArchetypeChunk chunk, int unfilteredChunkIndex, bool useEnabledMask, in v128 chunkEnabledMask)
            {

                var pathUpdatedArray = chunk.GetNativeArray(ref m_PathUpdatedType);
                for (int i = 0; i < pathUpdatedArray.Length; i++)
                {
                    PathUpdated pathUpdated = pathUpdatedArray[i];
                    if (m_OwnerLookup.TryGetComponent(pathUpdated.m_Owner, out var owner) && m_routeWaypointLookup.TryGetBuffer(owner.m_Owner, out var waypoints))
                    {
                        for (int j = 0; j < waypoints.Length; j++)
                        {
                            m_cmdBuffer.RemoveComponent<WE_TFM_WaypointDestinationConnectionsToBeUpdated>(unfilteredChunkIndex, waypoints[j].m_Waypoint);
                            m_cmdBuffer.AddComponent(unfilteredChunkIndex, waypoints[j].m_Waypoint, new WE_TFM_WaypointDestinationConnectionsToBeUpdated
                            {
                                requestFrame = frameRequest,
                                untilWaypoint = WERouteFn.GetWaypointStaticDestinationEntity(waypoints[j].m_Waypoint)
                            });
                        }
                    }
                }
            }
        }
        //Can't be bursted: Harmony patching needed to work
        private struct UnmappedRouteWaypointsJob : IJobChunk
        {
            public EntityTypeHandle entityTypeHandle;
            public EntityCommandBuffer.ParallelWriter m_cmdBuffer;
            public uint frameRequest;

            public void Execute(in ArchetypeChunk chunk, int unfilteredChunkIndex, bool useEnabledMask, in v128 chunkEnabledMask)
            {
                var entityArray = chunk.GetNativeArray(entityTypeHandle);
                for (int i = 0; i < entityArray.Length; i++)
                {
                    var entity = entityArray[i];
                    m_cmdBuffer.RemoveComponent<WE_TFM_WaypointDestinationConnectionsToBeUpdated>(unfilteredChunkIndex, entity);
                    m_cmdBuffer.AddComponent(unfilteredChunkIndex, entity, new WE_TFM_WaypointDestinationConnectionsToBeUpdated
                    {
                        requestFrame = frameRequest,
                        untilWaypoint = WERouteFn.GetWaypointStaticDestinationEntity(entity)
                    });
                    m_cmdBuffer.RemoveComponent<WE_TFM_WaypointDestinationConnectionsDirtyPre>(unfilteredChunkIndex, entity);
                }
            }
        }
        [BurstCompile]
        private struct DirtyRouteWaypointUpdate : IJobChunk
        {
            public EntityTypeHandle entityTypeHandle;
            public EntityCommandBuffer.ParallelWriter m_cmdBuffer;
            public uint frameRequest;
            public ComponentLookup<Owner> m_ownerLookup;
            public ComponentLookup<Attached> m_attachedLookup;
            public BufferLookup<RouteWaypoint> m_routeWaypointLookup;
            public ComponentLookup<Waypoint> m_waypointLookup;
            public ComponentLookup<Connected> m_connectedLookup;
            public BufferLookup<ConnectedRoute> m_connectedRouteLookup;
            public ComponentLookup<WE_TFM_WaypointDestinationConnectionsToBeUpdated> m_dirtyLookup;
            public BufferLookup<WE_TFM_WaypointDestinationConnections> m_ConnectionsLookup;
            public BufferLookup<WE_TFM_PlatformMappingLink> m_platformsLinkLookup;
            public ComponentLookup<WE_TFM_LineStatus> m_statusesLookup;

            public void Execute(in ArchetypeChunk chunk, int unfilteredChunkIndex, bool useEnabledMask, in v128 chunkEnabledMask)
            {
                var entityArray = chunk.GetNativeArray(entityTypeHandle);
                NativeHashMap<Entity, WE_TFM_WaypointDestinationConnections> mappedLines = new(25, Allocator.Temp);
                try
                {
                    for (int i = 0; i < entityArray.Length;)
                    {
                        var entity = entityArray[i];
                        if (!m_dirtyLookup.TryGetComponent(entity, out var dirtyParams))
                        {
                            goto continueMainLoop;
                        }
                        if (dirtyParams.requestFrame != frameRequest)
                        {
                            m_cmdBuffer.RemoveComponent<WE_TFM_WaypointDestinationConnectionsToBeUpdated>(unfilteredChunkIndex, entity);
                            m_cmdBuffer.AddComponent<WE_TFM_WaypointDestinationConnectionsDirtyPre>(unfilteredChunkIndex, entity);
                            goto continueMainLoop;
                        }
                        if (m_ConnectionsLookup.TryGetBuffer(entity, out var connections) && connections.Length > 0 && connections[0].requestFrame == frameRequest)
                        {
                            m_cmdBuffer.RemoveComponent<WE_TFM_WaypointDestinationConnectionsToBeUpdated>(unfilteredChunkIndex, entity);
                            goto continueMainLoop;
                        }
                        if (m_ownerLookup.TryGetComponent(entity, out var owner) &&
                            m_routeWaypointLookup.TryGetBuffer(owner.m_Owner, out var waypoints))
                        {
                            if (!m_waypointLookup.TryGetComponent(entity, out var startWaypoint))
                            {
                                m_cmdBuffer.RemoveComponent<WE_TFM_WaypointDestinationConnectionsToBeUpdated>(unfilteredChunkIndex, entity);
                                m_cmdBuffer.AddComponent<WE_TFM_WaypointDestinationConnectionsDirtyPre>(unfilteredChunkIndex, entity);
                                goto continueMainLoop;
                            }

                            var lineOwner = owner.m_Owner;
                            var start = startWaypoint.m_Index + 1;
                            if (!TryResolveRouteWaypointIndex(dirtyParams.untilWaypoint, ref waypoints, ref m_waypointLookup, out var end))
                            {
                                m_cmdBuffer.RemoveComponent<WE_TFM_WaypointDestinationConnectionsToBeUpdated>(unfilteredChunkIndex, entity);
                                m_cmdBuffer.AddComponent<WE_TFM_WaypointDestinationConnectionsDirtyPre>(unfilteredChunkIndex, entity);
                                goto continueMainLoop;
                            }
                            if (end < start) end += waypoints.Length;

                            mappedLines.Clear();
                            for (int j = start; j <= end; j++)
                            {
                                var waypoint = waypoints[j % waypoints.Length].m_Waypoint;
                                if (m_connectedLookup.TryGetComponent(waypoint, out var connectedPlatform))
                                {
                                    if (connectedPlatform.m_Connected == Entity.Null)
                                    {
                                        var buffer = m_cmdBuffer.AddBuffer<WE_TFM_WaypointDestinationConnections>(unfilteredChunkIndex, entity);
                                        buffer.Clear();
                                        m_cmdBuffer.RemoveComponent<WE_TFM_WaypointDestinationConnectionsToBeUpdated>(unfilteredChunkIndex, entity);
                                        goto continueMainLoop;
                                    }
                                    var buildingEntity = EntityUtils.FindTopOwnership(connectedPlatform.m_Connected, ref m_ownerLookup, ref m_attachedLookup);
                                    if (m_platformsLinkLookup.TryGetBuffer(buildingEntity, out var platformLinks))
                                    {
                                        for (int l = 0; l < platformLinks.Length; l++)
                                        {
                                            var refPlatform = platformLinks[l].platformData;
                                            IterateConnectedRoutes(ref mappedLines, ref m_statusesLookup, lineOwner, refPlatform);
                                            m_cmdBuffer.AddComponent<WE_TFM_PlatformConnectionsUpdated>(unfilteredChunkIndex, refPlatform);
                                        }
                                    }
                                    else
                                    {
                                        if (!IterateConnectedRoutes(ref mappedLines, ref m_statusesLookup, lineOwner, buildingEntity))
                                        {
                                            var emptyBuffer = m_cmdBuffer.AddBuffer<WE_TFM_WaypointDestinationConnections>(unfilteredChunkIndex, entity);
                                            emptyBuffer.Clear();
                                            m_cmdBuffer.RemoveComponent<WE_TFM_WaypointDestinationConnectionsToBeUpdated>(unfilteredChunkIndex, entity);
                                            goto continueMainLoop;
                                        }
                                        m_cmdBuffer.AddComponent<WE_TFM_PlatformConnectionsUpdated>(unfilteredChunkIndex, buildingEntity);
                                    }
                                }
                            }
                            {
                                var buffer = m_cmdBuffer.AddBuffer<WE_TFM_WaypointDestinationConnections>(unfilteredChunkIndex, entity);
                                buffer.Clear();
                                using var finalConnections = mappedLines.GetKeyArray(Allocator.Temp);
                                for (int k = 0; k < finalConnections.Length; k++)
                                {
                                    var value = mappedLines[finalConnections[k]];
                                    value.requestFrame = frameRequest;
                                    buffer.Add(value);
                                }
                                m_cmdBuffer.RemoveComponent<WE_TFM_WaypointDestinationConnectionsToBeUpdated>(unfilteredChunkIndex, entity);
                            }
                        }
                    continueMainLoop:
                        i++;
                    }
                }
                finally
                {
                    mappedLines.Dispose();
                }

            }

            private static bool TryResolveRouteWaypointIndex(
                Entity untilWaypoint,
                ref DynamicBuffer<RouteWaypoint> waypoints,
                ref ComponentLookup<Waypoint> waypointLookup,
                out int routeIndex)
            {
                routeIndex = 0;
                if (untilWaypoint == Entity.Null)
                {
                    return false;
                }

                if (waypointLookup.TryGetComponent(untilWaypoint, out var untilWaypointData))
                {
                    routeIndex = untilWaypointData.m_Index;
                    return true;
                }

                for (int j = 0; j < waypoints.Length; j++)
                {
                    if (waypoints[j].m_Waypoint == untilWaypoint)
                    {
                        routeIndex = j;
                        return true;
                    }
                }

                return false;
            }

            private bool IterateConnectedRoutes(ref NativeHashMap<Entity, WE_TFM_WaypointDestinationConnections> mappedLines, ref ComponentLookup<WE_TFM_LineStatus> statusLookup, Entity lineOwner, Entity refPlatform)
            {
                if (m_connectedRouteLookup.TryGetBuffer(refPlatform, out var connectedRoutes))
                {
                    for (int m = 0; m < connectedRoutes.Length; m++)
                    {
                        if (m_ownerLookup.TryGetComponent(connectedRoutes[m].m_Waypoint, out var ownerLineConnected)
                            && ownerLineConnected.m_Owner != lineOwner
                            && !mappedLines.ContainsKey(ownerLineConnected.m_Owner))
                        {
                            statusLookup.TryGetComponent(ownerLineConnected.m_Owner, out var status);
                            mappedLines[ownerLineConnected.m_Owner] = new()
                            {
                                isCargo = status.isCargo,
                                isPassenger = status.isPassenger,
                                TransportType = status.type,
                                line = ownerLineConnected.m_Owner
                            };
                        }
                    }
                    return true;
                }

                return false;
            }
        }
    }
}
