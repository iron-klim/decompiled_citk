using Backend.Gamedesign.EndingsSystem.Endings;
using Backend.Gamedesign.Utils;
using Backend.Interfaces;
using Backend.Managers;
using Backend.Managers.Steam;
using Backend.OtherUtils;
using Frontend.Ending;
using Frontend.SceneLoadManagement;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.EndingsSystem.Utils;

public class EndingsManager : MonoBehaviour, IInitializable
{
  public static EndingsManager inst;
  [SerializeField]
  private Dictionary<int, AbstractEnding> endings = new Dictionary<int, AbstractEnding>();

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    EndingsManager endingsManager = this;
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
    EndingsManager.inst = endingsManager;
    endingsManager.OrganizeEndings();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void OrganizeEndings()
  {
    foreach (Type typesByAttribute in ReflectionUtils.GetTypesByAttributes(typeof (EndingAttribute)))
    {
      AbstractEnding instance = Activator.CreateInstance(typesByAttribute) as AbstractEnding;
      this.endings.Add(instance.EndingNumber, instance);
    }
  }

  public int? GetActiveEnding(GameState gameState)
  {
    return this.endings.Select<KeyValuePair<int, AbstractEnding>, AbstractEnding>((Func<KeyValuePair<int, AbstractEnding>, AbstractEnding>) (pair => pair.Value)).FirstOrDefault<AbstractEnding>((Func<AbstractEnding, bool>) (ending => ending.TestConditions(gameState)))?.EndingNumber;
  }

  public void ExecuteEnding(int number, GameState gameState)
  {
    GameScenario gameScenario = GameStateManager.inst.GameScenario;
    GameRules gameRules = GameStateManager.inst.GameRules;
    EndingSceneController.PrepareToDrawEnding(this.endings[number].GetEndingDrawInfos(gameState).Append<EndingDrawInfo>(EndingsUtils.GetFormattedEndingLeaderPoints(gameState, gameRules)).ToList<EndingDrawInfo>(), this.endings[number].CanContinueGameAfterEnding);
    SceneLoadManager.inst.LoadScene(17);
    AchievmentsManager.inst.TickEndingAchievements(gameState, gameScenario, gameRules);
  }
}
