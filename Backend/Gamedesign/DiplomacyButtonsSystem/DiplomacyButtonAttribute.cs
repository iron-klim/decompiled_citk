using System;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem;

[AttributeUsage(AttributeTargets.Class)]
public class DiplomacyButtonAttribute : Attribute
{
  public int Id;

  public DiplomacyButtonAttribute(int Id) => this.Id = Id;
}
