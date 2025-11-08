using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign;

public class WarPhysicalRegionInfo
{
  public List<WarPhysicalRegionInfo.SupplyLine> supplyLines = new List<WarPhysicalRegionInfo.SupplyLine>();
  public Dictionary<int, HashSet<Regions>> adjacentRegions = new Dictionary<int, HashSet<Regions>>();
  public Dictionary<int, HashSet<int>> adjacentSectors = new Dictionary<int, HashSet<int>>();
  public WarPhysicalRegionInfo.RegionType[] sectorsTypes;

  public enum RegionType
  {
    None,
    AgriculturalCenter,
    IndustrialCenter,
  }

  public class SupplyLine
  {
    public Regions startRegion;
    public int[] points;
  }
}
