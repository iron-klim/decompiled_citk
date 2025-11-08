using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(118)]
public class Decision118 : AbstractDecision
{
  private readonly int LEVEL = 1;

  public override bool SupportsTransition => true;

  public override int TransitionDurationDays => 60;

  public override int SortingOrder => this.Id;

  public override DecisionClass Class => DecisionClass.Accepted;

  public override int? AssociatedModificatorId => new int?(90);

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState)
  {
    PoliticUtils.ChangeLoyalByTrait(gameState, Traits.Dissident, 10f);
    PoliticUtils.ChangeLoyalByTrait(gameState, Traits.Intelligent, 10f);
    PoliticUtils.ChangeLoyalByTrait(gameState, Traits.Peaceful, 10f);
    PoliticUtils.ChangeLoyalByTrait(gameState, Traits.StrongArm, -30f);
    PoliticUtils.ChangeLoyalByTrait(gameState, Traits.Atlantophobe, -30f);
    gameState.PoliticalPower -= 300f;
    gameState.IntelligentsiaLoyalty += 25f;
    gameState.ArmyLoyalty += 50f;
    gameState.MilitaryStaffLoyalty -= 50f;
    if (!gameState.politicPositions[PoliticPosition.MinisterOfDefense].HasValue)
      return;
    gameState.characters[gameState.politicPositions[PoliticPosition.MinisterOfDefense].Value].RelationsToPlayer -= 80f;
  }

  public override void DoDecisionAfterTransitionEnded(GameState gameState)
  {
    gameState.activeModificators.Remove(this.AssociatedModificatorId.Value);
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
      decisionType = DecisionType.ArmyDecision,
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
    conditionFormatter.AddModifiesActiveCondition(gameState, 90, true).AddPoliticalPowerCondition(gameState, 300, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddGeneralsLoyalCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPowerfulPoliticCondition(gameState, 60, 10, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter.AddCheckMinisterCondition(gameState, PoliticPosition.MinisterOfDefense, true);
  }

  private void CreateDecisionDescription(GameState gameState, params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[2];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter4 = textFormatters[3];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter5 = textFormatters[5];
    GameState gameState1 = gameState;
    int num = this.AssociatedModificatorId.Value;
    textFormatter4.AddActiveModifiesDecision(gameState1, num, false);
    textFormatter1.AddPoliticalPower(-300f).AddIntelligentsiaLoyalty(25f, change_color: true).AddArmyLoyalty(50f, change_color: true).AddMilitaryStaffLoyalty(-50f);
    if (gameState.politicPositions[PoliticPosition.MinisterOfDefense].HasValue)
      textFormatter1.AddPoliticLoyality(-80, gameState.politicPositions[PoliticPosition.MinisterOfDefense].Value);
    textFormatter1.AddTraitPoliticLoyality(10f, Traits.Dissident, change_color: true).AddTraitPoliticLoyality(10f, Traits.Intelligent, change_color: true).AddTraitPoliticLoyality(10f, Traits.Peaceful, change_color: true).AddTraitPoliticLoyality(-30f, Traits.StrongArm).AddTraitPoliticLoyality(-30f, Traits.Atlantophobe);
  }

  private string GetModificatorString(GameState gameState)
  {
    int num = gameState.activeModificators.ContainsKey(90) ? gameState.activeModificators[90].level : 1;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    textFormatter.AddEducation(-0.2f * (float) num).AddHealthCare(-0.2f * (float) num).AddSelfFulfillment(-0.3f * (float) num).AddIntelligentsiaLoyalty(-0.3f * (float) num).AddArmyLoyalty(-0.2f * (float) num).AddMilitaryStaffLoyalty(num < 5 ? 1f : 3f, change_color: true).AddCombatability(num < 5 ? 1f : 3f, change_color: true).AddTraitPoliticLoyality(-1f, Traits.Dissident).AddTraitPoliticLoyality(-1f, Traits.Intelligent).AddTraitPoliticLoyality(-1f, Traits.Peaceful).AddTraitPoliticLoyality(1f, Traits.StrongArm, change_color: true).AddTraitPoliticLoyality(1f, Traits.Atlantophobe, change_color: true);
    if (num > 3)
      textFormatter.AddPhysicsPoints((float) -num).AddCivilianPoints((float) -num).AddCyberneticPoints((float) -num).AddCorruptionLevel(0.2f * (float) num);
    if (num > 4)
      textFormatter.AddPoliticalPower((float) (-5 * num)).AddOrderLevel(-0.5f * (float) num);
    return textFormatter.NewFinalizeInColor();
  }
}
