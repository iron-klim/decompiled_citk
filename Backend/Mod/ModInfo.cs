using Newtonsoft.Json;
using System;

#nullable disable
namespace Backend.Mod;

[Serializable]
public class ModInfo
{
  [JsonProperty]
  public ModInfo.ModType modType;
  [JsonProperty]
  public string displayedName = "";
  [JsonProperty]
  public string id = "";
  [JsonProperty]
  public string description = "";
  [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
  public string version;
  [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
  public string minVersion;
  [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
  public string maxVersion;

  public enum ModType
  {
    Translation,
    CSharp,
  }
}
