using System;

#nullable disable
namespace Backend.Gamedesign.ModifsSystem;

[AttributeUsage(AttributeTargets.Class)]
public class ModificatorAttribute : Attribute
{
  public int Id;

  public ModificatorAttribute(int Id) => this.Id = Id;
}
