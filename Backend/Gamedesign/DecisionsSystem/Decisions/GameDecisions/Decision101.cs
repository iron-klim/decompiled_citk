using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(101)]
public class Decision101 : AbstractDecision
{
  public override DecisionClass Class => DecisionClass.Activated;

  public override int SortingOrder => 101;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override int? AssociatedModificatorId => new int?(83);

  public override void DoDecision(GameState gameState)
  {
    gameState.PoliticalPower -= 100f;
    switch (gameState.activeModificators[83].level)
    {
      case 1:
        gameState.activeModificators[83].level = 2;
        break;
      case 2:
        gameState.activeModificators[83].level = 1;
        break;
    }
    this.ActivateDecision(gameState, this.Class);
  }

  public override DecisionDrawInfo GetDecisionDrawInfo(GameState gameState)
  {
    DecisionDrawInfo decisionDrawInfo = new DecisionDrawInfo();
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    decisionDrawInfo.Id = this.Id;
    decisionDrawInfo.title = LanguageManager.inst["decision_names", $"decision{this.Id}var{(gameState.activeModificators[83].level == 1 ? 1 : 0)}"];
    decisionDrawInfo.description = LanguageManager.inst["decision_desc", $"decision{this.Id}var{(gameState.activeModificators[83].level == 1 ? 1 : 0)}"];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
    conditionsFormatter1.AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifInfluence"], "#ffcc33");
    switch (gameState.activeModificators[83].level)
    {
      case 1:
        conditionsFormatter2.HasFourFactionDominate(gameState, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, Factions.NationalLiberal, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        conditionsFormatter2.GetDoctrineType(gameState, DoctrineType.LegislationLaw, AbstractDoctrine.DoctrineBranchType.Top, 2, true);
        textFormatter.AddParagraph(true);
        textFormatter.AddText($"{LanguageManager.inst["decision_desc", $"decision{this.Id}var2"]}: {(!DoctrineUtils.IsPlannedEconomy(gameState) || DoctrineUtils.IsTransisitionalEconomy(gameState) ? "<sprite=1>" : "<sprite=0>")}", "#ffcc33");
        textFormatter.AddEnemiesRelations(gameState, 3f, true);
        textFormatter.AddIntelligentsiaLoyalty(3f, change_color: true).AddForgeryLevel(1f).AddRadicalsPower(1f).AddLiberalizationLevel(1f).AddOrderLevel(-1f).AddSpecialServicesLoyalty(-1f);
        textFormatter.AddPoliticalPower(-50f);
        textFormatter.AddParagraph(true);
        textFormatter.AddText($"{LanguageManager.inst["decision_desc", $"decision{this.Id}var3"]}: {(DoctrineUtils.IsTransisitionalEconomy(gameState) ? "<sprite=0>" : "<sprite=1>")}", "#ffcc33");
        textFormatter.AddEnemiesRelations(gameState, 3f, true);
        textFormatter.AddIntelligentsiaLoyalty(3f, change_color: true).AddLuxuryGoodsLevel(-1f).AddFirstNeedsGoods(-3f);
        textFormatter.AddParagraph(true);
        textFormatter.AddText($"{LanguageManager.inst["decision_desc", $"decision{this.Id}var4"]}: {(DoctrineUtils.IsPlannedEconomy(gameState) || DoctrineUtils.IsTransisitionalEconomy(gameState) ? "<sprite=1>" : "<sprite=0>")}", "#ffcc33");
        textFormatter.AddCompetitivenessLevel(1f, change_color: true);
        textFormatter.AddExport(1f, change_color: true).AddSelfFulfillment(1f, change_color: true).AddLiberalizationLevel(1f);
        break;
      case 2:
        conditionsFormatter2.HasFourFactionDominate(gameState, Factions.SocialPatriot, Factions.NeoTrotskyist, Factions.NeoStalinist, Factions.Conservative, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        conditionsFormatter2.GetDoctrineType(gameState, DoctrineType.LegislationLaw, AbstractDoctrine.DoctrineBranchType.Top, 2, true);
        textFormatter.AddText($"{LanguageManager.inst["decision_desc", $"decision{this.Id}var2"]}: {(!DoctrineUtils.IsPlannedEconomy(gameState) || DoctrineUtils.IsTransisitionalEconomy(gameState) ? "<sprite=1>" : "<sprite=0>")}", "#ffcc33");
        textFormatter.AddText(string.Format(LanguageManager.inst["modif_desc", "modif83var3"], (object) ((int) gameState.Export / 10), (object) 1, (object) 10), "#00e600");
        textFormatter.AddPoliticalPower(10f, change_color: true);
        textFormatter.AddOrderLevel(1f, change_color: true);
        textFormatter.AddSpecialServices(1f, change_color: true);
        textFormatter.AddCorruptionLevel(-1f, change_color: true);
        textFormatter.AddParagraph(true);
        textFormatter.AddText($"{LanguageManager.inst["decision_desc", $"decision{this.Id}var3"]}: {(DoctrineUtils.IsTransisitionalEconomy(gameState) ? "<sprite=0>" : "<sprite=1>")}", "#ffcc33");
        textFormatter.AddText(string.Format(LanguageManager.inst["modif_desc", "modif83var3"], (object) ((int) gameState.Export / 5), (object) 1, (object) 5), "#00e600");
        textFormatter.AddOrderLevel(1f, change_color: true).AddSpecialServices(1f, change_color: true);
        textFormatter.AddParagraph(true);
        textFormatter.AddText($"{LanguageManager.inst["decision_desc", $"decision{this.Id}var4"]}: {(DoctrineUtils.IsPlannedEconomy(gameState) || DoctrineUtils.IsTransisitionalEconomy(gameState) ? "<sprite=1>" : "<sprite=0>")}", "#ffcc33");
        textFormatter.AddText(string.Format(LanguageManager.inst["modif_desc", "modif83var3"], (object) ((int) gameState.Export / 10), (object) 1, (object) 10), "#00e600");
        textFormatter.AddCorruptionLevel(1f).AddForgeryLevel(1f).AddPoliticalPower(-50f);
        break;
    }
    textFormatter.AddParagraph(true).AddText(LanguageManager.inst["events", "OnceEffect"], "#ffcc33").AddPoliticalPower(-100f);
    decisionDrawInfo.result = textFormatter.Finalize();
    decisionDrawInfo.conditions = conditionsFormatter1.Finalize().Item2 + conditionsFormatter2.Finalize().Item2;
    decisionDrawInfo.conditionsMet = conditionsFormatter1.Finalize().Item1 && conditionsFormatter2.Finalize().Item1;
    decisionDrawInfo.decisionType = DecisionType.EconomicDecision;
    return decisionDrawInfo;
  }
}
