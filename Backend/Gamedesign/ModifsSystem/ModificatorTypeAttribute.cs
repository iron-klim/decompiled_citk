using System;

#nullable disable
namespace Backend.Gamedesign.ModifsSystem;

[AttributeUsage(AttributeTargets.Class)]
public class ModificatorTypeAttribute : Attribute
{
  public ModificatorStateType type;

  public ModificatorTypeAttribute(ModificatorStateType type) => this.type = type;
}
