using System;

#nullable disable
namespace Backend.Gamedesign.ScenarioSettings;

[AttributeUsage(AttributeTargets.Class)]
public class ScenarioAttribute : Attribute
{
  public ScenarioType scenarioType;

  public ScenarioAttribute(ScenarioType scenarioType) => this.scenarioType = scenarioType;
}
