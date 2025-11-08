using System;

#nullable disable
namespace Backend.Gamedesign;

[Serializable]
public class ModificatorState
{
  public DateTime? endingDate;
  public int level;
  public float progressToNextLevel;
  public float lastProgressToNextLevel;
}
