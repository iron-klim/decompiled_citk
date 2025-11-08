using System;

#nullable disable
namespace Backend.Gamedesign.TechnologiesSystem;

[AttributeUsage(AttributeTargets.Class)]
public class TechnologyAttribute : Attribute
{
  public ScienceTree scienceTree;

  public TechnologyAttribute(ScienceTree scienceTree) => this.scienceTree = scienceTree;
}
