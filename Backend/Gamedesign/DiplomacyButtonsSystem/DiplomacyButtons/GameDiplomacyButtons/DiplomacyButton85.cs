using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(85)]
public class DiplomacyButton85 : AbstractDiplomacyButton
{
  private const int americanPopularHappiness = -1;
  private const int COMECONRelations = -3;
  private const int liberalizationVector = 1;
  private const int generalsLoyalty = -3;
  private const int KGBLoyalty = -3;
  private const int americanArmyLevel = -1;

  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.CheckButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.USA;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    this.ToggleButton(gameState, country);
    base.DoButton(gameState, country);
  }

  public override void DoInfluence(GameState gameState, Countries country)
  {
    Countries? puppetOf = gameState.countries[Countries.Mexica].puppetOf;
    Countries playerCountry = gameState.playerCountry;
    if (!(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue))
      this.DeactivateButton(gameState, country);
    gameState.MilitaryStaffLoyalty += -3f;
    gameState.SpecialServices += -3f;
    gameState.AmericanPopularHappiness += -1f;
    gameState.AmericanArmyLevel += -1f;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == Country.EconomyAllianceType.COMECON)))
    {
      keyValuePair.Value.RelationshipWithPlayer += -3f;
      if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, keyValuePair.Key))
        ++keyValuePair.Value.LiberalizationVector;
    }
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
    GameState gameState1 = gameState;
    conditionFormatter1.AddCheckUnderOurInfl(gameState1, Countries.Mexica);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter2.AddAmericanPopularHappiness(gameState, -1f).AddAmericanArmyLevel(gameState, -1f).AddMilitaryStaffLoyalty(-3f).AddSpecialServices(-3f);
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == Country.EconomyAllianceType.COMECON)))
      textFormatter2.AddCountryLiberalizationAlliance(gameState, 1f, econtype: Country.EconomyAllianceType.COMECON).AddCountryEconomyAllianceRels(gameState, -3f, Country.EconomyAllianceType.COMECON);
    textFormatter3.AddButtonDisableStandartText();
  }
}
