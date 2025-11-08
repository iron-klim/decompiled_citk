using System;

#nullable disable
namespace Backend.Gamedesign.EventSystem.DataStructures;

[Serializable]
public class EventInfo
{
  public bool isCrisis;
  public byte priority;
  public DateTime startDate;
  public DateTime endDate;
  public Countries? countryLimitation;
  public EventType eventType;

  public override string ToString()
  {
    return $"Event; Priority: {this.priority}, IsCrisis:{this.isCrisis}, Country limitation: {this.countryLimitation}, Start: {this.startDate}, End: {this.endDate}, Type: {this.eventType}";
  }
}
