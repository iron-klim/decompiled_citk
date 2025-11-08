using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(26)]
public class DiplomacyButton26 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.CheckButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState);
    if (country == gameState.playerCountry || republicsOfPlayerKeys.Contains(country))
      return false;
    if (gameState.countries[country].puppetType > Country.PuppetType.EqualState && gameState.countries[country].zoneType == Country.ZoneType.SovietZone)
      return true;
    return gameState.countries[country].zoneType == Country.ZoneType.EastEurope && gameState.countries[country].economyAlliance == Country.EconomyAllianceType.None && gameState.countries[country].militaryAlliance == Country.MilitaryAllianceType.None;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    if (this.IsButtonActive(gameState, country))
    {
      this.DeactivateButton(gameState, country);
    }
    else
    {
      this.ActivateButton(gameState, country);
      gameState.PoliticalPower -= 50f;
      gameState.SpecialServices -= 5f;
      gameState.SpecialServicesLoyalty -= 5f;
    }
  }

  public override void DoInfluence(GameState gameState, Countries country)
  {
    ++gameState.countries[country].ForeignPolicyVector;
    gameState.SpecialServices -= 0.5f;
    gameState.SpecialServicesLoyalty -= 0.2f;
    gameState.PoliticalPower -= 10f;
    if ((gameState.countries[country].economyAlliance == Country.EconomyAllianceType.None || gameState.countries[country].economyAlliance == Country.EconomyAllianceType.TiesDisruption) && gameState.countries[country].militaryAlliance == Country.MilitaryAllianceType.None && gameState.countries[country].puppetType >= Country.PuppetType.PuppetOtherState)
      return;
    this.DeactivateButton(gameState, country);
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
      buttonDescription = EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3, this.IsButtonActive(gameState, country))
    };
  }

  private void CreateButtonCondition(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    if (this.IsButtonActive(gameState, country))
      return;
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    if (gameState.countries[country].leaderType != Country.LeaderType.None)
      conditionFormatter1.AddLeaderTypeCondition(gameState, country, Country.LeaderType.Loyal, false);
    conditionFormatter1.AddProductionPotentialCondition(gameState, 5, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddSpecialServices(-5f).AddSpecialServicesLoyalty(-5f);
    textFormatter2.AddDiplomacyVector(gameState, country, 1f, change_name: true).AddSpecialServicesLoyalty(-0.2f).AddSpecialServices(-0.5f).AddPoliticalPower(-10f);
    textFormatter3.AddText($"{LanguageManager.inst["buttons_desc", "button26var0"]} {CountryUtils.GetCountryName(gameState, gameState.playerCountry, true)}");
  }
}
