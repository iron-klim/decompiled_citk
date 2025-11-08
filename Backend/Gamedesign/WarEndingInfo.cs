using Newtonsoft.Json;

#nullable disable
namespace Backend.Gamedesign;

public class WarEndingInfo
{
  [JsonProperty]
  public WarInfo.WarResultStatus warResultStatus;
  [JsonProperty]
  public int endingNum;
}
