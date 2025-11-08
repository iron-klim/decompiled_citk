using System;

#nullable disable
namespace Backend.Gamedesign.PseudoModifsSystem;

[AttributeUsage(AttributeTargets.Class)]
public class PseudoModificatorAttribute : Attribute
{
  public int Id;

  public PseudoModificatorAttribute(int Id) => this.Id = Id;
}
