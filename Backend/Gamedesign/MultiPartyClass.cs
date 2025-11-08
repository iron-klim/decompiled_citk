using System;

#nullable disable
namespace Backend.Gamedesign;

[Serializable]
public class MultiPartyClass
{
  public bool playersAlly;
  public int type;
  public int nameType = 3;
  public DateTime lastSurvDate;
  public int numbers;
  public int displayNumbersWhenMultiParty;

  public MultiPartyClass(bool yes, int type, int name)
  {
    this.playersAlly = yes;
    this.type = type;
    this.nameType = name;
  }
}
