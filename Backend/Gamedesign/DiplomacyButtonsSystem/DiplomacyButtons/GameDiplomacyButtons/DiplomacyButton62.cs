using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(62)]
public class DiplomacyButton62 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country == Countries.Manchuria;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    gameState.Reserve -= 150;
    gameState.PoliticalPower -= 150f;
    gameState.activeModificators.Add(41, new ModificatorState());
    CountryUtils.TransferRegion(gameState, Regions.KVZHD, gameState.regionsStorage[Regions.MainRussia]);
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
      buttonDescription = $"{EventUtils.GenerateButtonDescription(textFormatter1, textFormatter2, textFormatter3)}\n{this.AddModifesDescription(gameState)}"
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
    conditionFormatter1.AddModifiesActiveCondition(gameState, 41, false);
    conditionFormatter1.AddReserveCondition(gameState, 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddRelationsWithCountryCondition(gameState, country, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter1.AddCheckUnderInfl(gameState, country, gameState.playerCountry);
    conditionFormatter1.AddCountryHasRegionCondition(gameState, gameState.regionsStorage[Regions.MainRussia], Regions.KVZHD, false);
    if (gameState.countries[Countries.Manchuria].puppetType >= Country.PuppetType.PuppetOtherState)
      return;
    conditionFormatter1.AddCountryIsInOurCountryCondition(gameState, Countries.Manchuria, false);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    textFormatter1.AddRegionsCountryToCountry(gameState, Regions.KVZHD, gameState.regionsStorage[Regions.MainRussia], change_name2: true);
    textFormatter1.AddPoliticalPower(-150f);
    textFormatter1.AddReserveAction(-150f);
  }

  private string AddModifesDescription(GameState gameState)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    textFormatter.AddActiveModifies(gameState, 41, true);
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifInfluence"], "blue");
    textFormatter.AddUnityLevel(0.8f, true);
    textFormatter.AddLightIndustryEffectiveness(0.7f, true);
    textFormatter.AddHeavyIndustryEffectiveness(0.7f, true);
    textFormatter.AddAmericanArmyLevel(gameState, -0.8f, true);
    textFormatter.AddCombatability(-0.5f);
    return textFormatter.Finalize();
  }
}
