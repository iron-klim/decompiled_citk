using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(142)]
public class Decision142 : AbstractDecision
{
  private const int POLITPOWER = 300;

  public override int SortingOrder => this.Id;

  public override bool CheckDisplayConditions(GameState gameState)
  {
    return gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.WarsawPact;
  }

  public override DecisionClass Class => DecisionClass.Accepted;

  public override void DoDecision(GameState gameState)
  {
    HashSet<Country.ZoneType> zoneTypes = new HashSet<Country.ZoneType>()
    {
      Country.ZoneType.EastEurope,
      Country.ZoneType.WestEurope
    };
    List<Countries> list = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (c.Value.militaryAlliance == Country.MilitaryAllianceType.None && c.Value.economyAlliance == Country.EconomyAllianceType.COMECON)
      {
        Countries? puppetOf = c.Value.puppetOf;
        Countries playerCountry = gameState.playerCountry;
        if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && ((double) c.Value.RelationshipWithPlayer > 70.0 && (double) c.Value.ForeignPolicyVector > 75.0 || c.Value.puppetType == Country.PuppetType.PuppetOtherState) && !CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(c.Key) && c.Key != gameState.playerCountry)
          return zoneTypes.Contains(c.Value.zoneType);
      }
      return false;
    })).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (c => c.Key)).ToList<Countries>();
    gameState.eventsDone.Remove(300);
    gameState.eventsDone.Remove(301);
    gameState.countries[gameState.playerCountry].militaryAlliance = Country.MilitaryAllianceType.WarsawPact;
    foreach (Countries key in list)
      gameState.countries[key].militaryAlliance = Country.MilitaryAllianceType.WarsawPact;
    gameState.PoliticalPower -= 300f;
    gameState.Reserve -= list.Count * 15;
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
      result = EventUtils.GenerateDecisionEffects(gameState, effectFormatters),
      decisionType = DecisionType.DiplomaticDecision,
      conditions = EventUtils.GenerateConditions(first, second, third),
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0
    };
  }

  private void CreateDecisionCondition(
    GameState gameState,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    HashSet<Country.ZoneType> zoneTypes = new HashSet<Country.ZoneType>()
    {
      Country.ZoneType.EastEurope,
      Country.ZoneType.WestEurope
    };
    List<Countries> list = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (c.Value.militaryAlliance == Country.MilitaryAllianceType.None && c.Value.economyAlliance == Country.EconomyAllianceType.COMECON)
      {
        Countries? puppetOf = c.Value.puppetOf;
        Countries playerCountry = gameState.playerCountry;
        if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && ((double) c.Value.RelationshipWithPlayer > 70.0 && (double) c.Value.ForeignPolicyVector > 75.0 || c.Value.puppetType == Country.PuppetType.PuppetOtherState) && !CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(c.Key) && c.Key != gameState.playerCountry)
          return zoneTypes.Contains(c.Value.zoneType);
      }
      return false;
    })).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (c => c.Key)).ToList<Countries>();
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    conditionFormatter1.AddMilitaryAllianceCondition(gameState, gameState.playerCountry, false, Country.MilitaryAllianceType.WarsawPact);
    if (gameState.countries[gameState.playerCountry].militaryAlliance != Country.MilitaryAllianceType.None)
      conditionFormatter1.AddMilitaryAllianceCondition(gameState, gameState.playerCountry, false, gameState.countries[gameState.playerCountry].militaryAlliance);
    conditionFormatter1.AddReserveCondition(gameState, list.Count * 15, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddEconomyAllianceCondition(gameState, gameState.playerCountry, true, Country.EconomyAllianceType.COMECON);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 300, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddAveragePolitburoRelationsToCharacterCondition(gameState, gameState.gameCharacter, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddCombatabilityCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddWarheadsQuantityCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddCondition(string.Format(LanguageManager.inst["decision_desc", "decision143var1"], (object) list.Count), list.Count > 5);
  }

  private void CreateDecisionDescription(GameState gameState, params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    HashSet<Country.ZoneType> zoneTypes = new HashSet<Country.ZoneType>()
    {
      Country.ZoneType.EastEurope,
      Country.ZoneType.WestEurope
    };
    List<Countries> list = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (c.Value.militaryAlliance == Country.MilitaryAllianceType.None && c.Value.economyAlliance == Country.EconomyAllianceType.COMECON)
      {
        Countries? puppetOf = c.Value.puppetOf;
        Countries playerCountry = gameState.playerCountry;
        if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && ((double) c.Value.RelationshipWithPlayer > 70.0 && (double) c.Value.ForeignPolicyVector > 75.0 || c.Value.puppetType == Country.PuppetType.PuppetOtherState) && !CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(c.Key) && c.Key != gameState.playerCountry)
          return zoneTypes.Contains(c.Value.zoneType);
      }
      return false;
    })).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (c => c.Key)).ToList<Countries>();
    string str = list != null ? string.Join(", ", list.Select<Countries, string>((Func<Countries, string>) (c => CountryUtils.GetCountryName(gameState, c, true)))) : (string) null;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    if (str != null)
      textFormatter1.AddText($"{LanguageManager.inst["decision_desc", "decision142var0"]}: {str}");
    textFormatter1.AddReserveAction((float) (-list.Count * 15));
    textFormatter1.AddPoliticalPower(-300f);
  }
}
