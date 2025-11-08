using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons.GameDiplomacyButtons;

[DiplomacyButton(47)]
public class DiplomacyButton47 : AbstractDiplomacyButton
{
  public override Backend.Gamedesign.DiplomacyButtonType ButtonType
  {
    get => Backend.Gamedesign.DiplomacyButtonType.OneTimeButton;
  }

  public override bool CheckDisplayConditions(GameState gameState, Countries country)
  {
    WarEndingInfo warEndingInfo;
    return country == Countries.NorthKorea && gameState.endedWars.TryGetValue(Wars.KoreanWar, out warEndingInfo) && warEndingInfo.warResultStatus == WarInfo.WarResultStatus.FirstSideWin;
  }

  public override void DoButton(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[Countries.NorthKorea];
    country1.RelationshipWithPlayer += 25f;
    country1.ForeignPolicyVector += 25f;
    country1.puppetOf = new Countries?(gameState.playerCountry);
    country1.puppetType = Country.PuppetType.UnderInfluence;
    gameState.PoliticalPower -= 75f;
    gameState.Reserve -= 15;
    this.AccepteButton(gameState, country);
    base.DoButton(gameState, country);
  }

  public override DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    Country country2 = gameState.countries[gameState.playerCountry];
    DiplomacyButtonDrawInfo buttonDrawInfo = new DiplomacyButtonDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    WarEndingInfo warEndingInfo;
    gameState.endedWars.TryGetValue(Wars.KoreanWar, out warEndingInfo);
    int endingNum = warEndingInfo.endingNum;
    conditionsFormatter1.AddReserveCondition(gameState, 15, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatter1.AddPoliticalPowerCondition(gameState, 75, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (!gameState.politicPositions[PoliticPosition.ForeignSecretary].HasValue)
      conditionsFormatter1.AddCheckMinisterCondition(gameState, PoliticPosition.ForeignSecretary, true);
    else
      conditionsFormatter1.AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.ForeignSecretary].Value, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatter1.CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 0, true, true);
    conditionsFormatter1.AddCheckUnderOurInfl(gameState, country, false);
    conditionsFormatter1.AddEconomyAllianceCondition(gameState, gameState.playerCountry, true, Country.EconomyAllianceType.COMECON);
    switch (endingNum)
    {
      case 1:
        conditionsFormatter1.HasCountryAuthoritarian(gameState, Countries.USSR, true);
        conditionsFormatter1.AddCondition(LanguageManager.inst["buttons_desc", $"button{this.Id}var1"], gameState.acceptedDiplomacyButtons.ContainsKey(46));
        conditionsFormatter2.AddEconomyAllianceCondition(gameState, Countries.China, true, Country.EconomyAllianceType.COMECON);
        conditionsFormatter2.AddCheckCountry(gameState, Countries.China, false);
        conditionsFormatter2.CheckWarActive(gameState, Wars.ChineseWar, false);
        break;
      case 2:
        conditionsFormatter1.HasCountryAuthoritarian(gameState, Countries.USSR, true);
        conditionsFormatter1.AddMilitaryAllianceCondition(gameState, Countries.USA, false, Country.MilitaryAllianceType.NATO);
        conditionsFormatter2.AddEconomyAllianceCondition(gameState, Countries.China, true, Country.EconomyAllianceType.COMECON);
        conditionsFormatter2.AddCheckCountry(gameState, Countries.China, false);
        conditionsFormatter2.CheckWarActive(gameState, Wars.ChineseWar, false);
        break;
      case 3:
        conditionsFormatter1.AddCondition(LanguageManager.inst["buttons_desc", $"button{this.Id}var1"], gameState.acceptedDiplomacyButtons.ContainsKey(46));
        conditionsFormatter2.AddEconomyAllianceCondition(gameState, Countries.China, true, Country.EconomyAllianceType.COMECON);
        conditionsFormatter2.AddCheckCountry(gameState, Countries.China, false);
        conditionsFormatter2.CheckWarActive(gameState, Wars.ChineseWar, false);
        break;
      case 4:
        conditionsFormatter2.AddEconomyAllianceCondition(gameState, Countries.Laos, true, Country.EconomyAllianceType.COMECON);
        conditionsFormatter2.AddEconomyAllianceCondition(gameState, Countries.Kampuchia, true, Country.EconomyAllianceType.COMECON);
        conditionsFormatter2.AddEconomyAllianceCondition(gameState, Countries.Vietnam, true, Country.EconomyAllianceType.COMECON);
        break;
    }
    textFormatter.AddPoliticalPower(-75f);
    textFormatter.AddReserveAction(-15f);
    textFormatter.AddCountryRelations(gameState, 25f, Countries.NorthKorea, change_name: true);
    textFormatter.AddDiplomacyVector(gameState, Countries.NorthKorea, 25f, change_name: true);
    textFormatter.AddChangePuppetType(gameState, Countries.NorthKorea, Countries.USSR, Country.PuppetType.UnderInfluence, change_name1: true);
    buttonDrawInfo.buttonName = string.Format(LanguageManager.inst["buttons_names", $"button{this.Id}"]);
    buttonDrawInfo.conditionsMet = this.CheckConditions(conditionsFormatter1, conditionsFormatter2);
    buttonDrawInfo.conditionsText = this.GenerateConditions(conditionsFormatter1, conditionsFormatter2);
    buttonDrawInfo.buttonDescription = $"<color=blue>{LanguageManager.inst["buttons_names", "buttons_infl"]}</color>\n{textFormatter.FinalizeInColor()}";
    buttonDrawInfo.diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Diplomatic;
    buttonDrawInfo.isActive = buttonDrawInfo.conditionsMet;
    return buttonDrawInfo;
  }

  private string GenerateConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    string conditions = (string) null;
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2 + secondCondition.Finalize().Item2;
    else if (firstCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2;
    else if (secondCondition.HasConditions)
      conditions = secondCondition.Finalize().Item2;
    return conditions;
  }

  private bool CheckConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      return firstCondition.Finalize().Item1 && secondCondition.Finalize().Item1;
    if (firstCondition.HasConditions)
      return firstCondition.Finalize().Item1;
    return !secondCondition.HasConditions || secondCondition.Finalize().Item1;
  }
}
