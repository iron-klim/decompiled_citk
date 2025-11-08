using Backend.Gamedesign.ScenarioSettings.Scenarios;
using Backend.Interfaces;
using Backend.OtherUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.ScenarioSettings.Utils;

public class ScenarioSettingsManager : MonoBehaviour, IInitializable
{
  public static ScenarioSettingsManager inst;
  [SerializeField]
  private Dictionary<ScenarioType, AbstractScenario> scenarios = new Dictionary<ScenarioType, AbstractScenario>();

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    ScenarioSettingsManager scenarioSettingsManager = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    ScenarioSettingsManager.inst = scenarioSettingsManager;
    scenarioSettingsManager.OrganizeScenarios();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void OrganizeScenarios()
  {
    foreach (Type typesByAttribute in ReflectionUtils.GetTypesByAttributes(typeof (ScenarioAttribute)))
    {
      AbstractScenario instance = Activator.CreateInstance(typesByAttribute) as AbstractScenario;
      this.scenarios.Add(instance.scenarioType, instance);
    }
  }

  public AbstractScenario GetScenarioSettings(ScenarioType scenarioType)
  {
    return this.scenarios[scenarioType];
  }
}
