using Newtonsoft.Json;
using System;

#nullable disable
namespace Backend.Gamedesign;

[Serializable]
public class DoctrineTransitionState
{
  [JsonProperty]
  public DoctrineState newState;
  [JsonProperty]
  public DateTime transitionEndDate;
  [JsonProperty]
  public bool prolongedTransition;
  [JsonProperty]
  public bool isDone;
}
