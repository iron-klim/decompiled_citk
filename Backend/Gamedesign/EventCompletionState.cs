using Newtonsoft.Json;
using System;

#nullable disable
namespace Backend.Gamedesign;

[Serializable]
public class EventCompletionState
{
  [JsonProperty]
  public int choice;
  [JsonProperty]
  public int? variantOfChoice;
  [JsonProperty]
  public DateTime expirationDate;
  [JsonProperty]
  public DateTime dateOfDone;

  public EventCompletionState(
    int choice,
    int variantOfChoice,
    DateTime expirationDate,
    DateTime dateOfDone)
  {
    this.choice = choice;
    this.expirationDate = expirationDate;
    this.variantOfChoice = new int?(variantOfChoice);
    this.dateOfDone = dateOfDone;
  }
}
