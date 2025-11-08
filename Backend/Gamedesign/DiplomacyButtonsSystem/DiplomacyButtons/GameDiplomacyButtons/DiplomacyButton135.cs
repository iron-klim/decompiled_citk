using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(135)]
public class DiplomacyButton135 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return new HashSet<Countries>() { Countries.Lebanon }.Contains(country);
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    int num = (int) gameState.countries[gameState.playerCountry].governmentType.Value;
    gameState.Reserve -= 30;
    gameState.SpecialServices -= 15f;
    gameState.PoliticalPower -= 100f;
    if (gameState.countries[Countries.USA].activeInGame)
      gameState.countries[Countries.USA].RelationshipWithPlayer -= 100f;
    if (gameState.countries[Countries.Israel].activeInGame)
      gameState.countries[Countries.Israel].RelationshipWithPlayer -= 100f;
    gameState.countries[Countries.Syria].RelationshipWithPlayer += 100f;
    gameState.countries[Countries.Syria].ForeignPolicyVector += 100f;
    CountryUtils.TransferRegion(gameState, Regions.MainLebanon, Countries.Syria);
    this.AccepteButton(gameState, country);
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
    conditionFormatter1.AddDiplomacyButtonActive(gameState, 123, country, true, true, LanguageManager.inst["buttons_names", "button123var0"]);
    conditionFormatter1.AddDiplomacyVectorCondition(gameState, country, 95f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddCheckUnderOurInfl(gameState, country, false);
    conditionFormatter1.AddKGBLoyalCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddKGBPowerCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddReserveCondition(gameState, 30, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddCheckCountry(gameState, Countries.Lebanon, true);
    conditionFormatter1.AddCheckUnderOurInfl(gameState, Countries.Syria);
    for (int num = 135; num < 138; ++num)
      conditionFormatter1.AddDiplomacyButtonAccepted(gameState, num, Countries.Lebanon, false);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    int num = (int) gameState.countries[gameState.playerCountry].governmentType.Value;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddReserveAction(-30f);
    textFormatter1.AddPoliticalPower(-100f);
    textFormatter1.AddSpecialServices(-15f);
    if (gameState.countries[Countries.USA].activeInGame)
      textFormatter1.AddCountryRelations(gameState, -100f, Countries.USA, change_name: true);
    if (gameState.countries[Countries.Israel].activeInGame)
      textFormatter1.AddCountryRelations(gameState, -50f, Countries.Israel, change_name: true);
    textFormatter1.AddCountryRelations(gameState, 100f, Countries.Syria);
    textFormatter1.AddDiplomacyVector(gameState, 100f, Countries.Syria);
    textFormatter1.AddRegionsCountryToCountry(gameState, Regions.MainLebanon, Countries.Syria);
  }
}
