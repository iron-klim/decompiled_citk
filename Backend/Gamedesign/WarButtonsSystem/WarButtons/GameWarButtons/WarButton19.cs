using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.WarButtonsSystem.WarButtons.GameWarButtons;

[WarButton(WarButtonsTypes.Concessions)]
public class WarButton19 : AbstractWarButton
{
  public override AbstractWarButton.WarButtonType ButtonDisplayType
  {
    get => AbstractWarButton.WarButtonType.CheckButton;
  }

  public override AbstractWarButton.WarButtonPosition ButtonPositionType
  {
    get => AbstractWarButton.WarButtonPosition.AllySide;
  }

  public override AbstractWarButton.WarButtonScope ButtonScope
  {
    get => AbstractWarButton.WarButtonScope.War;
  }

  public override WarButtonDrawInfo GetButtonDrawInfo(
    GameState gameState,
    Wars war,
    int sectorNumber)
  {
    WarButtonDrawInfo buttonDrawInfo = base.GetButtonDrawInfo(gameState, war, sectorNumber);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    if (gameState.currentWars[war].dateEndButtons.ContainsKey(this.Type) && gameState.date < gameState.currentWars[war].dateEndButtons[this.Type])
    {
      buttonDrawInfo.canBeActivated = false;
      conditionsFormatter.AddCheckDateCondition(gameState, gameState.currentWars[war].dateEndButtons[this.Type].Month, gameState.currentWars[war].dateEndButtons[this.Type].Year, true);
    }
    WarInfo currentWar = gameState.currentWars[war];
    if (gameState.politicPositions[PoliticPosition.ForeignSecretary].HasValue)
      conditionsFormatter.AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.ForeignSecretary].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
    else
      conditionsFormatter.AddCheckThisMinisterCondition(gameState, PoliticPosition.ForeignSecretary);
    if (!buttonDrawInfo.alreadyChecked)
    {
      conditionsFormatter.AddCheckWarButtonCondition(gameState, war, WarButtonsTypes.HumanitarianAid, false).AddCheckWarButtonCondition(gameState, war, WarButtonsTypes.OpenAgreement, false).CheckDoctrine(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomLeft, 0, false, true);
      buttonDrawInfo.title = LanguageManager.inst["wars_buttons_name", $"var{(int) this.Type}Set"];
      if (conditionsFormatter.Finalize().Item1)
        buttonDrawInfo.canBeActivated = true;
    }
    else
    {
      buttonDrawInfo.canBeActivated = true;
      buttonDrawInfo.title = LanguageManager.inst["wars_buttons_name", $"var{(int) this.Type}Get"];
    }
    GameState gameState1 = gameState;
    int? nullable = currentWar.PlayersSide(gameState);
    int num1 = 1;
    int country1 = nullable.GetValueOrDefault() == num1 & nullable.HasValue ? (int) currentWar.firstSideMapCountry : (int) currentWar.secondSideMapCountry;
    int tradeValue = CountryUtils.GetTradeValue(gameState1, (Countries) country1);
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatter1.AddEveryMonthInfluenceText().AddIncomeSource(gameState, (float) tradeValue * 4f);
    GameState gameState2 = gameState;
    nullable = gameState.currentWars[war].PlayersSide(gameState);
    int num2 = 1;
    int country2 = nullable.GetValueOrDefault() == num2 & nullable.HasValue ? (int) gameState.currentWars[war].firstSideMapCountry : (int) gameState.currentWars[war].secondSideMapCountry;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatter2.AddDiplomacyVector(gameState2, -0.5f, (Countries) country2);
    GameState gameState3 = gameState;
    nullable = currentWar.PlayersSide(gameState);
    int num3 = 1;
    int country3 = nullable.GetValueOrDefault() == num3 & nullable.HasValue ? (int) currentWar.firstSideMapCountry : (int) currentWar.secondSideMapCountry;
    textFormatter3.AddCountryRelations(gameState3, -1f, (Countries) country3);
    textFormatter1.AddWarMoraleToOurSide(gameState, (float) tradeValue * -0.4f, war);
    (bool, string) tuple = conditionsFormatter.Finalize();
    buttonDrawInfo.description = $"{LanguageManager.inst["wars_buttons_desc", $"var{(int) this.Type}"]}\n{(!buttonDrawInfo.alreadyChecked ? tuple.Item2 : (string) null)}{textFormatter1.Finalize()}";
    return buttonDrawInfo;
  }

  public override void DoButtonInfluence(GameState gameState, Wars war, int sectorNumber)
  {
    WarInfo currentWar = gameState.currentWars[war];
    int? nullable = gameState.currentWars[war].PlayersSide(gameState);
    int num = 1;
    Countries key = nullable.GetValueOrDefault() == num & nullable.HasValue ? gameState.currentWars[war].firstSideMapCountry : gameState.currentWars[war].secondSideMapCountry;
    gameState.countries[key].ForeignPolicyVector -= 0.5f;
    --gameState.countries[key].RelationshipWithPlayer;
    GameState gameState1 = gameState;
    currentWar.AddOurSideSectorsMorale(gameState1, -0.4f);
  }
}
