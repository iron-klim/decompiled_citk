using Newtonsoft.Json;
using System;

#nullable disable
namespace Backend.Gamedesign;

[Serializable]
public class Region
{
  [JsonProperty]
  public float population;
}
