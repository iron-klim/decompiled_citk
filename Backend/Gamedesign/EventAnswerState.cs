using Newtonsoft.Json;
using System;

#nullable disable
namespace Backend.Gamedesign;

[Serializable]
public class EventAnswerState
{
  [JsonProperty]
  public int usesLeft = -1;
  [JsonProperty]
  public DateTime? expirationDate;

  public EventAnswerState(int usesLeft, DateTime expirationDate)
  {
    this.usesLeft = usesLeft;
    this.expirationDate = new DateTime?(expirationDate);
  }
}
