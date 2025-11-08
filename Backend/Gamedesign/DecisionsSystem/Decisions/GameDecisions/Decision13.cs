using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.DecisionsSystem.Decisions.GameDecisions;

[Decision(13)]
public class Decision13 : AbstractDecision
{
  public override bool SupportsTransition => true;

  public override int TransitionDurationDays => 90;

  public override int SortingOrder => this.Id;

  public override (ScienceTree scienceTree, int technologyId)? AssociatedTechnology
  {
    get => new (ScienceTree, int)?((ScienceTree.Computers, 3));
  }

  public override int? AssociatedModificatorId => new int?(24);

  public override DecisionClass Class => DecisionClass.Accepted;

  public override bool CheckDisplayConditions(GameState gameState) => true;

  public override void DoDecision(GameState gameState) => gameState.Reserve -= 150;

  private float AddValueSev(GameState gameState)
  {
    return Math.Min(gameState.countries[gameState.playerCountry].economyAlliance == Country.EconomyAllianceType.COMECON ? (float) gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.economyAlliance == Country.EconomyAllianceType.COMECON)) : 1f, 15f);
  }

  private float AddRelMult(GameState gameState)
  {
    return gameState.technologies[ScienceTree.American][7].state == TechnologyStatus.TechnologyState.Completed ? 1f : 3f;
  }

  private float AddSocMult(GameState gameState)
  {
    return gameState.technologies[ScienceTree.American][7].state == TechnologyStatus.TechnologyState.Completed ? 0.5f : 1f;
  }

  public override void DoDecisionAfterTransitionEnded(GameState gameState)
  {
    gameState.activeModificators.Add(24, new ModificatorState()
    {
      level = 1
    });
    float num1 = this.AddValueSev(gameState);
    float num2 = this.AddRelMult(gameState);
    float num3 = this.AddRelMult(gameState);
    CountryUtils.ChangeZoneRelations(gameState, num1 * 3f);
    gameState.countries[Countries.USA].RelationshipWithPlayer += num1 * num2;
    gameState.countries[Countries.China].RelationshipWithPlayer += num1 * num2;
    if (gameState.technologies[ScienceTree.American][7].state != TechnologyStatus.TechnologyState.Completed)
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
      {
        if (c.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact || c.Value.economyAlliance == Country.EconomyAllianceType.COMECON)
        {
          Countries? puppetOf = c.Value.puppetOf;
          Countries playerCountry = gameState.playerCountry;
          if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue && c.Value.puppetType > Country.PuppetType.EqualState)
            return c.Value.zoneType < Country.ZoneType.SouthEastAsia;
        }
        return false;
      })))
        keyValuePair.Value.LiberalizationVector -= num1 * 3f;
    }
    else
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact)))
        keyValuePair.Value.LiberalizationVector -= num1;
    }
    foreach (Country republicsOfPlayerValue in CountryUtils.GetRepublicsOfPlayerValues(gameState))
      republicsOfPlayerValue.RelationshipWithPlayer += num1 * num2;
    gameState.AmericanPopularHappiness -= num1 * num2;
    gameState.RadicalsPower -= num1 * num3;
    gameState.UnityLevel += num1 * num3;
    gameState.ServicesEffectiveness += num1 * num3;
    gameState.SelfFulfillment += num1 * num3;
    gameState.CompetitivenessLevel += num1 * num3;
    CountryUtils.MakeBoundaryForCountry(gameState);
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
      decisionType = DecisionType.ComputerDecision,
      conditions = EventUtils.GenerateConditions(first, second, third),
      conditionsMet = (EventUtils.CheckConditions(first, second, third) ? 1 : 0) != 0
    };
  }

  private void CreateDecisionCondition(
    GameState gameState,
    params Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionFormatters)
  {
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionFormatter = conditionFormatters[0];
    conditionFormatter.AddTechCondition(gameState, ScienceTree.Computers, 3, true);
    conditionFormatter.AddModifiesActiveCondition(gameState, 23, true);
    conditionFormatter.AddReserveCondition(gameState, 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionFormatter.AddDecisionTransit(gameState, this.Id);
  }

  private void CreateDecisionDescription(GameState gameState, params Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatters)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter1 = textFormatters[0];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter2 = textFormatters[3];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter3 = textFormatters[5];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter4 = textFormatters[6];
    textFormatter1.AddReserveAction(-150f);
    textFormatter2.AddActiveModifiesDecision(gameState, 24, true, addEffects: this.GetModificatorString(gameState));
    bool flag = gameState.technologies[ScienceTree.American][7].state == TechnologyStatus.TechnologyState.Completed;
    float num = this.AddValueSev(gameState);
    for (int index = 0; index < 12; ++index)
      textFormatter3.AddText(string.Format(LanguageManager.inst["decision_desc", $"decision12var{index}"], (object) (float) (!flag ? (double) num * 3.0 : (double) num), (object) CountryUtils.GetCountryName(gameState, Countries.USA, true), (object) CountryUtils.GetCountryName(gameState, Countries.China, true), (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) (float) (!flag ? (double) num : (double) num / 3.0), (object) this.AddRelMult(gameState), (object) this.AddSocMult(gameState), (object) CountryUtils.GetEconomicAllianceName(gameState, Country.EconomyAllianceType.COMECON)), "#00e600");
    textFormatter4.AddText(string.Format(LanguageManager.inst["decision_desc", "decision12var12"], (object) CountryUtils.GetCountryName(gameState, Countries.USA, true)));
  }

  private string GetModificatorString(GameState gameState)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    textFormatter.AddEmploymentLevel(3f);
    textFormatter.AddSelfFulfillment(2f);
    textFormatter.AddEducationAccess(2f);
    textFormatter.AddEducation(2f);
    textFormatter.AddServicesEffectiveness(1f);
    textFormatter.AddLuxuryGoodsLevel(1f);
    textFormatter.AddCyberneticPoints(4f);
    textFormatter.AddRadicalsPower(1f);
    textFormatter.AddLiberalizationLevel(2f);
    return textFormatter.NewFinalizeInColor();
  }
}
