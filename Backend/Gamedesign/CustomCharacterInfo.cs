using System;

#nullable disable
namespace Backend.Gamedesign;

[Serializable]
public class CustomCharacterInfo
{
  public string politicName = "";
  public string politicSurname = "";
  public int pictureNumber;
  public bool wasEnoughPoints;
}
