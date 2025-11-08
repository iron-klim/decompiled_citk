using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(101)]
public class DiplomacyButton101 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return gameState.countries[country].economyAlliance == Country.EconomyAllianceType.EU && gameState.playerCountry != country;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    HashSet<Countries> countries = new HashSet<Countries>()
    {
      Countries.France,
      Countries.Britain,
      gameState.regionsStorage[Regions.MainFRG]
    };
    gameState.SpecialServices -= 10f;
    gameState.PoliticalPower -= 250f;
    gameState.Reserve -= 100;
    if (CountryUtils.GetEuropeenCountryZone(gameState, country) == Countries.Luxemburg)
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
      {
        if (c.Value.activeInGame && !countries.Contains(c.Key) && c.Value.economyAlliance == Country.EconomyAllianceType.EU)
        {
          Countries? puppetOf = c.Value.puppetOf;
          Countries playerCountry = gameState.playerCountry;
          if (!(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue))
            return c.Key != gameState.playerCountry;
        }
        return false;
      })))
      {
        gameState.countries[keyValuePair.Key].puppetOf = new Countries?(gameState.playerCountry);
        gameState.countries[keyValuePair.Key].puppetType = Country.PuppetType.UnderInfluence;
      }
    }
    else
    {
      gameState.countries[country].puppetOf = new Countries?(gameState.playerCountry);
      gameState.countries[country].puppetType = Country.PuppetType.UnderInfluence;
    }
    this.AccepteButton(gameState, CountryUtils.GetEuropeenCountryZone(gameState, country));
    base.DoButton(gameState, CountryUtils.GetEuropeenCountryZone(gameState, country));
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
      diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Economic,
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
    conditionFormatter1.AddDiplomacyButtonAccepted(gameState, this.Id, CountryUtils.GetEuropeenCountryZone(gameState, country), false);
    conditionFormatter1.AddCapturedMarketZoneCondition(gameState, CountryUtils.GetZoneType(gameState, country), 80f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 250, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddReserveCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddKGBLoyalCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddKGBPowerCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    HashSet<Countries> countries = new HashSet<Countries>()
    {
      Countries.France,
      Countries.Britain,
      gameState.regionsStorage[Regions.MainFRG]
    };
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddSpecialServices(-10f);
    textFormatter1.AddPoliticalPower(-250f);
    textFormatter1.AddReserveAction(-100f);
    if (CountryUtils.GetEuropeenCountryZone(gameState, country) == Countries.Luxemburg)
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
      {
        if (c.Value.activeInGame && !countries.Contains(c.Key) && c.Value.economyAlliance == Country.EconomyAllianceType.EU)
        {
          Countries? puppetOf = c.Value.puppetOf;
          Countries playerCountry = gameState.playerCountry;
          if (!(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue))
            return c.Key != gameState.playerCountry;
        }
        return false;
      })))
        textFormatter1.AddChangePuppetType(gameState, keyValuePair.Key, gameState.playerCountry, Country.PuppetType.UnderInfluence, change_name1: true, change_name2: true);
    }
    else
      textFormatter1.AddChangePuppetType(gameState, country, gameState.playerCountry, Country.PuppetType.UnderInfluence, change_name1: true, change_name2: true);
  }
}
