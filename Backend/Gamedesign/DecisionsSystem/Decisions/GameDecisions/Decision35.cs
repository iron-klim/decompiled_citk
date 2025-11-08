using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(35)]
public class Decision35 : AbstractDecision
{
  private readonly int MONEY = 150;

  public override bool SupportsTransition => true;

  public override int TransitionDurationDays => 90;

  public override int SortingOrder => this.Id;

  public override DecisionClass Class => DecisionClass.Accepted;

  public override (ScienceTree scienceTree, int technologyId)? AssociatedTechnology
  {
    get => new (ScienceTree, int)?((ScienceTree.SpaceProgram, 8));
  }

  public override int? AssociatedModificatorId => new int?(28);

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState) => gameState.Reserve -= this.MONEY;

  public override void DoDecisionAfterTransitionEnded(GameState gameState)
  {
    bool flag = gameState.technologies[ScienceTree.American][7].state != TechnologyStatus.TechnologyState.Completed;
    ++gameState.activeModificators[28].level;
    CountryUtils.ChangeZoneRelations(gameState, flag ? 25f : 10f);
    gameState.countries[Countries.USA].RelationshipWithPlayer += flag ? 50f : 25f;
    gameState.countries[Countries.China].RelationshipWithPlayer += flag ? 50f : 25f;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str => str.Value.economyAlliance == Country.EconomyAllianceType.COMECON && str.Key != 0)))
      keyValuePair.Value.RelationshipWithPlayer += flag ? 25f : 10f;
    foreach (Country republicsOfPlayerValue in CountryUtils.GetRepublicsOfPlayerValues(gameState))
      republicsOfPlayerValue.RelationshipWithPlayer += flag ? 25f : 10f;
    if (flag)
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str =>
      {
        if (str.Value.economyAlliance != Country.EconomyAllianceType.None || str.Key == Countries.USSR)
          return false;
        Countries? puppetOf = str.Value.puppetOf;
        Countries countries = Countries.USSR;
        return !(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue);
      })))
        keyValuePair.Value.RelationshipWithPlayer += 10f;
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str =>
      {
        if (str.Key == Countries.USSR)
          return false;
        Countries? puppetOf = str.Value.puppetOf;
        Countries countries = Countries.USSR;
        return !(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue);
      })))
        keyValuePair.Value.ForeignPolicyVector += 5f;
    }
    CountryUtils.MakeBoundaryForCountry(gameState);
    this.ActivateDecision(gameState, this.Class);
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
      description = EventUtils.FormatDecisionDescription(this.Id),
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
    conditionFormatter.AddDecisionTransit(gameState, this.Id);
    conditionFormatter.AddDecisionAcceptedCondition(gameState, this.Id - 1, true);
    GameState gameState1 = gameState;
    (ScienceTree, int)? associatedTechnology = this.AssociatedTechnology;
    int tree = (int) associatedTechnology.Value.Item1;
    associatedTechnology = this.AssociatedTechnology;
    int num = associatedTechnology.Value.Item2;
    conditionFormatter.AddTechCondition(gameState1, (ScienceTree) tree, num, true);
    conditionFormatter.AddReserveCondition(gameState, this.MONEY, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateDecisionDescription(GameState gameState, params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    bool flag = gameState.technologies[ScienceTree.American][7].state != TechnologyStatus.TechnologyState.Completed;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[2];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[3];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter4 = textFormatters[5];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter5 = textFormatters[6];
    GameState gameState1 = gameState;
    int num1 = this.AssociatedModificatorId.Value;
    string modificatorString = this.GetModificatorString(gameState);
    textFormatter3.AddLevelModifies(gameState1, num1, 1, addEffects: modificatorString);
    double num2 = (double) -this.MONEY;
    textFormatter1.AddReserveAction((float) num2);
    textFormatter4.AddCountryRelations(gameState, flag ? 50f : 25f, Countries.USA, change_name: true);
    textFormatter4.AddCountryRelations(gameState, flag ? 50f : 25f, Countries.China, change_name: true);
    textFormatter4.AddCountryEconomyAllianceRels(gameState, flag ? 25f : 10f, Country.EconomyAllianceType.COMECON);
    textFormatter4.AddCountryZoneRelations(flag ? 25f : 10f);
    textFormatter4.AddSubjectRels(gameState, Countries.USSR, flag ? 25f : 10f, change_name: true);
    if (flag)
    {
      textFormatter4.AddText(LanguageManager.inst["decision_desc", "decision35var0"] + ": +10", "#00e600");
      textFormatter4.AddDiplomacyVector(gameState, Countries.USSR, 5f, true);
    }
    textFormatter5.AddText(string.Format(LanguageManager.inst["decision_desc", "decision35var1"], (object) CountryUtils.GetCountryName(gameState, Countries.USA, true)));
  }

  private string GetModificatorString(GameState gameState)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    int num = 4;
    textFormatter.AddSomethingByLevel("UnityLevel", (float) num / 3f, 0.33f, "#00e600");
    textFormatter.AddScienceByLevel("physic_points", (float) num * 1.5f, 1.5f, "#00e600");
    textFormatter.AddScienceByLevel("civil_points", (float) num, 1f, "#00e600");
    textFormatter.AddSomethingByLevel("AmericanPopularHappiness", (float) -num / 2.5f, -0.4f, "#00e600");
    return textFormatter.NewFinalizeInColor();
  }
}
