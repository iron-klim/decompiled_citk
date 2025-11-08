using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(54)]
public class DiplomacyButton54 : AbstractDiplomacyButton
{
  private const int MONEY = 2;
  private const float DIPLOMACY_VECTOR = 0.2f;
  private const float PLAYER_INFLUENCE = 0.3f;
  private const float SOCIAL_POLIT = -1f;

  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.CheckButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    if (!country1.isCoupAvailable)
      return false;
    Countries? puppetOf = country1.puppetOf;
    Countries playerCountry = gameState.playerCountry;
    return !(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue);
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
    Countries? puppetOf = country1.puppetOf;
    Countries playerCountry = gameState.playerCountry;
    if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue || !country1.isCoupAvailable)
      this.DeactivateButton(gameState, country);
    country1.ForeignPolicyVector += 0.2f;
    country1.pointOfInfluence[gameState.playerCountry] += 0.3f;
    country1.SocPolStability += -1f;
  }

  public override int GetExpenses(GameState gameState, Countries country)
  {
    return !this.IsButtonActive(gameState, country) || !this.CheckDisplayConditions(gameState, country) ? 0 : 2;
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
    textFormatter2.AddDiplomacyExpences(2f).AddDiplomacyVector(gameState, country, 0.2f).AddThirdWorldCountryGreatPowerInfluence(gameState, country, gameState.playerCountry, 0.3f).AddCountrySocPolStability(gameState, country, -1f, false);
    textFormatter3.AddText(string.Format(LanguageManager.inst["conditions", "CheckCountryInfluence0"], (object) CountryUtils.GetCountryName(gameState, country)));
  }
}
