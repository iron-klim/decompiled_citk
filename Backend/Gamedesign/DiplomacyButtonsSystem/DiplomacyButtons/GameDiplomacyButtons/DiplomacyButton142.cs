using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(142)]
public class DiplomacyButton142 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    HashSet<Countries> countriesSet1 = new HashSet<Countries>();
    countriesSet1.Add(Countries.Iran);
    countriesSet1.Add(Countries.Thailand);
    countriesSet1.Add(Countries.Laos);
    countriesSet1.Add(Countries.Kampuchia);
    countriesSet1.Add(Countries.SriLanka);
    countriesSet1.Add(Countries.Birma);
    countriesSet1.Add(Countries.Bhutan);
    countriesSet1.Add(Countries.Nepal);
    countriesSet1.Add(Countries.Indonesia);
    countriesSet1.Add(Countries.Malaysia);
    countriesSet1.Add(Countries.Philippines);
    countriesSet1.Add(Countries.Bangladesh);
    HashSet<Countries> countriesSet2 = new HashSet<Countries>()
    {
      Countries.California,
      Countries.Texas,
      Countries.Chicago,
      Countries.CSA,
      Countries.NewEngland,
      Countries.NorthWestImperative
    };
    if (countriesSet1.Contains(country))
      return true;
    if (gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!c.Value.activeInGame)
        return false;
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = Countries.USSR;
      return !(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue);
    })) < 6 && !countriesSet2.Contains(country))
    {
      switch (country1.zoneType)
      {
        case Country.ZoneType.NorthAmerica:
        case Country.ZoneType.SouthAmerica:
        case Country.ZoneType.Oceania:
          return !country1.isCoupAvailable;
      }
    }
    return false;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    CountryUtils.ClearDiplomacyButtonsForCountry(gameState, country);
    gameState.countries[country].RelationshipWithPlayer = 100f;
    gameState.countries[country].ForeignPolicyVector = 100f;
    gameState.countries[country].LiberalizationVector = 0.0f;
    gameState.countries[country].hasBase = Country.BasesType.Soviet;
    gameState.PoliticalPower -= 50f;
    gameState.SpecialServices -= 5f;
    gameState.Combatability -= 15f;
    gameState.ArmyQuantityLevel -= 10f;
    gameState.countries[country].underOurSanctions = false;
    if (gameState.countries[country].militaryAlliance == Country.MilitaryAllianceType.OfficialNeutrality)
      gameState.countries[country].militaryAlliance = Country.MilitaryAllianceType.None;
    Countries? puppetOf = gameState.countries[country].puppetOf;
    Countries playerCountry = gameState.playerCountry;
    if (!(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue))
    {
      gameState.countries[country].puppetOf = new Countries?(gameState.playerCountry);
      gameState.countries[country].puppetType = Country.PuppetType.Occupied;
    }
    gameState.countries[country].governmentType = new Country.GovernmentType?(gameState.countries[gameState.playerCountry].governmentType.Value);
    gameState.countries[country].rulingPartyName = CountryUtils.GetPartyNameFromGovernmentType(gameState.countries[country].governmentType.Value);
    base.DoButton(gameState, country);
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    (Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3) = EventUtils.CreateButtonEffectFormatters();
    (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter third) = EventUtils.CreateButtonConditionFormatters();
    this.CreateButtonCondition(gameState, country, first, second, third);
    this.CreateButtonDescription(gameState, country, textFormatter1, textFormatter2, textFormatter3);
    return new DiplomacyButtonDrawInfo()
    {
      buttonName = EventUtils.GetButtonName(gameState, this.Id, country, this.ButtonType),
      diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Military,
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      isActive = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      conditionsText = EventUtils.GenerateConditions(first, second, third),
      buttonDescription = EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3)
    };
  }

  private void CreateButtonCondition(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    conditionFormatter1.AddCombatabilityCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddKGBPowerCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddWarheadsQuantityCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddArmyQuantityLevelCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddCheckUnderOurInfl(gameState, country, false);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddMilitaryAllianceCount(gameState, 0, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal, Country.MilitaryAllianceType.NATO);
    conditionFormatter1.HasCountryNuclearWeapon(gameState, country, false);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddPoliticalPower(-50f);
    textFormatter1.AddArmyQuantityLevel(-10f);
    textFormatter1.AddCombatability(-15f);
    textFormatter1.AddSpecialServices(-5f);
    textFormatter1.AddCountryRelations(gameState, 100f, country, change_name: true, equal: true);
    textFormatter1.AddDiplomacyVector(gameState, 100f, country, change_name: true, equal: true);
    textFormatter1.AddCountryBase(gameState, country, Countries.USSR, true, true);
    if (gameState.countries[country].militaryAlliance == Country.MilitaryAllianceType.OfficialNeutrality)
      textFormatter1.AddCountryMilitaryAlliance(false, gameState, country, Country.MilitaryAllianceType.OfficialNeutrality);
    Countries? puppetOf = gameState.countries[country].puppetOf;
    Countries playerCountry = gameState.playerCountry;
    if (!(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue))
      textFormatter1.AddChangePuppetType(gameState, country, gameState.playerCountry, Country.PuppetType.Occupied, change_name2: true);
    textFormatter1.AddCountryIdeology(gameState, country, gameState.countries[gameState.playerCountry].governmentType.Value);
  }
}
