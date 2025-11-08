using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(49)]
public class Decision49 : AbstractDecision
{
  private const int EFFECT_MODIF = -5;
  private readonly int MONEY = 50;
  private readonly int LEVEL = 1;

  public override bool SupportsTransition => true;

  public override int TransitionDurationDays => 90;

  public override int SortingOrder => this.Id;

  public override DecisionClass Class => DecisionClass.Accepted;

  public override (ScienceTree scienceTree, int technologyId)? AssociatedTechnology
  {
    get => new (ScienceTree, int)?((ScienceTree.Agriculture, 9));
  }

  public override int? AssociatedModificatorId => new int?(30);

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState) => gameState.Reserve -= this.MONEY;

  public override void DoDecisionAfterTransitionEnded(GameState gameState)
  {
    bool flag = gameState.technologies[ScienceTree.American][8].state != TechnologyStatus.TechnologyState.Completed;
    CountryUtils.ChangeZoneRelations(gameState, flag ? 25f : 10f);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str => str.Value.economyAlliance == Country.EconomyAllianceType.COMECON && str.Key != 0)))
      keyValuePair.Value.RelationshipWithPlayer += flag ? 25f : 10f;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str =>
    {
      if (str.Value.economyAlliance != Country.EconomyAllianceType.None || str.Key == Countries.USSR)
        return false;
      Countries? puppetOf = str.Value.puppetOf;
      Countries countries = Countries.USSR;
      return !(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue);
    })))
      keyValuePair.Value.RelationshipWithPlayer += flag ? -15f : -5f;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (str =>
    {
      if (str.Key == Countries.USSR)
        return false;
      Countries? puppetOf = str.Value.puppetOf;
      Countries countries = Countries.USSR;
      return !(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue);
    })))
      keyValuePair.Value.ForeignPolicyVector += flag ? 15f : 5f;
    gameState.AmericanEconomyLevel -= flag ? 15f : 5f;
    gameState.AmericanPopularHappiness -= flag ? 15f : 5f;
    gameState.Export += flag ? 25f : 10f;
    if (gameState.countries[Countries.France].economyAlliance == Country.EconomyAllianceType.EU)
      gameState.marketCaptured[MarketEuropeZone.France] += flag ? 15f : 5f;
    if (gameState.countries[Countries.Britain].economyAlliance == Country.EconomyAllianceType.EU)
      gameState.marketCaptured[MarketEuropeZone.Britain] += flag ? 15f : 5f;
    if (gameState.countries[gameState.regionsStorage[Regions.MainFRG]].economyAlliance == Country.EconomyAllianceType.EU)
      gameState.marketCaptured[MarketEuropeZone.Germany] += flag ? 15f : 5f;
    gameState.marketCaptured[MarketEuropeZone.SmallCountries] += flag ? 15f : 5f;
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
      decisionType = DecisionType.FoodDecision,
      conditions = EventUtils.GenerateConditions(first, second, third),
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0
    };
  }

  private void CreateDecisionCondition(
    GameState gameState,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter = conditionFormatters[0];
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!c.Value.activeInGame)
        return false;
      return c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO || c.Value.economyAlliance == Country.EconomyAllianceType.EU;
    })))
      conditionFormatter.CheckEvent(gameState, 250, true);
    DecisionState decisionState;
    if (gameState.activeDecisions.TryGetValue(this.Id, out decisionState) && decisionState.cooldown.HasValue)
      conditionFormatter.AddTimeCondition(gameState, gameState.activeDecisions[this.Id]);
    conditionFormatter.AddDecisionTransit(gameState, this.Id);
    conditionFormatter.AddDecisionAcceptedCondition(gameState, this.Id - 1, true);
    conditionFormatter.AddTechCondition(gameState, this.AssociatedTechnology.Value.scienceTree, this.AssociatedTechnology.Value.technologyId, true);
    conditionFormatter.AddModifiesActiveCondition(gameState, 64 /*0x40*/, false);
    conditionFormatter.AddReserveCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter.AddExportCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter.AddReserveCondition(gameState, this.MONEY, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateDecisionDescription(GameState gameState, params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    bool flag = gameState.technologies[ScienceTree.American][8].state != TechnologyStatus.TechnologyState.Completed;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter4 = textFormatters[3];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter5 = textFormatters[5];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter6 = textFormatters[6];
    double num = (double) -this.MONEY;
    textFormatter1.AddReserveAction((float) num);
    textFormatter5.AddCountryEconomyAllianceRels(gameState, flag ? 25f : 10f, Country.EconomyAllianceType.COMECON, change_color: true);
    textFormatter5.AddCountryZoneRelations(flag ? 25f : 10f, change_color: true);
    textFormatter5.AddText($"{LanguageManager.inst["decision_desc", "decision35var0"]}: {(flag ? -15 : -5)}", "#FF0000");
    textFormatter5.AddDiplomacyVector(gameState, Countries.USSR, flag ? 15f : 5f, true, change_color: true);
    textFormatter5.AddExport(flag ? 25f : 10f, change_color: true);
    if (gameState.countries[Countries.France].economyAlliance == Country.EconomyAllianceType.EU)
      textFormatter5.AddCapturedMarketZoneInfluence(gameState, flag ? 15f : 5f, MarketEuropeZone.France);
    if (gameState.countries[Countries.Britain].economyAlliance == Country.EconomyAllianceType.EU)
      textFormatter5.AddCapturedMarketZoneInfluence(gameState, flag ? 15f : 5f, MarketEuropeZone.Britain);
    if (gameState.countries[gameState.regionsStorage[Regions.MainFRG]].economyAlliance == Country.EconomyAllianceType.EU)
      textFormatter5.AddCapturedMarketZoneInfluence(gameState, flag ? 15f : 5f, MarketEuropeZone.Germany);
    textFormatter5.AddCapturedMarketZoneInfluence(gameState, flag ? 15f : 5f, MarketEuropeZone.SmallCountries);
    textFormatter5.AddAmericanEconomyLevel(gameState, flag ? -15f : -5f, change_color: true);
    textFormatter5.AddAmericanPopularHappiness(gameState, flag ? -15f : -5f, change_color: true);
    textFormatter5.AddText(string.Format(LanguageManager.inst["modif_names", "modifGet"], (object) LanguageManager.inst["modif_names", "modif29"], (object) $"<color=#006400>{LanguageManager.inst["statistic_values_names", "CompetitivenessLevel"]}: +2</color>"));
    textFormatter6.AddText(string.Format(LanguageManager.inst["decision_desc", "decision49var1"], (object) CountryUtils.GetCountryName(gameState, Countries.USA, true)));
  }
}
