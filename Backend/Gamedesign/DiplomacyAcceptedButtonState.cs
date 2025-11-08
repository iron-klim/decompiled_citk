using Newtonsoft.Json;
using System;

#nullable disable
namespace Backend.Gamedesign;

[Serializable]
public class DiplomacyAcceptedButtonState
{
  [JsonProperty]
  public int level;
  public DateTime? endingDate;
}
