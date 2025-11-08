using Newtonsoft.Json;
using System;

#nullable disable
namespace Backend.Gamedesign;

[Serializable]
public class DiplomacyButtonState
{
  [JsonProperty]
  public int level;
}
