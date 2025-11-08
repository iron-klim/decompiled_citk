using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(80 /*0x50*/)]
public class DiplomacyButton80 : AbstractDiplomacyButton
{
  private static int hasTechnology;
  private float americanArmyLevel = -0.5f / (float) DiplomacyButton80.hasTechnology;
  private float americalPopularHappiness = -0.5f / (float) DiplomacyButton80.hasTechnology;
  private float KGBPower = (float) (-5 * DiplomacyButton80.hasTechnology);
  private float KGBLoyalty = (float) (-3 * DiplomacyButton80.hasTechnology);
  private float generalsLoyalty = (float) (-3 * DiplomacyButton80.hasTechnology);
  private float politicalPower = (float) (-50 * DiplomacyButton80.hasTechnology);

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
    DoctrineState doctrineState;
    if (gameState.doctrines.TryGetValue(DoctrineType.DiplomacyLine, out doctrineState) && doctrineState.branch == AbstractDoctrine.DoctrineBranchType.Bottom || gameState.countries[gameState.playerCountry].militaryAlliance == Country.MilitaryAllianceType.PartnershipNATO)
      this.DeactivateButton(gameState, country);
    gameState.AmericanArmyLevel += this.americanArmyLevel;
    gameState.AmericanPopularHappiness += this.americalPopularHappiness;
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
    conditionFormatter1.AddMilitaryAllianceCondition(gameState, gameState.playerCountry, false, Country.MilitaryAllianceType.PartnershipNATO);
    conditionFormatter1.CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Central, 0, true, true);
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
    double americanArmyLevel = (double) this.americanArmyLevel;
    textFormatter2.AddAmericanArmyLevel(gameState1, (float) americanArmyLevel).AddAmericanPopularHappiness(gameState, this.americalPopularHappiness).AddSpecialServices(this.KGBPower).AddSpecialServicesLoyalty(this.KGBLoyalty).AddMilitaryStaffLoyalty(this.generalsLoyalty).AddPoliticalPower(this.politicalPower);
    textFormatter3.AddButtonDisableStandartText();
  }

  static DiplomacyButton80()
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
    DiplomacyButton80.hasTechnology = num != 0 ? 2 : 1;
  }
}
