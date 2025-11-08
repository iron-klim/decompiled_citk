using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(51)]
public class DiplomacyButton51 : AbstractDiplomacyButton
{
  private const float DIPLOMACY_VECTOR = 1f;
  private const float EDUCATION = -0.2f;
  private const float PLAYER_INFLUENCE = 0.3f;

  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.CheckButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return gameState.countries[country].isCoupAvailable;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    if (this.IsButtonActive(gameState, country))
      this.DeactivateButton(gameState, country);
    else
      this.ActivateButton(gameState, country);
  }

  public override void DoInfluence(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    if (!country1.isCoupAvailable)
      this.DeactivateButton(gameState, country);
    gameState.EducationAccess += -0.2f;
    ++country1.ForeignPolicyVector;
    country1.pointOfInfluence[gameState.playerCountry] += 0.3f;
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    (Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2, Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3) = EventUtils.CreateButtonEffectFormatters();
    (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter third) = EventUtils.CreateButtonConditionFormatters();
    this.CreateButtonDescription(gameState, country, textFormatter1, textFormatter2, textFormatter3);
    return new DiplomacyButtonDrawInfo()
    {
      buttonName = EventUtils.GetButtonName(gameState, this.Id, country, this.ButtonType, new bool?(this.IsButtonActive(gameState, country))),
      diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Diplomatic,
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      isActive = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0,
      conditionsText = EventUtils.GenerateConditions(first, second, third),
      buttonDescription = EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3, this.IsButtonActive(gameState, country))
    };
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
    int country1 = (int) country;
    textFormatter2.AddDiplomacyVector(gameState1, (Countries) country1, 1f).AddEducationAccess(-0.2f).AddThirdWorldCountryGreatPowerInfluence(gameState, country, gameState.playerCountry, 0.3f);
  }
}
