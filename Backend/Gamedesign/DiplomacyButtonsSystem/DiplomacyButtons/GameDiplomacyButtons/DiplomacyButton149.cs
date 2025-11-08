using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(149)]
public class DiplomacyButton149 : AbstractDiplomacyButton
{
  private int MONEY = 25;
  private int POLITPOWER = 20;

  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    if (country != Countries.Britain && country != Countries.France && country != Countries.China || !gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (c.Value.activeInGame)
      {
        Countries? puppetOf = c.Value.puppetOf;
        Countries countries = country;
        if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue)
          return c.Key != country;
      }
      return false;
    })))
      return false;
    Countries? puppetOf1 = gameState.countries[country].puppetOf;
    Countries countries1 = Countries.USSR;
    return puppetOf1.GetValueOrDefault() == countries1 & puppetOf1.HasValue;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    List<Countries> list = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!(c.Value.activeInGame & c.Key != country))
        return false;
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = country;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    })).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (c => c.Key)).ToList<Countries>();
    gameState.Reserve -= this.CountZoneInfluence(gameState, country) * this.MONEY > 500 ? 500 : this.CountZoneInfluence(gameState, country) * this.MONEY;
    gameState.PoliticalPower -= this.CountZoneInfluence(gameState, country) * this.POLITPOWER > 700 ? 700f : (float) (this.CountZoneInfluence(gameState, country) * this.POLITPOWER);
    foreach (Countries key in list)
    {
      gameState.countries[key].puppetOf = new Countries?(Countries.USSR);
      gameState.countries[key].puppetType = Country.PuppetType.UnderInfluence;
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
    conditionFormatter1.AddCheckUnderOurInfl(gameState, country);
    conditionFormatter1.AddReserveCondition(gameState, this.CountZoneInfluence(gameState, country) * this.MONEY > 500 ? 500 : this.CountZoneInfluence(gameState, country) * this.MONEY, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, this.CountZoneInfluence(gameState, country) * this.POLITPOWER > 700 ? 700 : this.CountZoneInfluence(gameState, country) * this.POLITPOWER, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    List<Countries> list = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!(c.Value.activeInGame & c.Key != country))
        return false;
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = country;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    })).Select<KeyValuePair<Countries, Country>, Countries>((Func<KeyValuePair<Countries, Country>, Countries>) (c => c.Key)).ToList<Countries>();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddReserveAction((float) -(this.CountZoneInfluence(gameState, country) * this.MONEY > 500 ? 500 : this.CountZoneInfluence(gameState, country) * this.MONEY));
    textFormatter1.AddPoliticalPower((float) -(this.CountZoneInfluence(gameState, country) * this.POLITPOWER > 700 ? 700 : this.CountZoneInfluence(gameState, country) * this.POLITPOWER));
    textFormatter1.AddText($"{LanguageManager.inst["buttons_desc", "button149var1"]} {string.Join(", ", list.Select<Countries, string>((Func<Countries, string>) (r => CountryUtils.GetCountryName(gameState, r))))}");
  }

  private int CountZoneInfluence(GameState gameState, Countries country)
  {
    return gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!(c.Value.activeInGame & c.Key != country))
        return false;
      Countries? puppetOf = c.Value.puppetOf;
      Countries countries = country;
      return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
    }));
  }
}
