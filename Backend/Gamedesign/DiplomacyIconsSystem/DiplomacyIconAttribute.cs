using System;

#nullable disable
namespace Backend.Gamedesign.DiplomacyIconsSystem;

[AttributeUsage(AttributeTargets.Class)]
public class DiplomacyIconAttribute : Attribute
{
  public int Id;

  public DiplomacyIconAttribute(int Id) => this.Id = Id;
}
