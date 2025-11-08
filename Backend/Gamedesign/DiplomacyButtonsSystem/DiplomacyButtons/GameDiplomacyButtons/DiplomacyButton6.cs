using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(6)]
public class DiplomacyButton6 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.CheckButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    return country != gameState.playerCountry && CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(country);
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    if (!this.IsButtonActive(gameState, country))
    {
      this.ActivateButton(gameState, country);
      gameState.countries[country].stateOfEmergency = 1;
    }
    else
    {
      gameState.countries[country].RelationshipWithPlayer -= 5f;
      gameState.countries[country].stateOfEmergency = 0;
      this.DeactivateButton(gameState, country);
    }
    base.DoButton(gameState, country);
  }

  public override int GetExpenses(GameState gameState, Countries country)
  {
    return gameState.countries[country].stateOfEmergency;
  }

  public override void DoInfluence(GameState gameState, Countries country)
  {
    float stateOfEmergency = (float) gameState.countries[country].stateOfEmergency;
    gameState.UnityLevel -= stateOfEmergency;
    gameState.RadicalsPower -= stateOfEmergency / 2f;
    gameState.LiberalizationLevel -= stateOfEmergency / 2f;
    if (CountryUtils.GetRepublicsOfPlayerKeys(gameState).Contains(country) && gameState.countries[country].activeInGame)
      return;
    this.DeactivateButton(gameState, country);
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
      diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Military,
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
    conditionFormatter1.CheckDoctrine(gameState, DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Central, 0, true);
    conditionFormatter1.AddPoliticalPowerCondition(gameState, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter2.AddDiplomacyVectorCondition(gameState, country, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE, true);
    conditionFormatter2.AddLeaderTypeCondition(gameState, country, Country.LeaderType.Separatist, false);
    conditionFormatter2.GetDoctrineType(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 2, true, true);
  }

  private void CreateButtonDescription(
    GameState gameState,
    Countries country,
    params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    int num = gameState.countries[country].stateOfEmergency > 0 ? gameState.countries[country].stateOfEmergency : 1;
    if (!this.IsButtonActive(gameState, country))
      textFormatter1.AddCountryRelations(gameState, -5f, country, change_name: true);
    textFormatter2.AddUnityLevel((float) -num);
    textFormatter2.AddDiplomacyExpences((float) num);
    textFormatter2.AddRadicalsPower((float) num / 2f);
    textFormatter2.AddLiberalizationLevel((float) num / 2f);
    textFormatter2.AddText(LanguageManager.inst["conditions", "Adds39"], "#006400");
  }
}
