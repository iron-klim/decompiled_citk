using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(146)]
public class DiplomacyButton146 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    if (country == Countries.USA || gameState.countries[country].nuclearPower)
      return false;
    switch (gameState.countries[country].militaryAlliance)
    {
      case Country.MilitaryAllianceType.NATO:
      case Country.MilitaryAllianceType.PartnershipNATO:
        return true;
      default:
        return gameState.countries[country].economyAlliance == Country.EconomyAllianceType.EU;
    }
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    gameState.SpecialServices -= 15f;
    gameState.Combatability -= 30f;
    gameState.ArmyQuantityLevel -= 15f;
    gameState.WarheadsQuantity -= 15f;
    gameState.PoliticalPower -= 300f;
    gameState.Reserve -= 50;
    country1.RelationshipWithPlayer = 100f;
    country1.ForeignPolicyVector = 100f;
    country1.LiberalizationVector = 0.0f;
    country1.hasBase = Country.BasesType.Soviet;
    country1.puppetOf = new Countries?(Countries.USSR);
    country1.puppetType = Country.PuppetType.Occupied;
    country1.governmentType = new Country.GovernmentType?(gameState.countries[gameState.playerCountry].governmentType.Value);
    country1.rulingPartyName = CountryUtils.GetPartyNameFromGovernmentType(gameState.countries[country].governmentType.Value);
    country1.trade = false;
    country1.underOurSanctions = false;
    country1.militaryAlliance = Country.MilitaryAllianceType.WarsawPact;
    if (gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.COMECON)
      country1.economyAlliance = Country.EconomyAllianceType.COMECON;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame)))
    {
      switch (keyValuePair.Value.militaryAlliance)
      {
        case Country.MilitaryAllianceType.NATO:
        case Country.MilitaryAllianceType.PartnershipNATO:
          switch (country1.militaryAlliance)
          {
            case Country.MilitaryAllianceType.NATO:
            case Country.MilitaryAllianceType.PartnershipNATO:
              break;
            default:
              goto label_6;
          }
          break;
        default:
label_6:
          if (keyValuePair.Value.economyAlliance != Country.EconomyAllianceType.EU || country1.economyAlliance != Country.EconomyAllianceType.EU)
          {
            Countries? puppetOf = keyValuePair.Value.puppetOf;
            Countries countries = Countries.USSR;
            if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue))
            {
              keyValuePair.Value.RelationshipWithPlayer -= 5f;
              continue;
            }
            continue;
          }
          break;
      }
      keyValuePair.Value.RelationshipWithPlayer -= 100f;
      keyValuePair.Value.ForeignPolicyVector -= 100f;
    }
    CountryUtils.ClearDiplomacyButtonsForCountry(gameState, country);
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
      buttonName = EventUtils.GetButtonName(gameState, 79, country, this.ButtonType),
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
    conditionFormatter1.AddReserveCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 300, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddArmyQuantityLevelCondition(gameState, 80f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddSoldiersLoyalCondition(gameState, 80f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddKGBLoyalCondition(gameState, 80f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddKGBPowerCondition(gameState, 80f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddGeneralsLoyalCondition(gameState, 80f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddMilitaryAllianceCondition(gameState, Countries.USSR, false, Country.MilitaryAllianceType.PartnershipNATO);
    conditionFormatter1.AddWarheadsQuantityCondition(gameState, 80f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddMilitaryAllianceCondition(gameState, Countries.USSR, true, Country.MilitaryAllianceType.WarsawPact);
    conditionFormatter1.AddModifiesActiveCondition(gameState, 27, true);
    conditionFormatter1.AddCombatabilityCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.GetDoctrineType(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 2, true, true);
    conditionFormatter1.CheckDoctrine(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.Top, 0, true, true);
    conditionFormatter1.CheckDoctrine(gameState, DoctrineType.InternationalTreaties, AbstractDoctrine.DoctrineBranchType.Top, 1, true, true);
    switch (gameState.countries[country].militaryAlliance)
    {
      case Country.MilitaryAllianceType.NATO:
      case Country.MilitaryAllianceType.PartnershipNATO:
        conditionFormatter1.AddCondition(LanguageManager.inst["buttons_desc", "button146"], !gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
        {
          if (c.Value.activeInGame)
          {
            switch (c.Value.militaryAlliance)
            {
              case Country.MilitaryAllianceType.NATO:
              case Country.MilitaryAllianceType.PartnershipNATO:
                return c.Value.nuclearPower;
            }
          }
          return false;
        })));
        break;
      default:
        if (gameState.countries[country].economyAlliance == Country.EconomyAllianceType.EU)
        {
          conditionFormatter1.AddCondition(LanguageManager.inst["buttons_desc", "button146"], !gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == Country.EconomyAllianceType.EU && c.Value.nuclearPower)));
          break;
        }
        break;
    }
    conditionFormatter2.AddMilitaryAllianceCountInZone(gameState, 5, Country.MilitaryAllianceType.WarsawPact, Country.ZoneType.EastEurope, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter2.AddMilitaryAllianceCountInZone(gameState, 5, Country.MilitaryAllianceType.WarsawPact, Country.ZoneType.WestEurope, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (gameState.countries[country].militaryAlliance == Country.MilitaryAllianceType.NATO)
      conditionFormatter3.AddMilitaryAllianceCondition(gameState, country, true, Country.MilitaryAllianceType.NATO);
    else if (gameState.countries[country].militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO)
      conditionFormatter3.AddMilitaryAllianceCondition(gameState, country, true, Country.MilitaryAllianceType.PartnershipNATO);
    conditionFormatter3.AddEconomyAllianceCondition(gameState, country, true, Country.EconomyAllianceType.EU);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddReserveAction(-50f);
    textFormatter1.AddSpecialServices(-15f);
    textFormatter1.AddCombatability(-30f);
    textFormatter1.AddArmyQuantityLevel(-15f);
    textFormatter1.AddWarheadsQuantity(-5f);
    textFormatter1.AddPoliticalPower(-300f);
    textFormatter1.AddCountryBase(gameState, country, Countries.USSR, true, true);
    textFormatter1.AddChangePuppetType(gameState, country, Countries.USSR, Country.PuppetType.Occupied, change_name2: true);
    textFormatter1.AddCountryIdeology(gameState, country, gameState.countries[Countries.USSR].governmentType.Value);
    textFormatter1.AddCountryMilitaryAlliance(true, gameState, country, Country.MilitaryAllianceType.WarsawPact);
    if (gameState.countries[country].militaryAlliance == Country.MilitaryAllianceType.NATO)
    {
      textFormatter1.AddCountryMilitaryAllianceRels(gameState, -100f, Country.MilitaryAllianceType.NATO);
      textFormatter1.AddCountryMilitaryAllianceRels(gameState, -100f, Country.MilitaryAllianceType.PartnershipNATO);
      textFormatter1.AddCountryMilitaryAllianceDiplomacyVector(gameState, -100f, Country.MilitaryAllianceType.NATO);
      textFormatter1.AddCountryMilitaryAllianceDiplomacyVector(gameState, -100f, Country.MilitaryAllianceType.PartnershipNATO);
    }
    else if (gameState.countries[country].economyAlliance == Country.EconomyAllianceType.EU)
    {
      textFormatter1.AddCountryEconomyAllianceRels(gameState, -100f, Country.EconomyAllianceType.EU);
      textFormatter1.AddCountryEconomyAllianceDiplomacyVector(gameState, -100f, Country.EconomyAllianceType.EU);
    }
    if (gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.COMECON)
      textFormatter1.AddCountryEconomyAlliance(true, gameState, country, Country.EconomyAllianceType.COMECON);
    textFormatter1.AddText(LanguageManager.inst["buttons_desc", "button146var0"] + ": -5", "#FF0000");
  }
}
