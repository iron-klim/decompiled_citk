using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(93)]
public class DiplomacyButton93 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return gameState.countries[country].economyAlliance == Country.EconomyAllianceType.EU && gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.EU && country != gameState.playerCountry;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    gameState.countries[country].economyAlliance = Country.EconomyAllianceType.None;
    gameState.Reserve -= 50;
    gameState.SpecialServices -= 5f;
    switch (country)
    {
      case Countries.France:
        gameState.marketCaptured[MarketEuropeZone.France] = 100f;
        break;
      case Countries.Britain:
        gameState.marketCaptured[MarketEuropeZone.Britain] = 100f;
        break;
      default:
        if (country == gameState.regionsStorage[Regions.MainFRG])
        {
          gameState.marketCaptured[MarketEuropeZone.Germany] = 100f;
          break;
        }
        if (!gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
        {
          if (!c.Value.activeInGame || c.Value.economyAlliance != Country.EconomyAllianceType.EU)
            return false;
          Countries key = c.Key;
          switch (key)
          {
            case Countries.France:
            case Countries.FRG:
            case Countries.Britain:
              return false;
            default:
              return key != Countries.UnitedGermany;
          }
        })))
        {
          gameState.marketCaptured[MarketEuropeZone.SmallCountries] = 100f;
          break;
        }
        break;
    }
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
      diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Diplomatic,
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
    Country.GovernmentType governmentType = gameState.countries[gameState.playerCountry].governmentType.Value;
    HashSet<Country.PartyName> partyNameSet1 = new HashSet<Country.PartyName>()
    {
      Country.PartyName.LeftNationalismParty,
      Country.PartyName.LeftPragmatismParty,
      Country.PartyName.SocialistParty,
      Country.PartyName.CommunistParty
    };
    HashSet<Country.PartyName> partyNameSet2 = new HashSet<Country.PartyName>()
    {
      Country.PartyName.RightPopulismParty,
      Country.PartyName.PopulistConservativeParty,
      Country.PartyName.ReactonaryAuthoritarianParty
    };
    if (country == Countries.UnitedGermany)
      partyNameSet2.Remove(Country.PartyName.ReactonaryAuthoritarianParty);
    conditionFormatter1.AddMilitaryAllianceCondition(gameState, Countries.USA, false, Country.MilitaryAllianceType.NATO);
    conditionFormatter1.AddEconomyAllianceCondition(gameState, gameState.playerCountry, true, Country.EconomyAllianceType.COMECON);
    conditionFormatter1.AddKGBLoyalCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddKGBPowerCondition(gameState, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddReserveCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddRelationsWithCountryCondition(gameState, country, 80f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (GameStateManager.inst.GameRules.authoritarian_left.Contains(governmentType) || GameStateManager.inst.GameRules.liberal_left.Contains(governmentType))
    {
      conditionFormatter1.HasCountryLeft(gameState, gameState.playerCountry, true);
      foreach (Country.PartyName party in partyNameSet1)
        conditionFormatter2.AddCountryPartyCondition(gameState, true, country, party);
    }
    else
    {
      conditionFormatter1.HasCountryRight(gameState, gameState.playerCountry, true);
      foreach (Country.PartyName party in partyNameSet2)
        conditionFormatter2.AddCountryPartyCondition(gameState, true, country, party);
    }
    conditionFormatter2.AddDiplomacyVectorCondition(gameState, country, 80f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddCountryEconomyAlliance(false, gameState, country, Country.EconomyAllianceType.EU);
    textFormatter1.AddSpecialServices(-5f);
    textFormatter1.AddReserveAction(-50f);
  }
}
