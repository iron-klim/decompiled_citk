using System;
using System.Reflection;

#nullable disable
namespace Backend.Gamedesign.ScenarioSettings.Scenarios;

public abstract class AbstractScenario
{
  public ScenarioType scenarioType
  {
    get
    {
      return ((ScenarioAttribute) Attribute.GetCustomAttribute((MemberInfo) this.GetType(), typeof (ScenarioAttribute))).scenarioType;
    }
  }

  public abstract void SetUpScenario(
    GameState gameState,
    GameScenario gameScenario,
    GameRules gameRules);
}
