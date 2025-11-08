using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(28)]
public class Decision28 : AbstractDecision
{
  private int GetMoney(GameState gameState) => this.IsActive(gameState) ? 25 : 150;

  public override bool SupportsTransition => false;

  public override int TransitionDurationDays => 0;

  public override int SortingOrder => this.Id;

  public override DecisionClass Class => DecisionClass.Activated;

  public override (ScienceTree scienceTree, int technologyId)? AssociatedTechnology
  {
    get => new (ScienceTree, int)?((ScienceTree.SpaceProgram, 4));
  }

  public override int? AssociatedModificatorId => new int?(27);

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState)
  {
    if (!gameState.eventsDone.ContainsKey(249))
      EventManager.inst.ProccessEventImmediately(gameState, 249, true);
    gameState.Reserve -= this.GetMoney(gameState);
    if (!this.IsActive(gameState))
    {
      gameState.activeModificators.Add(27, new ModificatorState()
      {
        level = 1
      });
    }
    else
    {
      CountryUtils.ChangeZoneRelations(gameState, 10f);
      gameState.countries[Countries.USA].RelationshipWithPlayer += 25f;
      gameState.activeModificators.Remove(27);
    }
    CountryUtils.MakeBoundaryForCountry(gameState);
    this.ActivateDecision(gameState, this.Class);
  }

  public override void DoDecisionAfterTransitionEnded(GameState gameState)
  {
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] effectFormatters = EventUtils.CreateDecisionEffectFormatters();
    (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter third) = EventUtils.CreateButtonConditionFormatters();
    this.CreateDecisionCondition(gameState, first, second, third);
    this.CreateDecisionDescription(gameState, effectFormatters);
    return new DecisionDrawInfo()
    {
      Id = this.Id,
      title = EventUtils.FormatDecisionTitle(this.Id, this.Class),
      description = EventUtils.FormatDecisionDescription(this.Id, !gameState.activeModificators.ContainsKey(27) ? "decision28var1" : "decision28var0"),
      result = EventUtils.GenerateDecisionEffects(gameState, effectFormatters, days: this.TransitionDurationDays, transit: this.SupportsTransition, Id: this.Id),
      decisionType = DecisionType.SpaceDecision,
      conditions = EventUtils.GenerateConditions(first, second, third),
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0
    };
  }

  private void CreateDecisionCondition(
    GameState gameState,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter = conditionFormatters[0];
    DecisionState decisionState;
    if (gameState.activeDecisions.TryGetValue(this.Id, out decisionState) && decisionState.cooldown.HasValue)
      conditionFormatter.AddTimeCondition(gameState, gameState.activeDecisions[this.Id]);
    EventCompletionState eventCompletionState;
    if (gameState.eventsDone.TryGetValue(249, out eventCompletionState) && eventCompletionState.choice == 0)
    {
      bool flag = gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
      {
        if (!c.Value.activeInGame)
          return false;
        return c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO && gameState.countries[gameState.playerCountry].militaryAlliance > Country.MilitaryAllianceType.PartnershipNATO || c.Value.militaryAlliance == Country.MilitaryAllianceType.AACS;
      }));
      conditionFormatter.AddCondition(LanguageManager.inst["events", "events249Adds1"], !flag);
    }
    conditionFormatter.AddTechCondition(gameState, this.AssociatedTechnology.Value.scienceTree, this.AssociatedTechnology.Value.technologyId, true);
    conditionFormatter.AddDecisionAcceptedCondition(gameState, this.Id - 1, true);
    conditionFormatter.AddPoliticLoyaltyCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter.AddReserveCondition(gameState, this.GetMoney(gameState), Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    ModificatorState modificatorState;
    if (!gameState.activeModificators.TryGetValue(53, out modificatorState) || modificatorState.level != 1 || gameState.activeModificators.ContainsKey(27))
      return;
    conditionFormatter.AddModifiesActiveCondition(gameState, 53, false);
  }

  private void CreateDecisionDescription(GameState gameState, params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[2];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[3];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter4 = textFormatters[5];
    GameState gameState1 = gameState;
    int? associatedModificatorId = this.AssociatedModificatorId;
    int num1 = associatedModificatorId.Value;
    Dictionary<int, ModificatorState> activeModificators = gameState.activeModificators;
    associatedModificatorId = this.AssociatedModificatorId;
    int key = associatedModificatorId.Value;
    int num2 = activeModificators.ContainsKey(key) ? 0 : 1;
    string modificatorString = this.GetModificatorString(gameState);
    textFormatter3.AddActiveModifiesDecision(gameState1, num1, num2 != 0, addEffects: modificatorString);
    if (!gameState.eventsDone.ContainsKey(249))
      textFormatter1.AddActiveEvent("events249Title");
    textFormatter1.AddReserveAction((float) -this.GetMoney(gameState));
    if (!gameState.activeModificators.ContainsKey(27))
      return;
    textFormatter1.AddCountryZoneRelations(10f, change_color: true);
    textFormatter1.AddCountryRelations(gameState, 25f, Countries.USA, change_color: true, change_name: true);
  }

  private string GetModificatorString(GameState gameState)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
    {
      textFormatter.AddAmericanPopularHappiness(gameState, -3f, change_color: true);
      textFormatter.AddAmericanEconomyLevel(gameState, -3f, change_color: true);
    }
    else
    {
      if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
      {
        textFormatter.AddCountryMilitaryAllianceDiplomacyVector(gameState, 3f, Country.MilitaryAllianceType.NATO);
        textFormatter.AddCountryMilitaryAllianceDiplomacyVector(gameState, 3f, Country.MilitaryAllianceType.PartnershipNATO);
      }
      else if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.AACS)))
        textFormatter.AddCountryMilitaryAllianceDiplomacyVector(gameState, 3f, Country.MilitaryAllianceType.AACS);
      textFormatter.AddCountryZoneDiplomacyVector(3f, Country.ZoneType.EastEurope);
      textFormatter.AddCountryZoneDiplomacyVector(3f, Country.ZoneType.SovietZone);
    }
    textFormatter.AddRadicalsPower(3f);
    textFormatter.AddIntelligentsiaLoyalty(-3f);
    textFormatter.AddText(string.Format(LanguageManager.inst["modif_desc", "modif27var0"], (object) CountryUtils.GetCountryName(gameState, Countries.USSR, true), (object) -5), "#FF0000");
    return textFormatter.NewFinalizeInColor();
  }
}
