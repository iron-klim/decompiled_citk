using System;

#nullable disable
namespace Backend.Gamedesign;

[Serializable]
public class MofidicatorStatusHistory
{
  public DateTime lastChangeDate = DateTime.MinValue;
  public bool wasActivated;
  public int? previousLevel;
  public int? lastRecordLevel;
  public DateTime lastLevelChangeDate = DateTime.MinValue;
}
