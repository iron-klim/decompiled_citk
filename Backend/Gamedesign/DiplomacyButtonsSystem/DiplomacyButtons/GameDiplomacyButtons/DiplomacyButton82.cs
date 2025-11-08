using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(82)]
public class DiplomacyButton82 : AbstractDiplomacyButton
{
  private int americanEconomyLevel = -1;
  private int KGBPower = -3;
  private int relationsWithUSA = -5;
  private int relationsWithNATO = -5;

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
    if (gameState.countries[gameState.playerCountry].militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO)
      this.DeactivateButton(gameState, country);
    gameState.AmericanEconomyLevel += (float) this.americanEconomyLevel;
    gameState.SpecialServices += (float) this.KGBPower;
    gameState.countries[Countries.USA].RelationshipWithPlayer += (float) this.relationsWithUSA;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO && c.Key != Countries.USA)))
      keyValuePair.Value.RelationshipWithPlayer += (float) this.relationsWithNATO;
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
    conditionFormatter1.AddMilitaryAllianceCondition(gameState, gameState.playerCountry, false, Country.MilitaryAllianceType.PartnershipNATO);
    conditionFormatter1.AddTechCondition(gameState, ScienceTree.American, 7, true);
    conditionFormatter1.AddModifiesActiveCondition(gameState, 23, true);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    GameState gameState1 = gameState;
    double americanEconomyLevel = (double) this.americanEconomyLevel;
    textFormatter2.AddAmericanEconomyLevel(gameState1, (float) americanEconomyLevel).AddSpecialServices((float) this.KGBPower).AddCountryRelations(gameState, (float) this.relationsWithUSA, Countries.USA, change_name: true).AddCountryMilitaryAllianceRels(gameState, (float) this.relationsWithNATO, Country.MilitaryAllianceType.NATO);
    textFormatter3.AddButtonDisableStandartText();
  }
}
