using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(92)]
public class DiplomacyButton92 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.DDR;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    gameState.countries[Countries.FRG].RelationshipWithPlayer -= 50f;
    CountryUtils.TransferRegion(gameState, Regions.WesternBerlin, Countries.DDR);
    foreach (KeyValuePair<Countries, Country> country1 in gameState.countries)
    {
      if (country1.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)
        country1.Value.RelationshipWithPlayer -= 25f;
      else if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, country1.Key))
        country1.Value.LiberalizationVector -= 25f;
    }
    gameState.PoliticalPower -= 200f;
    gameState.Combatability -= 10f;
    EventManager.inst.ProccessEventImmediately(gameState, 312, true);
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
    conditionFormatter1.AddCountryHasRegionCondition(gameState, Countries.DDR, Regions.WesternBerlin, false);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddWarheadsQuantityCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddCombatabilityCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddGeneralsLoyalCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddSovietMilitaryBaseCondition(gameState, Countries.DDR, true);
    conditionFormatter2.AddMilitaryAllianceCondition(gameState, Countries.USA, false, Country.MilitaryAllianceType.NATO);
    conditionFormatter2.AddMilitaryAllianceCondition(gameState, Countries.FRG, false, Country.MilitaryAllianceType.NATO);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddActiveEvent("events312Title");
    textFormatter1.AddPoliticalPower(-200f);
    textFormatter1.AddCombatability(-10f);
    textFormatter1.AddCountryMilitaryAllianceRels(gameState, -25f, Country.MilitaryAllianceType.NATO);
    textFormatter1.AddCountryLiberalization(gameState, -25f, Countries.USSR, true);
    textFormatter1.AddCountryRelations(gameState, -50f, Countries.FRG, change_name: true);
    textFormatter1.AddRegionsCountryToCountry(gameState, Regions.WesternBerlin, Countries.DDR);
  }
}
