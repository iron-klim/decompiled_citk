using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(83)]
public class DiplomacyButton83 : AbstractDiplomacyButton
{
  private static int hasTechnology;
  private float americanEconomyLevel = -0.5f / (float) DiplomacyButton83.hasTechnology;
  private float americanPopularHappiness = -0.5f / (float) DiplomacyButton83.hasTechnology;
  private float KGBPower = (float) (-3 * DiplomacyButton83.hasTechnology);
  private float KGBLoyalty = (float) (-1 * DiplomacyButton83.hasTechnology);
  private float generalsLoyalty = (float) (-1 * DiplomacyButton83.hasTechnology);
  private float politicalPower = (float) (-25 * DiplomacyButton83.hasTechnology);
  private float radicalsPower = 0.5f * (float) DiplomacyButton83.hasTechnology;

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
    if (gameState.Defcon < 4)
      this.DeactivateButton(gameState, country);
    gameState.AmericanEconomyLevel += this.americanEconomyLevel;
    gameState.AmericanPopularHappiness += this.americanPopularHappiness;
    gameState.SpecialServices += this.KGBPower;
    gameState.SpecialServicesLoyalty += this.KGBLoyalty;
    gameState.MilitaryStaffLoyalty += this.generalsLoyalty;
    gameState.PoliticalPower += this.politicalPower;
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
    conditionFormatter1.AddDefconCondition(gameState1, 4, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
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
    double popularHappiness = (double) this.americanPopularHappiness;
    textFormatter2.AddAmericanEconomyLevel(gameState1, (float) popularHappiness).AddAmericanPopularHappiness(gameState, this.americanPopularHappiness).AddSpecialServices(this.KGBPower).AddRadicalsPower(this.radicalsPower).AddSpecialServicesLoyalty(this.KGBLoyalty).AddMilitaryStaffLoyalty(this.generalsLoyalty).AddPoliticalPower(this.politicalPower);
    textFormatter3.AddButtonDisableStandartText();
  }

  static DiplomacyButton83()
  {
    GameStateManager inst = GameStateManager.inst;
    int num;
    if (inst == null)
    {
      num = 0;
    }
    else
    {
      TechnologyStatus.TechnologyState? state = inst.GameState?.technologies[ScienceTree.American][9].state;
      TechnologyStatus.TechnologyState technologyState = TechnologyStatus.TechnologyState.Completed;
      num = state.GetValueOrDefault() == technologyState & state.HasValue ? 1 : 0;
    }
    DiplomacyButton83.hasTechnology = num != 0 ? 2 : 1;
  }
}
