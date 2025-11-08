using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(128 /*0x80*/)]
public class Decision128 : AbstractDecision
{
  public override int SortingOrder => this.Id;

  public override DecisionClass Class => DecisionClass.Periodic;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState)
  {
    gameState.PoliticalPower -= 100f;
    DoctrineUtils.ChangeDoctrine(gameState, DoctrineType.MigrationPolicy, 1, AbstractDoctrine.DoctrineBranchType.Bottom);
    this.ActivateDecision(gameState, this.Class, 12);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    List<Countries> countriesList = new List<Countries>()
    {
      Countries.China,
      Countries.India,
      Countries.Syria,
      Countries.Libia,
      Countries.Iraq,
      Countries.Vietnam
    };
    List<PoliticPosition> politicPositionList = new List<PoliticPosition>()
    {
      PoliticPosition.ChairmanOfTheCouncilOfMinisters,
      PoliticPosition.SecondSecretary,
      PoliticPosition.ForeignSecretary
    };
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}"];
    decisionDrawInfo.description = string.Format(LanguageManager.inst["decision_desc", $"decision{this.Id}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    foreach (Countries countries in countriesList)
    {
      if (gameState.countries[gameState.playerCountry].economyAlliance != Country.EconomyAllianceType.None && gameState.countries[countries].activeInGame)
        conditionsFormatter2.AddEconomyAllianceCondition(gameState, countries, true, gameState.countries[gameState.playerCountry].economyAlliance);
    }
    DecisionState decisionState;
    if (gameState.activeDecisions.TryGetValue(this.Id, out decisionState) && decisionState.cooldown.HasValue)
      conditionsFormatter1.AddTimeCondition(gameState, gameState.activeDecisions[this.Id]);
    conditionsFormatter1.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).GetDoctrineType(gameState, DoctrineType.MigrationPolicy, AbstractDoctrine.DoctrineBranchType.Bottom, 1, false, true).GetDoctrineType(gameState, DoctrineType.MigrationPolicy, AbstractDoctrine.DoctrineBranchType.TopLeft, 1, false, true);
    foreach (PoliticPosition politicPosition1 in politicPositionList)
    {
      Characters? politicPosition2 = gameState.politicPositions[politicPosition1];
      if (politicPosition2.HasValue)
      {
        Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter3 = conditionsFormatter1;
        GameState gameState1 = gameState;
        politicPosition2 = gameState.politicPositions[politicPosition1];
        int character = (int) politicPosition2.Value;
        conditionsFormatter3.AddCharacterLoyalCondition(gameState1, (Characters) character, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      }
      else
        conditionsFormatter1.AddCheckMinisterCondition(gameState, politicPosition1, true);
    }
    textFormatter.AddChangeDoctrine(gameState, DoctrineType.MigrationPolicy, AbstractDoctrine.DoctrineBranchType.Bottom, 1).AddPoliticalPower(-100f);
    decisionDrawInfo.result = $"{LanguageManager.inst["decision_desc", "decisionOnce"]}\n{textFormatter.FinalizeInColor()}";
    decisionDrawInfo.decisionType = DecisionType.PoliticalDecision;
    decisionDrawInfo.conditions = conditionsFormatter1.Finalize().Item2 + conditionsFormatter2.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter1.Finalize().Item1 && conditionsFormatter2.Finalize().Item1;
    return decisionDrawInfo;
  }
}
