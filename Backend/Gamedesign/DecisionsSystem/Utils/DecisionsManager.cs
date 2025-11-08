using Backend.Gamedesign.DecisionsSystem.Decisions;
using Backend.Interfaces;
using Backend.Managers;
using Backend.OtherUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Utils;

public class DecisionsManager : MonoBehaviour, IInitializable
{
  public static DecisionsManager inst;
  [SerializeField]
  private Dictionary<int, AbstractDecision> decisions = new Dictionary<int, AbstractDecision>();

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    DecisionsManager decisionsManager = this;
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
    DecisionsManager.inst = decisionsManager;
    decisionsManager.OrganizeDecisions();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void OrganizeDecisions()
  {
    foreach (Type typesByAttribute in ReflectionUtils.GetTypesByAttributes(typeof (DecisionAttribute)))
    {
      AbstractDecision instance = Activator.CreateInstance(typesByAttribute) as AbstractDecision;
      this.decisions.Add(instance.Id, instance);
    }
  }

  public DecisionDrawInfo GetDecisionDrawInfo(int decisionId, GameState gameState)
  {
    return this.decisions[decisionId].GetDecisionDrawInfo(gameState);
  }

  public List<int> GetDecisionsIdsForCountry(GameState gameState)
  {
    return this.decisions.Where<KeyValuePair<int, AbstractDecision>>((Func<KeyValuePair<int, AbstractDecision>, bool>) (decision => decision.Value.CheckDisplayConditions(gameState))).Select<KeyValuePair<int, AbstractDecision>, int>((Func<KeyValuePair<int, AbstractDecision>, int>) (decision => decision.Key)).ToList<int>();
  }

  public void GetDecisionsForCountry(
    GameState gameState,
    List<DecisionDrawInfo> decisionsToDisplay,
    int? associatedModificatorId = null,
    (ScienceTree scienceTree, int technologyId)? associatedTechnology = null)
  {
    IEnumerable<KeyValuePair<int, AbstractDecision>> source = this.decisions.Where<KeyValuePair<int, AbstractDecision>>((Func<KeyValuePair<int, AbstractDecision>, bool>) (decision => decision.Value.CheckDisplayConditions(gameState)));
    if (associatedModificatorId.HasValue)
      source = source.Where<KeyValuePair<int, AbstractDecision>>((Func<KeyValuePair<int, AbstractDecision>, bool>) (decision =>
      {
        int? associatedModificatorId1 = decision.Value.AssociatedModificatorId;
        int? nullable = associatedModificatorId;
        return associatedModificatorId1.GetValueOrDefault() == nullable.GetValueOrDefault() & associatedModificatorId1.HasValue == nullable.HasValue;
      }));
    if (associatedTechnology.HasValue)
      source = source.Where<KeyValuePair<int, AbstractDecision>>((Func<KeyValuePair<int, AbstractDecision>, bool>) (decision =>
      {
        (ScienceTree scienceTree, int technologyId)? associatedTechnology1 = decision.Value.AssociatedTechnology;
        (ScienceTree scienceTree, int technologyId)? nullable = associatedTechnology;
        bool hasValue = associatedTechnology1.HasValue;
        if (hasValue != nullable.HasValue)
          return false;
        if (!hasValue)
          return true;
        (ScienceTree scienceTree, int technologyId) valueOrDefault1 = associatedTechnology1.GetValueOrDefault();
        (ScienceTree scienceTree, int technologyId) valueOrDefault2 = nullable.GetValueOrDefault();
        return valueOrDefault1.scienceTree == valueOrDefault2.scienceTree && valueOrDefault1.technologyId == valueOrDefault2.technologyId;
      }));
    decisionsToDisplay.Clear();
    decisionsToDisplay.AddRange((IEnumerable<DecisionDrawInfo>) source.OrderBy<KeyValuePair<int, AbstractDecision>, int>((Func<KeyValuePair<int, AbstractDecision>, int>) (decision => decision.Value.SortingOrder)).Select<KeyValuePair<int, AbstractDecision>, DecisionDrawInfo>((Func<KeyValuePair<int, AbstractDecision>, DecisionDrawInfo>) (decision => decision.Value.GetDecisionDrawInfo(gameState))).OrderBy<DecisionDrawInfo, int>((Func<DecisionDrawInfo, int>) (decision => !decision.conditionsMet ? 1 : 0)));
  }

  public static void TickDecisionTransitions(GameState gameState, GameRules gameRules)
  {
    foreach (KeyValuePair<int, DateTime> keyValuePair in gameState.decisionTransitions.ToList<KeyValuePair<int, DateTime>>())
    {
      if (keyValuePair.Value <= gameState.date)
      {
        AbstractDecision decision = DecisionsManager.inst.decisions[keyValuePair.Key];
        gameState.decisionTransitions.Remove(keyValuePair.Key);
        GameState gameState1 = gameState;
        decision.DoDecisionAfterTransitionEnded(gameState1);
      }
    }
  }

  public void DoButton(GameState gameState, int id)
  {
    this.decisions[id].DoDecision(gameState);
    if (!this.decisions[id].SupportsTransition)
      return;
    gameState.decisionTransitions[id] = gameState.date.AddDays((double) this.decisions[id].TransitionDurationDays);
  }

  public bool AreThereAssociatedDecisions(int modificatorId)
  {
    GameState gameState = GameStateManager.inst.GameState;
    return this.decisions.Values.Any<AbstractDecision>((Func<AbstractDecision, bool>) (decision =>
    {
      int? associatedModificatorId = decision.AssociatedModificatorId;
      int num = modificatorId;
      return associatedModificatorId.GetValueOrDefault() == num & associatedModificatorId.HasValue && decision.CheckDisplayConditions(gameState);
    }));
  }

  public bool AreThereAssociatedDecisions(
    (ScienceTree scienceTree, int technologyId) technology)
  {
    GameState gameState = GameStateManager.inst.GameState;
    return this.decisions.Values.Any<AbstractDecision>((Func<AbstractDecision, bool>) (decision =>
    {
      (ScienceTree scienceTree, int technologyId)? associatedTechnology = decision.AssociatedTechnology;
      (ScienceTree scienceTree, int technologyId) tuple = technology;
      bool hasValue = associatedTechnology.HasValue;
      int num;
      if (!hasValue)
        num = 0;
      else if (!hasValue)
      {
        num = 1;
      }
      else
      {
        (ScienceTree scienceTree, int technologyId) valueOrDefault = associatedTechnology.GetValueOrDefault();
        num = valueOrDefault.scienceTree != tuple.scienceTree ? 0 : (valueOrDefault.technologyId == tuple.technologyId ? 1 : 0);
      }
      return num != 0 && decision.CheckDisplayConditions(gameState);
    }));
  }

  public int? GetAssociatedModificatorId(int decisionId)
  {
    return this.decisions[decisionId].AssociatedModificatorId;
  }

  public (ScienceTree scienceTree, int technologyId)? GetAssociatedTechnology(int decisionId)
  {
    return this.decisions[decisionId].AssociatedTechnology;
  }

  public DecisionClass GetDecisionClass(int decisionId) => this.decisions[decisionId].Class;

  public bool SupportsTransition(int decisionId) => this.decisions[decisionId].SupportsTransition;

  public int GetTransitionDurationDays(int decisionId)
  {
    return DecisionsManager.inst.decisions[decisionId].TransitionDurationDays;
  }
}
