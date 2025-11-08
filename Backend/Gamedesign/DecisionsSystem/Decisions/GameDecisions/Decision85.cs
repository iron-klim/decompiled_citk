using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(85)]
public class Decision85 : AbstractDecision
{
  public override int SortingOrder => this.Id;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override int? AssociatedModificatorId => new int?(67);

  public override DecisionClass Class => DecisionClass.Activated;

  public override void DoDecision(GameState gameState)
  {
    if (!gameState.activeDecisions[85].enabled)
    {
      ModificatorState modificatorState = new ModificatorState()
      {
        level = 1
      };
      gameState.activeModificators.Add(67, modificatorState);
      foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter && PoliticUtils.GetFactionFromPolitician(gameState, pol.Key) < Factions.Reformist)))
        keyValuePair.Value.RelationsToPlayer -= 25f;
    }
    else
    {
      gameState.activeModificators.Remove(67);
      gameState.PoliticalPower -= 50f;
      gameState.countries[Countries.USA].RelationshipWithPlayer -= 100f;
      CountryUtils.ChangeZoneRelations(gameState, -25f);
      foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter && PoliticUtils.GetFactionFromPolitician(gameState, pol.Key) >= Factions.Reformist)))
        keyValuePair.Value.RelationsToPlayer -= 25f;
    }
    this.ActivateDecision(gameState, this.Class);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] effectFormatters = EventUtils.CreateDecisionEffectFormatters();
    (Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter first, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter second, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter third) = EventUtils.CreateButtonConditionFormatters();
    this.CreateDecisionCondition(gameState, first, second, third);
    this.CreateDecisionDescription(gameState, effectFormatters);
    return new DecisionDrawInfo()
    {
      Id = this.Id,
      title = EventUtils.FormatDecisionTitle(this.Id, this.Class),
      description = EventUtils.FormatDecisionDescription(this.Id, $"decision{this.Id}var{(this.IsActive(gameState) ? 0 : 1)}"),
      result = EventUtils.GenerateDecisionEffects(gameState, effectFormatters),
      decisionType = DecisionType.DiplomaticDecision,
      conditions = EventUtils.GenerateConditions(first, second, third),
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0
    };
  }

  private void CreateDecisionCondition(
    GameState gameState,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter1 = conditionFormatters[0];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter2 = conditionFormatters[1];
    if (!this.IsActive(gameState))
    {
      conditionFormatter1.AddPlannedEconomyCondition(gameState, false);
      conditionFormatter1.CheckDoctrine(gameState, DoctrineType.MigrationPolicy, AbstractDoctrine.DoctrineBranchType.Central, 0, false);
      conditionFormatter1.CheckDoctrine(gameState, DoctrineType.PricingPolicy, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
      conditionFormatter1.CheckDoctrine(gameState, DoctrineType.TradePolicy, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
      conditionFormatter2.GetDoctrineType(gameState, DoctrineType.JudicialPower, AbstractDoctrine.DoctrineBranchType.Bottom, 0, true);
      conditionFormatter2.AddDefconCondition(gameState, 5, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal);
    }
    else
    {
      conditionFormatter1.AddPoliticalPowerCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      if (gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.doctrines[DoctrineType.SeparationOfGovernmentBranches].branch == AbstractDoctrine.DoctrineBranchType.Top)
      {
        if (gameState.politicPositions[PoliticPosition.ChairmanOfTheCouncilOfMinisters].HasValue)
          conditionFormatter1.AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.ChairmanOfTheCouncilOfMinisters].Value, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        else
          conditionFormatter1.AddCheckMinisterCondition(gameState, PoliticPosition.ChairmanOfTheCouncilOfMinisters, true);
      }
      else if (gameState.politicPositions[PoliticPosition.ForeignSecretary].HasValue)
        conditionFormatter1.AddCharacterLoyalCondition(gameState, gameState.politicPositions[PoliticPosition.ForeignSecretary].Value, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      else
        conditionFormatter1.AddCheckMinisterCondition(gameState, PoliticPosition.ForeignSecretary, true);
    }
  }

  private void CreateDecisionDescription(GameState gameState, params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[4];
    if (!this.IsActive(gameState))
    {
      textFormatter2.AddActiveModifiesDecision(gameState, 67, true, addEffects: this.GetModificatorString(gameState));
      textFormatter1.AddText(LanguageManager.inst["decision_desc", $"decision{this.Id}var2"], "#FF0000");
    }
    else
    {
      textFormatter1.AddActiveModifies(gameState, 67, false, change_color: true);
      textFormatter1.AddPoliticalPower(-50f);
      textFormatter1.AddCountryRelations(gameState, -100f, Countries.USA, change_name: true);
      textFormatter1.AddCountryZoneRelations(-25f);
      textFormatter1.AddText(LanguageManager.inst["decision_desc", $"decision{this.Id}var3"], "#FF0000");
    }
  }

  private string GetModificatorString(GameState gameState)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modif67var2"], "#00e600");
    textFormatter.AddCompetitivenessLevel(1f, change_color: true);
    textFormatter.AddExport(1f, change_color: true);
    textFormatter.AddCountryRelations(gameState, 1f, Countries.USA, change_color: true, change_name: true);
    textFormatter.AddCountryZoneRelations(1f, change_color: true);
    textFormatter.AddCountryLiberalization(gameState, 2f, Countries.USSR, true, change_color: true);
    return textFormatter.NewFinalizeInColor();
  }
}
