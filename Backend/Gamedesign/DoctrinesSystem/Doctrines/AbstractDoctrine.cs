using Backend.Gamedesign.Utils;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem.Doctrines;

public abstract class AbstractDoctrine
{
  public virtual bool SupportsTransition => false;

  protected bool IsInTransition(GameState gameState)
  {
    return this.SupportsTransition && gameState.doctrineTransitions.ContainsKey(this.DoctrineNumber) && gameState.doctrineTransitions[this.DoctrineNumber].transitionEndDate > gameState.date;
  }

  protected bool IsInProlongedTransition(GameState gameState)
  {
    return this.SupportsTransition && gameState.doctrineTransitions.ContainsKey(this.DoctrineNumber) && gameState.doctrineTransitions[this.DoctrineNumber].transitionEndDate > gameState.date && gameState.doctrineTransitions[this.DoctrineNumber].prolongedTransition;
  }

  public virtual bool NeedTopHorizontalLines => false;

  public virtual bool NeedBottomHorizontalLines => false;

  protected abstract Dictionary<DoctrineState, List<DoctrineState>> IncidentList { get; }

  public List<DoctrineState> GetIncidentStates(DoctrineState state)
  {
    List<DoctrineState> incidentStates;
    if (this.IncidentList.TryGetValue(state, out incidentStates))
      return incidentStates;
    Debug.LogError((object) $"No incident states list for {state} in {this.GetType()}");
    return new List<DoctrineState>();
  }

  public virtual string GetDescription(GameState gameState, DoctrineState variant)
  {
    int num = this.Variants[variant.branch][variant.number];
    return LanguageManager.inst["doctrine_variant_descs", $"var{num}"];
  }

  protected string GetPotentialTransitionDescriptionNoEffects(GameState gameState)
  {
    return LanguageManager.inst["doctrines_window", "transition_potential_message_no_effects"];
  }

  protected string GetTransitionDescription(GameState gameState)
  {
    if (!this.SupportsTransition)
      throw new InvalidOperationException("This doctrine does not support transitions");
    return this.IsInTransition(gameState) ? this.GetOngoingTransitionDescription(gameState, this.IsInProlongedTransition(gameState)) : this.GetPotentialTransitionDescriptionNoEffects(gameState);
  }

  protected string GetOngoingTransitionDescription(GameState gameState, bool prolongedTransition)
  {
    if (!this.SupportsTransition)
      throw new InvalidOperationException("This doctrine does not support transitions");
    DateTime transitionEndDate = gameState.doctrineTransitions[this.DoctrineNumber].transitionEndDate;
    int totalDays = (int) (transitionEndDate - gameState.date).TotalDays;
    string effectsDescription = this.GetTransitionEffectsDescription(gameState, prolongedTransition, gameState.doctrineTransitions[this.DoctrineNumber].newState, totalDays);
    string doctrineVariantName = DoctrineUtils.GetDoctrineVariantName(this.DoctrineNumber, gameState.doctrineTransitions[this.DoctrineNumber].newState);
    return $"{string.Format(LanguageManager.inst["doctrines_window", "transition_ongoing_message"], (object) doctrineVariantName, (object) totalDays, (object) transitionEndDate.ToString("dd.MM.yyyy"))}\n{effectsDescription}";
  }

  public string GetPotentialTransitionDescription(
    GameState gameState,
    bool prolongedTransition,
    DoctrineState newVariant)
  {
    if (!this.SupportsTransition)
      throw new InvalidOperationException("This doctrine does not support transitions");
    int doctrineTransitionTime = DoctrineUtils.GetDoctrineTransitionTime(gameState, prolongedTransition, this.DoctrineNumber);
    string effectsDescription = this.GetTransitionEffectsDescription(gameState, prolongedTransition, newVariant, doctrineTransitionTime);
    DateTime dateTime = gameState.date.AddDays((double) doctrineTransitionTime);
    return $"{string.Format(LanguageManager.inst["doctrines_window", "transition_potential_message"], (object) doctrineTransitionTime, (object) dateTime.ToString("dd.MM.yyyy"))}\n{effectsDescription}";
  }

  protected virtual string GetTransitionEffectsDescription(
    GameState gameState,
    bool prolongedTransition,
    DoctrineState newVariant,
    int daysLeft)
  {
    return string.Empty;
  }

  public DoctrineType DoctrineNumber
  {
    get
    {
      return ((DoctrineAttribute) Attribute.GetCustomAttribute((MemberInfo) this.GetType(), typeof (DoctrineAttribute))).doctrineType;
    }
  }

  public abstract Dictionary<AbstractDoctrine.DoctrineBranchType, int[]> Variants { get; }

  public virtual void ChangeVariant(
    GameState gameState,
    DoctrineState newVariant,
    bool prolongedTransition)
  {
    DoctrineState doctrineState = new DoctrineState(gameState.doctrines[this.DoctrineNumber]);
    Debug.Log((object) doctrineState);
    GameRules gameRules = GameStateManager.inst.GameRules;
    int num = this.DoctrineNumber == DoctrineType.DiplomacyLine || this.DoctrineNumber == DoctrineType.TypeOfEconomy || this.DoctrineNumber == DoctrineType.TypeOfGovernment ? 25 : 15;
    foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (p => p.Value.status == CharacterInfo.PoliticStatus.Alive && p.Key != gameState.gameCharacter)))
    {
      if (DoctrineUtils.LikeDoctrineByPolitican(gameRules, gameState, this.DoctrineNumber, newVariant, keyValuePair.Key))
        keyValuePair.Value.RelationsToPlayer += 5f;
      else if (DoctrineUtils.LikeDoctrineByPolitican(gameRules, gameState, this.DoctrineNumber, newVariant, keyValuePair.Key))
        keyValuePair.Value.RelationsToPlayer -= (float) num;
    }
    gameState.doctrines[this.DoctrineNumber].branch = newVariant.branch;
    gameState.doctrines[this.DoctrineNumber].number = newVariant.number;
    AchievmentUtils.AddAchievementCondition(gameState, 33, 1);
    (int, int) lawAcceptancePrice = DoctrineUtils.GetLawAcceptancePrice(gameState, this.DoctrineNumber, newVariant);
    gameState.PoliticalPower -= (float) lawAcceptancePrice.Item1;
    gameState.Reserve -= lawAcceptancePrice.Item2;
    DoctrineUtils.SetDoctrineBlockingTime(gameState, this.DoctrineNumber);
    DoctrineUtils.HandleDoctrineTransition(gameState, this.DoctrineNumber, doctrineState, prolongedTransition);
  }

  public abstract void DoInfluence(GameState gameState);

  public virtual void DoTransitionInfluence(GameState gameState)
  {
  }

  public void GetConditions(
    GameState gameState,
    GameRules gameRules,
    AbstractDoctrine.DoctrineBranchType newVariantBranch,
    int newVariantNum,
    List<(bool, string)> conditions,
    bool needOnlyDoctrReqs = false)
  {
    GameState gameState1 = gameState;
    GameRules gameRules1 = gameRules;
    DoctrineState newVariant = new DoctrineState();
    newVariant.branch = newVariantBranch;
    newVariant.number = newVariantNum;
    List<(bool, string)> conditions1 = conditions;
    int num = needOnlyDoctrReqs ? 1 : 0;
    this.GetConditions(gameState1, gameRules1, newVariant, conditions1, num != 0);
  }

  public virtual void GetConditions(
    GameState gameState,
    GameRules gameRules,
    DoctrineState newVariant,
    List<(bool, string)> conditions,
    bool needOnlyDoctrReqs = false)
  {
    conditions.Clear();
    if (needOnlyDoctrReqs)
      return;
    (int, int) lawAcceptancePrice = DoctrineUtils.GetLawAcceptancePrice(gameState, this.DoctrineNumber, newVariant);
    conditions.Add((lawAcceptancePrice.Item2 <= gameState.Reserve, $"{LanguageManager.inst["doctrines_window", "reserve_more"]} {lawAcceptancePrice.Item2} <sprite=9>"));
    conditions.Add(((double) lawAcceptancePrice.Item1 <= (double) gameState.PoliticalPower, $"{LanguageManager.inst["doctrines_window", "pp_more"]} {lawAcceptancePrice.Item1} <sprite=4>"));
    int doctrineDistance = DoctrineUtils.GetDoctrineDistance(newVariant, gameState.doctrines[this.DoctrineNumber], this);
    if (doctrineDistance != 1)
      conditions.Add((doctrineDistance == 1, LanguageManager.inst["doctrines_window", "step_limit"]));
    if (gameState.activeModificators.ContainsKey(91))
      conditions.Add((!gameState.activeModificators.ContainsKey(91), $"{LanguageManager.inst["doctrines_window", "noModif"]} «{LanguageManager.inst["modif_names", "modif91"]}»"));
    switch (DoctrineUtils.GetCurrentLawEnactmentType(gameState))
    {
      case LawEnactmentType.Party:
        conditions.Add((DoctrineUtils.GetLawAcceptanceByParty(gameRules, gameState, this.DoctrineNumber, newVariant).result, LanguageManager.inst["doctrines_window", "politic_support"]));
        break;
      case LawEnactmentType.Parliament:
        conditions.Add((DoctrineUtils.GetLawAcceptanceByVotingResults(gameRules, gameState, this.DoctrineNumber, newVariant), LanguageManager.inst["doctrines_window", "faction_support"]));
        break;
      case LawEnactmentType.Referendum:
        conditions.Add((DoctrineUtils.GetLawAcceptanceByReferendum(gameState), $"{LanguageManager.inst["doctrines_window", "public_support"]} {DoctrineUtils.GetForPercentFromReferendum(gameState)}%"));
        break;
    }
    if (!gameState.doctrineChangeBlocks.ContainsKey(this.DoctrineNumber) || !(gameState.doctrineChangeBlocks[this.DoctrineNumber] > gameState.date))
      return;
    conditions.Add((false, string.Format(LanguageManager.inst["doctrines_window", "doctrine_blocked_until"], (object) gameState.doctrineChangeBlocks[this.DoctrineNumber])));
  }

  public abstract void DoIncomeInfluence(
    GameState gameState,
    Dictionary<IncomeSource, float> incomeByIncomeSources);

  public enum DoctrineBranchType
  {
    Central,
    TopLeft,
    Top,
    TopRight,
    BottomLeft,
    Bottom,
    BottomRight,
  }
}
