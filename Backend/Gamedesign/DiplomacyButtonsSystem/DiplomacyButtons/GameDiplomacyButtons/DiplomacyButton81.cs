using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(81)]
public class DiplomacyButton81 : AbstractDiplomacyButton
{
  private static int hasTechnology;
  private float americanEconomyLevel = -0.5f / (float) DiplomacyButton81.hasTechnology;
  private float americanArmyLevel = -0.5f / (float) DiplomacyButton81.hasTechnology;
  private float KGBPower = (float) (-3 * DiplomacyButton81.hasTechnology);
  private float radicalsPower = (float) (2 * DiplomacyButton81.hasTechnology);
  private float politicalPower = (float) (-25 * DiplomacyButton81.hasTechnology);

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
    gameState.AmericanEconomyLevel += this.americanEconomyLevel;
    gameState.AmericanArmyLevel += this.americanArmyLevel;
    gameState.SpecialServices += this.KGBPower;
    gameState.RadicalsPower += this.radicalsPower;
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
    GameState gameState1 = gameState;
    double americanEconomyLevel = (double) this.americanEconomyLevel;
    textFormatter2.AddAmericanEconomyLevel(gameState1, (float) americanEconomyLevel).AddAmericanArmyLevel(gameState, this.americanArmyLevel).AddSpecialServices(this.KGBPower).AddRadicalsPower(this.radicalsPower).AddPoliticalPower(this.politicalPower);
  }

  static DiplomacyButton81()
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
    DiplomacyButton81.hasTechnology = num != 0 ? 2 : 1;
  }
}
