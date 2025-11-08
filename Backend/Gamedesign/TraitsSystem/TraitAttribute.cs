using System;

#nullable disable
namespace Backend.Gamedesign.TraitsSystem;

[AttributeUsage(AttributeTargets.Class)]
public class TraitAttribute : Attribute
{
  public Traits trait;

  public TraitAttribute(Traits trait) => this.trait = trait;
}
