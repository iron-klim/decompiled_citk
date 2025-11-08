using Backend.Gamedesign.PseudoModifsSystem.Modificators;
using Backend.Interfaces;
using Backend.OtherUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.PseudoModifsSystem.Utils;

public class PseudoModifsManager : MonoBehaviour, IInitializable
{
  public static PseudoModifsManager inst;
  [SerializeField]
  private Dictionary<int, AbstractPseudoModificator> modifs = new Dictionary<int, AbstractPseudoModificator>();

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    PseudoModifsManager pseudoModifsManager = this;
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
    PseudoModifsManager.inst = pseudoModifsManager;
    pseudoModifsManager.OrganizeModifs();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void OrganizeModifs()
  {
    foreach (Type typesByAttribute in ReflectionUtils.GetTypesByAttributes(typeof (PseudoModificatorAttribute)))
    {
      AbstractPseudoModificator instance = Activator.CreateInstance(typesByAttribute) as AbstractPseudoModificator;
      this.modifs.Add(instance.Id, instance);
    }
  }

  public void TickPseudoModifs(GameState gameState, GameRules gameRules)
  {
    List<int> intList = new List<int>();
    foreach (KeyValuePair<int, DateTime> pseudoModificator in gameState.activePseudoModificators)
    {
      if (pseudoModificator.Value <= gameState.date)
        intList.Add(pseudoModificator.Key);
      else
        this.modifs[pseudoModificator.Key].Tick(gameState, gameRules);
    }
    foreach (int key in intList)
    {
      this.modifs[key].OnDeactivated(gameState, gameRules);
      gameState.activePseudoModificators.Remove(key);
    }
  }

  public void ActivatePseudoModif(
    int id,
    GameState gameState,
    GameRules gameRules,
    DateTime endDate)
  {
    gameState.activePseudoModificators[id] = endDate;
    this.modifs[id].OnActivated(gameState, gameRules);
  }

  public PseudoModifDrawInfo GetPseudoModifDrawInfo(
    int id,
    GameState gameState,
    GameRules gameRules)
  {
    return this.modifs[id].GetDrawInfo(gameRules);
  }
}
