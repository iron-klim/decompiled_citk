using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(123)]
public class DiplomacyButton123 : AbstractDiplomacyButton
{
  private const float AGENTS = -1f;
  private const int MONEY = 15;
  private const float DIPLOMACY_VECTOR = -2.5f;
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
      Countries.Lebanon,
      Countries.Qatar,
      Countries.Kuwait,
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
    if (this.IsButtonActive(gameState, country) && gameState.activeDiplomacyButtons.ContainsKey(124))
    {
      gameState.activeDiplomacyButtons[124].Remove(country);
      if (gameState.activeDiplomacyButtons[124].Count == 0)
        gameState.activeDiplomacyButtons.Remove(124);
    }
    this.ToggleButton(gameState, country);
    base.DoButton(gameState, country);
  }

  public override void DoInfluence(GameState gameState, Countries country)
  {
    gameState.SpecialServices += -1f;
    gameState.PoliticalPower += -15f;
    if (!gameState.countries[Countries.USA].activeInGame)
      return;
    gameState.countries[Countries.USA].RelationshipWithPlayer += -1f;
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
      buttonDescription = $"{EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3, this.IsButtonActive(gameState, country))}\n{this.CreateAdditionalDescription(gameState, country)}"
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
  }

  private string CreateAdditionalDescription(GameState gameState, Countries country)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    textFormatter.AddText(LanguageManager.inst["buttons_desc", "button123var0"]);
    textFormatter.AddDiplomacyVector(gameState, -2.5f, country);
    return textFormatter.Finalize();
  }
}
