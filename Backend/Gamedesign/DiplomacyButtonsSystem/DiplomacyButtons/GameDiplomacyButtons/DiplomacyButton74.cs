using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(74)]
public class DiplomacyButton74 : AbstractDiplomacyButton
{
  private const int RELATIONS = 50;
  private const int RELATIONS_ALLIANCE = 1;
  private const int POLITPOWER = 250;
  private const int RESERVE = 150;

  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.CheckButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.NewEngland;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    if (!this.IsButtonActive(gameState, country))
    {
      country1.RelationshipWithPlayer -= 50f;
      this.ActivateButton(gameState, country);
    }
    else
      this.DeactivateButton(gameState, country);
    base.DoButton(gameState, country);
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    (Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3) = EventUtils.CreateButtonEffectFormatters();
    (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter third) = EventUtils.CreateButtonConditionFormatters();
    if (!this.IsButtonActive(gameState, country))
      this.CreateButtonCondition(gameState, country, first, second, third);
    this.CreateButtonDescription(gameState, country, textFormatter1, textFormatter2, textFormatter3);
    return new DiplomacyButtonDrawInfo()
    {
      buttonName = EventUtils.GetButtonName(gameState, this.Id, country, Backend.Gamedesign.DiplomacyButtonType.CheckButton),
      diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Economic,
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      isActive = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      conditionsText = EventUtils.GenerateConditions(first, second, third),
      buttonDescription = EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3, this.IsButtonActive(gameState, country))
    };
  }

  public override void DoInfluence(GameState gameState, Countries country)
  {
    if (gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.None)
      return;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance)))
      --keyValuePair.Value.RelationshipWithPlayer;
  }

  private void CreateButtonCondition(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Country country1 = gameState.countries[gameState.playerCountry];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    HashSet<Countries> source = new HashSet<Countries>()
    {
      Countries.Britain,
      Countries.Canada,
      Countries.Mexica
    };
    if (country1.economyAlliance == Country.EconomyAllianceType.None)
    {
      conditionFormatter2.AddEconomyAllianceCondition(gameState, country, true, Country.EconomyAllianceType.COMECON);
      conditionFormatter2.AddEconomyAllianceCondition(gameState, country, true, Country.EconomyAllianceType.EU);
    }
    else
    {
      conditionFormatter1.AddEconomyAllianceCount(gameState, 20, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE, country1.economyAlliance);
      conditionFormatter1.AddAllEconomyAllianceMembersRelationsCondition(gameState, 80 /*0x50*/, country1.economyAlliance);
      foreach (Countries country2 in source.Where<Countries>((Func<Countries, bool>) (c => gameState.countries[c].activeInGame)))
        conditionFormatter1.AddEconomyAllianceCondition(gameState, country2, true, country1.economyAlliance);
    }
    conditionFormatter1.AddReserveCondition(gameState, 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 250, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddCheckUnderOurInfl(gameState, country, false);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Country country1 = gameState.countries[gameState.playerCountry];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddCountryRelations(gameState, -50f, country);
    textFormatter1.AddPoliticalPower(-250f);
    textFormatter1.AddReserveAction(-150f);
    if (country1.economyAlliance == Country.EconomyAllianceType.None)
      return;
    textFormatter2.AddCountryEconomyAllianceRels(gameState, -1f, country1.economyAlliance);
  }
}
