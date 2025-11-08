using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.Collections.Generic;
using System.IO;

#nullable disable
namespace Backend.Mod.ModCreation;

public static class ModCreationUtils
{
  private static readonly JsonSerializerSettings jsonSettings = new JsonSerializerSettings()
  {
    TypeNameHandling = TypeNameHandling.Auto,
    Converters = (IList<JsonConverter>) new List<JsonConverter>()
    {
      (JsonConverter) new StringEnumConverter()
    }
  };

  public static bool WriteModInfo(ModInfo modInfo, string path)
  {
    try
    {
      File.WriteAllText(Path.Combine(path, "info.json"), JsonConvert.SerializeObject((object) modInfo, ModCreationUtils.jsonSettings));
      return true;
    }
    catch
    {
      return false;
    }
  }
}
