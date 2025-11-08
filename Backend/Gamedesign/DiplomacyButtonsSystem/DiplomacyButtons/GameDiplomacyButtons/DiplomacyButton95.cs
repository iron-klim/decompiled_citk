using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(95)]
public class DiplomacyButton95 : AbstractDiplomacyButton
{
  private const int politicalPower = -25;
  private const float KGBPower = -5f;

  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.CheckButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return gameState.countries[country].economyAlliance == Country.EconomyAllianceType.EU && gameState.playerCountry != country;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    if (this.IsButtonActive(gameState, CountryUtils.GetEuropeenCountryZone(gameState, country)))
    {
      for (int key = 96 /*0x60*/; key < 101; ++key)
      {
        if (gameState.activeDiplomacyButtons.ContainsKey(key))
        {
          gameState.activeDiplomacyButtons[key].Remove(CountryUtils.GetEuropeenCountryZone(gameState, country));
          if (gameState.activeDiplomacyButtons[key].Count == 0)
            gameState.activeDiplomacyButtons.Remove(key);
        }
      }
    }
    this.ToggleButton(gameState, CountryUtils.GetEuropeenCountryZone(gameState, country));
    base.DoButton(gameState, CountryUtils.GetEuropeenCountryZone(gameState, country));
  }

  public override void DoInfluence(GameState gameState, Countries country)
  {
    if ((double) gameState.Export < 30.0)
      this.DeactivateButton(gameState, CountryUtils.GetEuropeenCountryZone(gameState, country));
    gameState.PoliticalPower += -25f;
    gameState.SpecialServices += -5f;
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    (Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3) = EventUtils.CreateButtonEffectFormatters();
    (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter third) = EventUtils.CreateButtonConditionFormatters();
    this.CreateButtonCondition(gameState, country, first, second, third);
    this.CreateButtonDescription(gameState, country, textFormatter1, textFormatter2, textFormatter3);
    DiplomacyButtonDrawInfo buttonDrawInfo = new DiplomacyButtonDrawInfo();
    DiplomacyButtonDrawInfo diplomacyButtonDrawInfo = buttonDrawInfo;
    GameState gameState1 = gameState;
    int id = this.Id;
    int country1 = (int) country;
    int buttonType = (int) this.ButtonType;
    string str = $"button{this.Id}{CountryUtils.GetZoneType(gameState, country)}{(!this.IsButtonActive(gameState, CountryUtils.GetEuropeenCountryZone(gameState, country)) ? 0 : 1)}";
    bool? IsButtonActive = new bool?();
    string unusialText = str;
    string buttonName = EventUtils.GetButtonName(gameState1, id, (Countries) country1, (Backend.Gamedesign.DiplomacyButtonType) buttonType, IsButtonActive, unusialText: unusialText);
    diplomacyButtonDrawInfo.buttonName = buttonName;
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Economic;
    buttonDrawInfo.conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0;
    buttonDrawInfo.isActive = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0;
    buttonDrawInfo.conditionsText = EventUtils.GenerateConditions(first, second, third);
    buttonDrawInfo.buttonDescription = EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3, this.IsButtonActive(gameState, country));
    return buttonDrawInfo;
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
    conditionFormatter1.AddExportCondition(gameState1, 30f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
    conditionFormatter2.AddEconomyAllianceCondition(gameState, Countries.USSR, true, Country.EconomyAllianceType.EU);
    conditionFormatter2.AddMilitaryAllianceCondition(gameState, Countries.USA, false, Country.MilitaryAllianceType.NATO);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter2.AddSpecialServices(-5f).AddPoliticalPower(-25f);
    textFormatter3.AddButtonDisableStandartText();
  }
}
