using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using System.Collections.Generic;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(147)]
public class Decision147 : AbstractDecision
{
  public override bool SupportsTransition => true;

  public override int TransitionDurationDays => 160 /*0xA0*/;

  public override int SortingOrder => this.Id;

  public override DecisionClass Class => DecisionClass.Accepted;

  public override int? AssociatedModificatorId => new int?(58);

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState)
  {
    gameState.PoliticalPower -= 250f;
    gameState.Reserve -= 50;
  }

  public override void DoDecisionAfterTransitionEnded(GameState gameState)
  {
    gameState.activeModificators.Add(58, new ModificatorState()
    {
      level = 1
    });
    EventManager.inst.ProccessEventImmediately(gameState, 370, true);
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
      description = EventUtils.FormatDecisionDescription(this.Id),
      result = EventUtils.GenerateDecisionEffects(gameState, effectFormatters, days: this.TransitionDurationDays, transit: this.SupportsTransition, Id: this.Id),
      decisionType = DecisionType.PoliticalDecision,
      conditions = EventUtils.GenerateConditions(first, second, third),
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0
    };
  }

  private void CreateDecisionCondition(
    GameState gameState,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter = conditionFormatters[0];
    conditionFormatter.AddDecisionTransit(gameState, this.Id);
    conditionFormatter.AddReligionCondition(gameState, 1, true);
    conditionFormatter.HasCountryLeft(gameState, gameState.playerCountry, true);
    conditionFormatter.AddReserveCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter.AddPoliticalPowerCondition(gameState, 250, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter.AddAveragePolitburoRelationsToCharacterCondition(gameState, gameState.gameCharacter, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
  }

  private void CreateDecisionDescription(GameState gameState, params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[2];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[3];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter4 = textFormatters[5];
    GameState gameState1 = gameState;
    int num = this.AssociatedModificatorId.Value;
    string modificatorString = this.GetModificatorString(gameState);
    textFormatter3.AddActiveModifiesDecision(gameState1, num, true, addEffects: modificatorString);
    textFormatter1.AddReserveAction(-50f);
    textFormatter1.AddPoliticalPower(-250f);
    textFormatter4.AddActiveEvent("events370Title");
  }

  private string GetModificatorString(GameState gameState)
  {
    UnitOfWork unitOfWork = UnitOfWork.StartCreation();
    unitOfWork.AddCountryRelations(gameState, 1f, gameState.regionsStorage[Regions.MainRussia], change_name: true);
    unitOfWork.AddDiplomacyVector(gameState, 1f, gameState.regionsStorage[Regions.MainRussia], change_name: true);
    unitOfWork.AddSpiritualContentment(1f);
    unitOfWork.AddUnityLevel(1f);
    unitOfWork.AddIntelligentsiaLoyalty(-1f);
    unitOfWork.AddFreedomLevel(0.5f);
    unitOfWork.AddLiberalizationLevel(-0.5f);
    unitOfWork.AddRadicalsPower(-0.2f);
    unitOfWork.AddCountryRelations(gameState, 1f, gameState.regionsStorage[Regions.California], change_name: true);
    unitOfWork.AddFactionLoyalNumByList(gameState, -1f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative
    });
    return unitOfWork.NewFinalizeInColor();
  }
}
