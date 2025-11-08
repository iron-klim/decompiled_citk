using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(124)]
public class DiplomacyButton124 : AbstractDiplomacyButton
{
  private const float AGENTS = -1f;
  private const int MONEY = 15;
  private const float DIPLOMACY_VECTOR = 1.5f;
  private const float POLITPOWER = -15f;
  private const float USAREL = -1f;

  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.CheckButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return new HashSet<Countries>()
    {
      Countries.Egypt,
      Countries.Qatar,
      Countries.Kuwait,
      Countries.Lebanon,
      Countries.SaudiArabia,
      Countries.UAE,
      Countries.Jordan,
      Countries.Oman,
      Countries.Chile,
      Countries.Brazil,
      Countries.Argentina,
      Countries.Mexica
    }.Contains(country);
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    this.ToggleButton(gameState, country);
    base.DoButton(gameState, country);
  }

  public override void DoInfluence(GameState gameState, Countries country)
  {
    gameState.SpecialServices += -1f;
    gameState.PoliticalPower += -15f;
    if (gameState.countries[Countries.USA].activeInGame)
      gameState.countries[Countries.USA].RelationshipWithPlayer += -1f;
    gameState.countries[country].ForeignPolicyVector += 1.5f;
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

  public override int GetExpenses(GameState gameState, Countries country)
  {
    return !this.IsButtonActive(gameState, country) || !this.CheckDisplayConditions(gameState, country) ? 0 : 15;
  }

  private void CreateButtonCondition(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter3 = conditionFormatters[2];
    GameState gameState1 = gameState;
    int country1 = (int) country;
    string button_name = LanguageManager.inst["buttons_names", "button123var0"];
    conditionFormatter1.AddDiplomacyButtonActive(gameState1, 123, (Countries) country1, true, true, button_name);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    if (gameState.countries[Countries.USA].activeInGame)
      textFormatter2.AddCountryRelations(gameState, -1f, Countries.USA, change_name: true);
    textFormatter2.AddDiplomacyExpences(15f);
    textFormatter2.AddPoliticalPower(-15f);
    textFormatter2.AddSpecialServices(-1f);
    textFormatter2.AddDiplomacyVector(gameState, 1.5f, country);
  }
}
