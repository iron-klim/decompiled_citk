using System;

#nullable disable
namespace Backend.Gamedesign;

[Serializable]
public class DecisionState
{
  public int level;
  public DateTime? cooldown;
  public bool enabled;
}
