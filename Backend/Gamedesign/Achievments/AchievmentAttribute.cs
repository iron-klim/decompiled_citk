using System;

#nullable disable
namespace Backend.Gamedesign.Achievments;

[AttributeUsage(AttributeTargets.Class)]
public class AchievmentAttribute : Attribute
{
  public int type;

  public AchievmentAttribute(int type) => this.type = type;
}
