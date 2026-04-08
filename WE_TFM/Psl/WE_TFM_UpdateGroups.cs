namespace WE_TFM.Psl
{
  public static class WE_TFM_UpdateGroups
  {
    public const ushort Namespace = 0xF463;

    public const uint LineStatus = 0xF4630101u;
    public const uint BuildingLines = 0xF4630102u;
    public const uint PlatformMapping = 0xF4630201u;
    public const uint WaypointConnections = 0xF4630202u;
    public const uint IncomingVehicles = 0xF4630301u;

    public static readonly uint[] AllGroups =
    [
      LineStatus, BuildingLines, PlatformMapping, WaypointConnections, IncomingVehicles
    ];

    public static string HexKey(uint id) => "0x" + id.ToString("X8");

    /// <summary>WE builtin ids this module listens to (ns 0x0000).</summary>
    public static class WeListen
    {
      public const uint RouteNumber = 0x00001001u;
      public const uint RouteWaypoints = 0x00001002u;
      public const uint RouteDestination = 0x00001003u;
      public const uint RouteColor = 0x00001004u;
      public const uint EntityDisplayName = 0x00001501u;
      public const uint VehicleFamilyBase = 0x00001100u;
      public const uint VehicleFamilyMask = 0xffffff00u;
    }
  }
}