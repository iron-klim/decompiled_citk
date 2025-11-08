using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.Utils;

public static class VariablesInfluenceUtils
{
  public static void TickVariablesInfluence(GameState gameState)
  {
    VariablesInfluenceUtils.SetInfluenceFromDifficulties(gameState);
    if (gameState.date.Month == 6 || gameState.date.Month == 12)
      VariablesInfluenceUtils.SetInfluenceOnPopulation(gameState);
    VariablesInfluenceUtils.SetInfluenceFromPopulation(gameState);
    VariablesInfluenceUtils.SetPolitPower(gameState);
    VariablesInfluenceUtils.SetInteralInfluences(gameState);
  }

  public static string GetInfluenceToText(string tag, int change, bool viceversa = false)
  {
    return $"<color={(viceversa ? (change >= 0 ? "red" : "blue") : (change >= 0 ? "blue" : "red"))}>{LanguageManager.inst["statistic_values_names", tag]}: {(change >= 0 ? (object) "+" : (object) (string) null)}{change}</color=>";
  }

  public static void ChangeTooRadicalValuesOfDiplomacyVariable(GameState gameState)
  {
    float num1 = 40f;
    float num2 = 200f;
    float num3 = 200f;
    Country country = gameState.countries[gameState.playerCountry];
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (cou => cou.Value.activeInGame)))
    {
      if (CountryUtils.ShouldRelationsBeDisplayed(gameState, keyValuePair.Key))
      {
        Countries? puppetOf = keyValuePair.Value.puppetOf;
        Countries playerCountry1 = gameState.playerCountry;
        if (puppetOf.GetValueOrDefault() == playerCountry1 & puppetOf.HasValue && keyValuePair.Value.puppetType < Country.PuppetType.PuppetOtherState)
        {
          num1 = 200f;
        }
        else
        {
          puppetOf = keyValuePair.Value.puppetOf;
          Countries playerCountry2 = gameState.playerCountry;
          if (!(puppetOf.GetValueOrDefault() == playerCountry2 & puppetOf.HasValue) && (keyValuePair.Value.puppetType == Country.PuppetType.PuppetOtherState || keyValuePair.Value.puppetType == Country.PuppetType.Occupied))
          {
            num1 = 20f;
          }
          else
          {
            puppetOf = keyValuePair.Value.puppetOf;
            Countries playerCountry3 = gameState.playerCountry;
            if (puppetOf.GetValueOrDefault() == playerCountry3 & puppetOf.HasValue && (keyValuePair.Value.puppetType == Country.PuppetType.PuppetOtherState || keyValuePair.Value.puppetType == Country.PuppetType.Occupied))
              num1 = 60f;
          }
        }
        keyValuePair.Value.RelationshipWithPlayer -= (keyValuePair.Value.RelationshipWithPlayer - 50f) / num1;
      }
      if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, keyValuePair.Key))
        keyValuePair.Value.LiberalizationVector -= (keyValuePair.Value.LiberalizationVector - 50f) / num3;
      else
        keyValuePair.Value.ForeignPolicyVector -= (keyValuePair.Value.ForeignPolicyVector - 50f) / num2;
    }
  }

  public static void SetIPIInfluences(GameState gameState)
  {
    float ipi = StatisticUtils.GetIPI(gameState);
    gameState.AgroEffectiveness -= ipi / 2f;
    gameState.ArmyIndustryEffectiveness -= ipi * 0.99f;
    gameState.HeavyIndustryEffectiveness -= ipi * 2.1f;
    gameState.ServicesEffectiveness += ipi / 10f;
    gameState.LightIndustryEffectiveness -= ipi / 2f;
    gameState.LiberalizationLevel += ipi / 10f;
    gameState.Ecology -= ipi * 1.5f;
    gameState.ForgeryLevel += ipi / 10f;
  }

  public static void SetCorruptionInfluences(GameState gameState)
  {
    gameState.ServicesEffectiveness += (float) ((100.0 - (double) gameState.CorruptionLevel) / 100.0);
    gameState.EducationAccess -= gameState.CorruptionLevel / 20f;
    gameState.HealthCareAccess -= gameState.CorruptionLevel / 30f;
    gameState.CompetitivenessLevel -= gameState.CorruptionLevel / 20f;
    gameState.FreedomLevel += (float) ((50.0 - (double) gameState.CorruptionLevel) / 5.0);
  }

  public static void SetIndustryInfluences(GameState gameState)
  {
    VariablesInfluenceUtils.SetInfluenceFromReserve(gameState);
    VariablesInfluenceUtils.SetRelFromLoan(gameState);
    if (DoctrineUtils.IsPlannedEconomy(gameState))
      VariablesInfluenceUtils.SetInfluenceFromPlannedEconomy(gameState);
    else
      VariablesInfluenceUtils.SetInfluenceFromMarketEconomy(gameState);
    if (!DoctrineUtils.IsPlannedEconomy(gameState))
    {
      gameState.HeavyIndustryEffectiveness -= (float) (gameState.refinancingRate - 15) / 5f;
      gameState.LightIndustryEffectiveness -= (float) (gameState.refinancingRate - 10) / 5f;
      gameState.ArmyIndustryEffectiveness -= (float) (gameState.refinancingRate - 20) / 5f;
      gameState.AgroEffectiveness -= (float) (gameState.refinancingRate - 15) / 5f;
      gameState.ServicesEffectiveness -= (float) (gameState.refinancingRate - 10) / 5f;
      gameState.SelfFulfillment -= (float) (gameState.refinancingRate - 15) / 5f;
      gameState.LuxuryGoodsLevel -= (float) (gameState.refinancingRate - 15) / 5f;
      gameState.PoliticalPower -= (float) (gameState.refinancingRate - 15) / 5f;
      gameState.EmploymentLevel -= (float) (gameState.refinancingRate - 15) / 5f;
      gameState.countries[Countries.USA].RelationshipWithPlayer -= (float) (gameState.refinancingRate - 15) / 5f;
      gameState.countries[Countries.France].RelationshipWithPlayer -= (float) (gameState.refinancingRate - 15) / 5f;
    }
    gameState.AgroEffectiveness -= (double) gameState.CompetitivenessLevel < 60.0 ? (float) ((60.0 - (double) gameState.CompetitivenessLevel) / 25.0) : 0.0f;
    gameState.LightIndustryEffectiveness += (float) (((double) gameState.CompetitivenessLevel - 30.0) / 20.0);
    float num = gameState.Export - 20f;
    gameState.Export -= (float) ((100.0 - (double) gameState.CompetitivenessLevel) * (1.0 + ((double) num < 0.0 ? 0.0 : (double) num) / 1000.0) / 10.0);
    gameState.CompetitivenessLevel += gameState.ServicesEffectiveness / 50f;
    gameState.EmploymentLevel += (float) (((double) gameState.ServicesEffectiveness - 30.0) / 15.0);
    gameState.SelfFulfillment += (float) (((double) gameState.ServicesEffectiveness - 50.0) / 10.0);
    gameState.FirstNeedsGoods += (float) (((double) gameState.ServicesEffectiveness - 60.0) / 15.0);
    gameState.FirstNeedsGoods += (float) (((double) gameState.AgroEffectiveness - 60.0) / 15.0);
    gameState.FirstNeedsGoods += (float) (((double) gameState.CompetitivenessLevel - 60.0) / 15.0);
    gameState.LuxuryGoodsLevel -= (double) gameState.AgroEffectiveness < 30.0 ? (float) ((30.0 - (double) gameState.AgroEffectiveness) / 8.0) : 0.0f;
    gameState.EmploymentLevel += (float) (((double) gameState.AgroEffectiveness - 30.0) / 15.0);
    gameState.SelfFulfillment -= (double) gameState.AgroEffectiveness < 40.0 ? (float) ((40.0 - (double) gameState.AgroEffectiveness) / 5.0) : 0.0f;
    gameState.Export += (float) (((double) gameState.AgroEffectiveness - 25.0) / 10.0);
    gameState.ServicesEffectiveness += gameState.CompetitivenessLevel / 80f;
    gameState.LuxuryGoodsLevel += gameState.ServicesEffectiveness / 15f;
    gameState.LuxuryGoodsLevel += gameState.CompetitivenessLevel / 20f;
    gameState.AgroEffectiveness += gameState.ServicesEffectiveness / 25f;
    gameState.countries[Countries.USA].RelationshipWithPlayer -= (double) gameState.Export >= 70.0 ? (float) (((double) gameState.Export - 60.0) / 10.0) : 0.0f;
    gameState.LightIndustryEffectiveness += (float) (((double) gameState.HeavyIndustryEffectiveness - 30.0) / 10.0);
    gameState.ArmyIndustryEffectiveness += (float) (((double) gameState.HeavyIndustryEffectiveness - 50.0) / 12.0);
    gameState.AgroEffectiveness += (float) (((double) gameState.HeavyIndustryEffectiveness - 90.0) / 15.0);
    gameState.EmploymentLevel += (float) (((double) gameState.HeavyIndustryEffectiveness - 50.0) / 15.0);
    gameState.SelfFulfillment -= (double) gameState.HeavyIndustryEffectiveness < 40.0 ? (float) ((40.0 - (double) gameState.HeavyIndustryEffectiveness) / 5.0) : 0.0f;
    gameState.HousingLevel -= (float) ((40.0 - (double) gameState.HeavyIndustryEffectiveness) / 10.0);
    gameState.Export += (float) (((double) gameState.HeavyIndustryEffectiveness - 35.0) / 10.0);
    gameState.FirstNeedsGoods += (float) (((double) gameState.LightIndustryEffectiveness - 60.0) / 15.0);
    gameState.EmploymentLevel += (float) (((double) gameState.LightIndustryEffectiveness - 50.0) / 15.0);
    gameState.SelfFulfillment -= (double) gameState.LightIndustryEffectiveness < 40.0 ? (float) ((40.0 - (double) gameState.LightIndustryEffectiveness) / 5.0) : 0.0f;
    gameState.Export += (float) (((double) gameState.LightIndustryEffectiveness - 30.0) / 10.0);
    gameState.ServicesEffectiveness += gameState.LightIndustryEffectiveness / 60f;
    gameState.LuxuryGoodsLevel += gameState.LightIndustryEffectiveness / 15f;
    gameState.HousingLevel += (float) (((double) gameState.LightIndustryEffectiveness - 40.0) / 50.0);
    gameState.Combatability += (float) (((double) gameState.ArmyIndustryEffectiveness - 50.0) / 12.0);
    gameState.WarheadsQuantity += (float) (((double) gameState.ArmyIndustryEffectiveness - 50.0) / 50.0);
    gameState.EmploymentLevel += (float) (((double) gameState.ArmyIndustryEffectiveness - 50.0) / 15.0);
    gameState.SelfFulfillment -= (double) gameState.ArmyIndustryEffectiveness < 40.0 ? (float) ((40.0 - (double) gameState.AgroEffectiveness) / 10.0) : 0.0f;
    gameState.Export += (float) (((double) gameState.ArmyIndustryEffectiveness - 25.0) / 20.0);
    gameState.MilitaryStaffLoyalty += (float) (((double) gameState.ArmyIndustryEffectiveness - 80.0) / 12.0);
    gameState.Ecology -= gameState.LightIndustryEffectiveness / 40f;
    gameState.Ecology -= gameState.ArmyIndustryEffectiveness / 25f;
    gameState.Ecology -= gameState.ServicesEffectiveness / 75f;
    gameState.Ecology -= gameState.HeavyIndustryEffectiveness / 25f;
  }

  public static void SetBoundariesInfluences(GameState gameState)
  {
    gameState.WarheadsQuantity *= 0.985f;
    gameState.EmploymentLevel -= (double) gameState.EmploymentLevel > 0.0 ? VariablesInfluenceUtils.CalculateFunction(gameState.EmploymentLevel, 0.0f, gameState.EmploymentLevel / 7f) * (!DoctrineUtils.IsPlannedEconomy(gameState) ? 1.5f : 1f) : 0.0f;
    gameState.FirstNeedsGoods -= (float) (((double) gameState.FirstNeedsGoods > 89.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.FirstNeedsGoods, 89f, (float) ((int) ((double) gameState.FirstNeedsGoods - 85.0) / 5) / 5f) : 0.0) + ((double) gameState.FirstNeedsGoods > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.FirstNeedsGoods, 0.0f, gameState.FirstNeedsGoods / 12f) : 0.0));
    gameState.EducationAccess -= (double) gameState.EducationAccess > 0.0 ? VariablesInfluenceUtils.CalculateFunction(gameState.EducationAccess, 0.0f, gameState.EducationAccess / 5.1f) : 0.0f;
    gameState.HealthCareAccess -= (float) (((double) gameState.HealthCareAccess > 54.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.HealthCareAccess, 54f, (float) ((int) ((double) gameState.HealthCareAccess - 50.0) / 5) / 5f) : 0.0) + ((double) gameState.HealthCareAccess > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.HealthCareAccess, 0.0f, gameState.HealthCareAccess / 6.4f) : 0.0));
    gameState.CorruptionLevel += (float) (((double) gameState.CorruptionLevel < 6.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.CorruptionLevel, 6f, (float) ((int) (10.0 - (double) gameState.CorruptionLevel) / 5) / 5f, true) : 0.0) + ((double) gameState.CorruptionLevel < 100.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.CorruptionLevel, 100f, (float) ((100.0 - (double) gameState.CorruptionLevel) / 4.900000095367432), true) : 0.0));
    gameState.ForgeryLevel += (float) (((double) gameState.ForgeryLevel < 36.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.ForgeryLevel, 36f, (float) ((int) (40.0 - (double) gameState.ForgeryLevel) / 5) / 3.5f, true) : 0.0) + ((double) gameState.ForgeryLevel < 100.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.ForgeryLevel, 100f, (float) ((100.0 - (double) gameState.ForgeryLevel) / 13.0), true) : 0.0));
    gameState.ServicesEffectiveness -= (float) (((double) gameState.ServicesEffectiveness > 39.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.ServicesEffectiveness, 39f, (float) ((int) ((double) gameState.ServicesEffectiveness - 35.0) / 5) / 1f) : 0.0) + ((double) gameState.ServicesEffectiveness > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.ServicesEffectiveness, 0.0f, gameState.ServicesEffectiveness / 9f) : 0.0));
    gameState.AgroEffectiveness -= (float) (((double) gameState.AgroEffectiveness > 59.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.AgroEffectiveness, 59f, (float) ((int) ((double) gameState.AgroEffectiveness - 55.0) / 5) / 5f) : 0.0) + ((double) gameState.AgroEffectiveness > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.AgroEffectiveness, 0.0f, gameState.AgroEffectiveness / 25f) : 0.0));
    gameState.ArmyIndustryEffectiveness -= (double) gameState.ArmyIndustryEffectiveness > 79.0 ? VariablesInfluenceUtils.CalculateFunction(gameState.ArmyIndustryEffectiveness, 79f, (float) ((int) ((double) gameState.ArmyIndustryEffectiveness - 75.0) / 5) / 5f) : 0.0f;
    gameState.LightIndustryEffectiveness -= (float) (((double) gameState.LightIndustryEffectiveness > 74.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.LightIndustryEffectiveness, 74f, (float) ((int) ((double) gameState.LightIndustryEffectiveness - 70.0) / 5) / 3f) : 0.0) + ((double) gameState.LightIndustryEffectiveness > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.LightIndustryEffectiveness, 0.0f, gameState.LightIndustryEffectiveness / 85f) : 0.0));
    gameState.HeavyIndustryEffectiveness -= (float) (((double) gameState.HeavyIndustryEffectiveness > 79.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.HeavyIndustryEffectiveness, 79f, (float) ((int) ((double) gameState.HeavyIndustryEffectiveness - 75.0) / 5) / 5f) : 0.0) + ((double) gameState.HeavyIndustryEffectiveness > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.HeavyIndustryEffectiveness, 0.0f, gameState.HeavyIndustryEffectiveness / 7.8f) : 0.0));
    gameState.Export -= (double) gameState.Export > 0.0 ? VariablesInfluenceUtils.CalculateFunction(gameState.Export, 0.0f, gameState.Export / 4.5f) : 0.0f;
    gameState.HousingLevel -= (float) (((double) gameState.HousingLevel > 79.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.HousingLevel, 79f, (float) ((int) ((double) gameState.HousingLevel - 75.0) / 5) / 5f) : 0.0) + ((double) gameState.HousingLevel > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.HousingLevel, 0.0f, gameState.HousingLevel / 8f) : 0.0));
    gameState.LuxuryGoodsLevel -= (float) (((double) gameState.LuxuryGoodsLevel > 49.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.LuxuryGoodsLevel, 49f, (float) ((int) ((double) gameState.LuxuryGoodsLevel - 45.0) / 5) / 5f) : 0.0) + ((double) gameState.LuxuryGoodsLevel > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.LuxuryGoodsLevel, 0.0f, gameState.LuxuryGoodsLevel / 3.5f) : 0.0));
    gameState.CompetitivenessLevel += (float) ((100.0 - (double) gameState.CompetitivenessLevel) / 25.0 + ((double) gameState.CompetitivenessLevel > 34.0 ? -(double) VariablesInfluenceUtils.CalculateFunction(gameState.CompetitivenessLevel, 34f, gameState.CompetitivenessLevel / 5f) : 0.0));
    gameState.ArmyQuantityLevel -= (float) (((double) gameState.ArmyQuantityLevel > 84.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.ArmyQuantityLevel, 84f, (float) ((int) ((double) gameState.ArmyQuantityLevel - 80.0) / 5) / 5f) : 0.0) + ((double) gameState.ArmyQuantityLevel > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.ArmyQuantityLevel, 0.0f, gameState.ArmyQuantityLevel / 32f) : 0.0));
    float num = (float) (1.0 - (double) ((IEnumerable<TechnologyStatus>) gameState.technologies[ScienceTree.Military]).Count<TechnologyStatus>((Func<TechnologyStatus, bool>) (t => t.state == TechnologyStatus.TechnologyState.Completed)) / 10.0);
    gameState.Combatability -= VariablesInfluenceUtils.CalculateFunction(gameState.Combatability, 0.0f, gameState.Combatability / 2.45f) * num;
    gameState.HealthCare -= (float) (((double) gameState.HealthCare > 44.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.HealthCare, 44f, (float) ((int) ((double) gameState.HealthCare - 40.0) / 5) / 5f) : 0.0) + ((double) gameState.HealthCare > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.HealthCare, 0.0f, gameState.HealthCare / 16f) : 0.0));
    gameState.Education -= (float) (((double) gameState.Education > 90.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.Education, 90f, (float) ((int) ((double) gameState.Education - 85.0) / 5) / 5f) : 0.0) + ((double) gameState.Education > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.Education, 0.0f, gameState.Education / 10f) : 0.0));
    gameState.SpecialServices -= (float) (((double) gameState.SpecialServices > 79.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.SpecialServices, 79f, (float) ((int) ((double) gameState.SpecialServices - 75.0) / 5) / 5f) : 0.0) + ((double) gameState.SpecialServices > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.SpecialServices, 0.0f, gameState.SpecialServices / 30f) : 0.0));
    gameState.OrderLevel -= (float) (((double) gameState.OrderLevel > 89.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.OrderLevel, 89f, (float) ((int) ((double) gameState.OrderLevel - 85.0) / 5) / 5f) : 0.0) + ((double) gameState.OrderLevel > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.OrderLevel, 0.0f, gameState.OrderLevel / 8f) : 0.0));
    gameState.Ecology -= (float) ((100.0 - (double) gameState.Ecology) / -5.0 + ((double) gameState.Ecology > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.Ecology, 0.0f, gameState.Ecology / 20f) : 0.0));
    gameState.LiberalizationLevel += (double) gameState.LiberalizationLevel < 100.0 ? VariablesInfluenceUtils.CalculateFunction(gameState.LiberalizationLevel, 100f, (float) ((100.0 - (double) gameState.LiberalizationLevel) / 5.550000190734863), true) : 0.0f;
    gameState.FreedomLevel += (double) gameState.FreedomLevel < 100.0 ? VariablesInfluenceUtils.CalculateFunction(gameState.FreedomLevel, 100f, (float) ((100.0 - (double) gameState.FreedomLevel) * 1.2699999809265137), true) : 0.0f;
    gameState.SpiritualContentment -= (float) (((double) gameState.SpiritualContentment > 79.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.SpiritualContentment, 79f, (float) ((int) ((double) gameState.SpiritualContentment - 75.0) / 5) / 5f) : 0.0) + ((double) gameState.SpiritualContentment > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.SpiritualContentment, 0.0f, gameState.SpiritualContentment / 15f) : 0.0));
    gameState.UnityLevel -= (float) (((double) gameState.UnityLevel > 79.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.UnityLevel, 79f, (float) ((int) ((double) gameState.UnityLevel - 75.0) / 5) / 5f) : 0.0) + ((double) gameState.UnityLevel > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.UnityLevel, 0.0f, gameState.UnityLevel / 4.3f) : 0.0));
    gameState.ArmyLoyalty -= (float) (((double) gameState.ArmyLoyalty > 79.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.ArmyLoyalty, 79f, (float) ((int) ((double) gameState.ArmyLoyalty - 75.0) / 5) / 25f) : 0.0) + ((double) gameState.ArmyLoyalty > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.ArmyLoyalty, 0.0f, gameState.ArmyLoyalty / 2f) : 0.0));
    gameState.MilitaryStaffLoyalty -= (double) gameState.MilitaryStaffLoyalty > 79.0 ? VariablesInfluenceUtils.CalculateFunction(gameState.MilitaryStaffLoyalty, 79f, (float) ((int) ((double) gameState.MilitaryStaffLoyalty - 75.0) / 5) / 5f) : 0.0f;
    gameState.IntelligentsiaLoyalty -= (float) ((100.0 - (double) gameState.IntelligentsiaLoyalty) / -3.5 + ((double) gameState.IntelligentsiaLoyalty > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.IntelligentsiaLoyalty, 0.0f, gameState.IntelligentsiaLoyalty / 20f) : 0.0));
    gameState.SpecialServicesLoyalty -= (float) ((100.0 - (double) gameState.SpecialServicesLoyalty) / -2.5999999046325684 + ((double) gameState.SpecialServicesLoyalty > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.SpecialServicesLoyalty, 0.0f, gameState.SpecialServicesLoyalty / 20f) : 0.0));
    gameState.SelfFulfillment -= (float) (((double) gameState.SelfFulfillment > 89.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.SelfFulfillment, 89f, (float) ((int) ((double) gameState.SelfFulfillment - 85.0) / 5) / 5f) : 0.0) + ((double) gameState.SelfFulfillment > 0.0 ? (double) VariablesInfluenceUtils.CalculateFunction(gameState.SelfFulfillment, 0.0f, gameState.SelfFulfillment / 4.6f) : 0.0));
    gameState.RadicalsPower += (double) gameState.RadicalsPower < 100.0 ? VariablesInfluenceUtils.CalculateFunction(gameState.RadicalsPower, 100f, (float) ((100.0 - (double) gameState.RadicalsPower) / 9.100000381469727), true) : 0.0f;
    gameState.PoliticalPower -= gameState.PoliticalPower / 5f;
    float marketrSharePercent = VariablesInfluenceUtils.GetWorldMarketrSharePercent(gameState);
    if ((double) gameState.Export <= (double) marketrSharePercent)
      return;
    gameState.Export = marketrSharePercent;
  }

  public static float GetWorldMarketrSharePercent(GameState gameState)
  {
    return (float) ((double) gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!c.Value.activeInGame)
        return false;
      if (c.Value.trade || CountryUtils.IsCountryInFriendlyEconomicAlliance(gameState, c.Value))
        return true;
      Countries? puppetOf = c.Value.puppetOf;
      Countries playerCountry = gameState.playerCountry;
      return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue;
    })).Sum<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, int>) (c => CountryUtils.GetTradeValue(gameState, c.Key))) / (double) gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame)).Sum<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, int>) (c => CountryUtils.GetTradeValue(gameState, c.Key))) * 100.0);
  }

  public static void SetOnQoLInfluence(GameState gameState)
  {
    CountryUtils.AddLoyaltyToRepublicsOfPlayer(gameState, (double) gameState.IntelligentsiaLoyalty < 50.0 ? (float) ((50.0 - (double) gameState.IntelligentsiaLoyalty) / -20.0) : ((double) gameState.IntelligentsiaLoyalty > 90.0 ? 0.5f : 0.0f));
    CountryUtils.AddLoyaltyToRepublicsOfPlayer(gameState, (double) gameState.UnityLevel < 70.0 ? (float) (((double) gameState.UnityLevel - 70.0) / 5.0) : ((double) gameState.UnityLevel > 80.0 ? (float) (((double) gameState.UnityLevel - 80.0) / 10.0) : 0.0f));
    CountryUtils.AddLoyaltyToRepublicsOfPlayer(gameState, (double) gameState.SelfFulfillment < 30.0 ? (float) (((double) gameState.SelfFulfillment - 30.0) / 10.0) : ((double) gameState.SelfFulfillment > 90.0 ? (float) (((double) gameState.SelfFulfillment - 90.0) / 10.0) : 0.0f));
    CountryUtils.AddLoyaltyToRepublicsOfPlayer(gameState, (double) gameState.EducationAccess < 50.0 ? (float) ((50.0 - (double) gameState.EducationAccess) / 20.0) : ((double) gameState.EducationAccess > 90.0 ? (float) ((90.0 - (double) gameState.EducationAccess) / 20.0) : 0.0f));
    CountryUtils.AddLoyaltyToRepublicsOfPlayer(gameState, (double) gameState.LiberalizationLevel < 40.0 ? (float) ((40.0 - (double) gameState.LiberalizationLevel) / 20.0) : ((double) gameState.LiberalizationLevel > 80.0 ? (float) ((80.0 - (double) gameState.LiberalizationLevel) / 20.0) : 0.0f));
    if ((double) gameState.LiberalizationLevel > 80.0)
      CountryUtils.AddLoyaltyToRepublicsOfPlayer(gameState, (double) gameState.FreedomLevel < 40.0 ? (float) (((double) gameState.FreedomLevel - 40.0) / 10.0) : ((double) gameState.FreedomLevel > 70.0 ? (float) (((double) gameState.FreedomLevel - 70.0) / 10.0) : 0.0f));
    CountryUtils.AddLoyaltyToRepublicsOfPlayer(gameState, (double) gameState.OrderLevel < 50.0 ? (float) (((double) gameState.OrderLevel - 50.0) / 20.0) : ((double) gameState.OrderLevel > 90.0 ? (float) (((double) gameState.OrderLevel - 90.0) / 10.0) : 0.0f));
    CountryUtils.AddLoyaltyToRepublicsOfPlayer(gameState, (double) gameState.LuxuryGoodsLevel < 50.0 ? (float) (((double) gameState.LuxuryGoodsLevel - 50.0) / 20.0) : ((double) gameState.LuxuryGoodsLevel > 90.0 ? (float) (((double) gameState.LuxuryGoodsLevel - 90.0) / 20.0) : 0.0f));
    CountryUtils.AddLoyaltyToRepublicsOfPlayer(gameState, (double) gameState.HealthCareAccess < 40.0 ? (float) ((40.0 - (double) gameState.HealthCareAccess) / 20.0) : ((double) gameState.HealthCareAccess > 90.0 ? (float) (((double) gameState.HealthCareAccess - 90.0) / 10.0) : 0.0f));
    CountryUtils.AddLoyaltyToRepublicsOfPlayer(gameState, (double) gameState.EmploymentLevel < 40.0 ? (float) (((double) gameState.EmploymentLevel - 40.0) / 10.0) : ((double) gameState.EmploymentLevel > 90.0 ? (float) (((double) gameState.EmploymentLevel - 90.0) / 20.0) : 0.0f));
    CountryUtils.AddLoyaltyToRepublicsOfPlayer(gameState, (double) gameState.HousingLevel < 60.0 ? (float) (((double) gameState.HousingLevel - 60.0) / 20.0) : ((double) gameState.HousingLevel > 90.0 ? (float) (((double) gameState.HousingLevel - 90.0) / 20.0) : 0.0f));
    CountryUtils.AddLoyaltyToRepublicsOfPlayer(gameState, (double) gameState.FirstNeedsGoods < 80.0 ? (float) (((double) gameState.FirstNeedsGoods - 80.0) / 20.0) : 0.0f);
    CountryUtils.AddLoyaltyToRepublicsOfPlayer(gameState, (double) gameState.HealthCare < 40.0 ? (float) ((40.0 - (double) gameState.HealthCare) / 10.0) : 0.0f);
    gameState.ServicesEffectiveness -= gameState.SelfFulfillment / 100f;
    gameState.ServicesEffectiveness += gameState.SelfFulfillment / 80f;
    gameState.SelfFulfillment += (float) (((double) gameState.HealthCareAccess - 25.0) / 50.0);
    gameState.SelfFulfillment += (float) (((double) gameState.HealthCare - 20.0) / 50.0);
    gameState.SelfFulfillment += (float) (((double) gameState.EducationAccess - 15.0) / 50.0);
    gameState.SelfFulfillment += (float) (((double) gameState.Education - 15.0) / 50.0);
    gameState.RadicalsPower += (float) ((70.0 - (double) gameState.SelfFulfillment) / 50.0);
    gameState.UnityLevel += gameState.SelfFulfillment / 50f;
    gameState.FreedomLevel += (float) (((double) gameState.SelfFulfillment - 50.0) / 5.0);
    gameState.RadicalsPower += (float) (((double) gameState.EducationAccess - 50.0) / 50.0);
    gameState.Education += (double) gameState.EducationAccess > 70.0 ? (float) (((double) gameState.EducationAccess - 70.0) / 5.0) : 0.0f;
    gameState.UnityLevel -= (double) gameState.EducationAccess > 70.0 ? (float) (((double) gameState.EducationAccess - 70.0) / 10.0) : 0.0f;
    gameState.RadicalsPower += (float) ((70.0 - (double) gameState.LuxuryGoodsLevel) / 50.0);
    gameState.SelfFulfillment -= (float) ((70.0 - (double) gameState.LuxuryGoodsLevel) / 10.0);
    gameState.IntelligentsiaLoyalty += (float) (((double) gameState.LuxuryGoodsLevel - 70.0) / 25.0);
    gameState.HealthCareAccess += (float) (((double) gameState.SelfFulfillment - 50.0) / 100.0);
    gameState.RadicalsPower += (float) ((70.0 - (double) gameState.HealthCareAccess) / 50.0);
    gameState.SelfFulfillment -= (float) ((90.0 - (double) gameState.EmploymentLevel) / 10.0);
    gameState.RadicalsPower += (float) ((100.0 - (double) gameState.EmploymentLevel) / 50.0);
    gameState.HousingLevel += (float) (((double) gameState.SelfFulfillment - 40.0) / 50.0);
    gameState.RadicalsPower += (float) ((100.0 - (double) gameState.HousingLevel) / 50.0);
    gameState.SelfFulfillment += (float) (((double) gameState.HousingLevel - 90.0) / 10.0);
    gameState.UnityLevel += (float) (((double) gameState.HousingLevel - 90.0) / 10.0);
    gameState.RadicalsPower += (float) ((100.0 - (double) gameState.FirstNeedsGoods) / 25.0);
    gameState.SelfFulfillment += (float) (((double) gameState.FirstNeedsGoods - 90.0) / 10.0);
    gameState.AgroEffectiveness += (float) (((double) gameState.Ecology - 60.0) / 15.0);
    gameState.HealthCareAccess += (float) (((double) gameState.Ecology - 70.0) / 10.0);
    gameState.IntelligentsiaLoyalty += (float) (((double) gameState.Ecology - 50.0) / 25.0);
    gameState.ArmyQuantityLevel -= (double) gameState.HealthCare < 30.0 ? (float) ((30.0 - (double) gameState.HealthCare) / 10.0) : 0.0f;
    gameState.RadicalsPower -= (float) (((double) gameState.HealthCare - 60.0) / 50.0);
    gameState.ArmyLoyalty += gameState.SelfFulfillment / 100f;
    gameState.ArmyLoyalty += gameState.FirstNeedsGoods / 100f;
  }

  public static void SetSilovikiInfluence(GameState gameState)
  {
    gameState.PoliticalPower += (float) (int) ((double) gameState.SpecialServicesLoyalty / 25.0);
    gameState.PoliticalPower += (float) (int) ((double) gameState.MilitaryStaffLoyalty / 25.0);
    gameState.PoliticalPower += (float) (int) ((double) gameState.SpecialServices / 25.0);
    gameState.PoliticalPower += (float) (int) ((double) gameState.Combatability / 25.0);
    gameState.MilitaryStaffLoyalty -= (float) ((70.0 - (double) gameState.WarheadsQuantity) / 15.0);
    gameState.countries[Countries.USA].RelationshipWithPlayer += (float) ((50.0 - (double) gameState.WarheadsQuantity) / 15.0);
    gameState.Combatability += gameState.ArmyQuantityLevel / 25f;
    gameState.Combatability += (float) (((double) gameState.ArmyLoyalty - 75.0) / 100.0);
    gameState.ArmyLoyalty += (float) ((50.0 - (double) gameState.ArmyQuantityLevel) / 25.0);
    gameState.MilitaryStaffLoyalty += (double) gameState.ArmyQuantityLevel > 80.0 ? (float) (((double) gameState.ArmyQuantityLevel - 80.0) / 10.0) : 0.0f;
    gameState.ForgeryLevel -= gameState.SpecialServices / 100f;
    gameState.ForgeryLevel -= gameState.SpecialServicesLoyalty / 100f;
    gameState.SelfFulfillment += (float) (((double) gameState.OrderLevel - 50.0) / 50.0);
    gameState.RadicalsPower += (float) ((50.0 - (double) gameState.OrderLevel) / 50.0);
    gameState.LiberalizationLevel -= (double) gameState.OrderLevel > 70.0 ? (float) (((double) gameState.OrderLevel - 70.0) / 10.0) : 0.0f;
    gameState.ArmyLoyalty += gameState.SpecialServicesLoyalty / 100f;
    gameState.SpecialServices += (float) (((double) gameState.OrderLevel - 50.0) / 100.0);
    gameState.SpecialServicesLoyalty -= (float) ((70.0 - (double) gameState.SpecialServices) / 25.0);
    gameState.IntelligentsiaLoyalty += (float) (((double) gameState.SpecialServices - 50.0) / 50.0);
    gameState.LiberalizationLevel -= (float) (((double) gameState.SpecialServices - 50.0) / 10.0);
    gameState.RadicalsPower += (float) ((50.0 - (double) gameState.SpecialServices) / 50.0);
    gameState.OrderLevel += (float) (((double) gameState.SpecialServicesLoyalty - 50.0) / 25.0);
    gameState.SpecialServices -= (double) gameState.SpecialServicesLoyalty < 50.0 ? (float) ((50.0 - (double) gameState.SpecialServicesLoyalty) / 10.0) : 0.0f;
    gameState.MilitaryStaffLoyalty -= (double) gameState.SpecialServicesLoyalty < 50.0 ? (float) ((50.0 - (double) gameState.SpecialServicesLoyalty) / 10.0) : 0.0f;
    gameState.LiberalizationLevel -= (double) gameState.SpecialServicesLoyalty > 70.0 ? (float) (((double) gameState.SpecialServicesLoyalty - 70.0) / 10.0) : 0.0f;
    gameState.UnityLevel -= (double) gameState.MilitaryStaffLoyalty < 40.0 ? (float) ((40.0 - (double) gameState.MilitaryStaffLoyalty) / 10.0) : 0.0f;
    gameState.Combatability -= (double) gameState.MilitaryStaffLoyalty < 50.0 ? (float) ((50.0 - (double) gameState.MilitaryStaffLoyalty) / 10.0) : 0.0f;
    gameState.RadicalsPower += (double) gameState.MilitaryStaffLoyalty < 50.0 ? (float) ((50.0 - (double) gameState.MilitaryStaffLoyalty) / 50.0) : 0.0f;
    gameState.Combatability -= (double) gameState.ArmyLoyalty < 50.0 ? (float) ((50.0 - (double) gameState.ArmyLoyalty) / 10.0) : 0.0f;
    gameState.UnityLevel += (float) (((double) gameState.ArmyLoyalty - 50.0) / 10.0);
    gameState.RadicalsPower += (double) gameState.ArmyLoyalty < 50.0 ? (float) ((50.0 - (double) gameState.ArmyLoyalty) / 50.0) : 0.0f;
    gameState.ArmyQuantityLevel += (double) gameState.ArmyLoyalty > 80.0 ? (float) (((double) gameState.ArmyLoyalty - 80.0) / 10.0) : 0.0f;
    gameState.CorruptionLevel -= gameState.SpecialServicesLoyalty / 10f;
    gameState.CorruptionLevel -= gameState.SpecialServices / 10f;
    gameState.CorruptionLevel -= gameState.OrderLevel / 10f;
  }

  public static void SetInteralInfluences(GameState gameState)
  {
    gameState.SpecialServices += (float) ((50.0 - (double) gameState.FreedomLevel) / 25.0);
    gameState.Combatability += (double) gameState.UnityLevel < 70.0 ? (float) (((double) gameState.UnityLevel - 70.0) / 20.0) : (float) (((double) gameState.UnityLevel - 75.0) / 100.0);
    gameState.ForgeryLevel -= (double) gameState.LiberalizationLevel > 70.0 ? (float) (((double) gameState.LiberalizationLevel - 70.0) / 5.0) : ((double) gameState.LiberalizationLevel > 50.0 ? (float) (((double) gameState.LiberalizationLevel - 50.0) / 10.0) : gameState.LiberalizationLevel / 100f);
    gameState.ForgeryLevel -= (double) gameState.FreedomLevel > 70.0 ? (float) (((double) gameState.FreedomLevel - 70.0) / 5.0) : ((double) gameState.FreedomLevel > 50.0 ? (float) (((double) gameState.FreedomLevel - 50.0) / 10.0) : gameState.FreedomLevel / 100f);
    CountryUtils.AddLoyaltyToRepublicsOfPlayer(gameState, (float) (((double) gameState.ForgeryLevel - 50.0) / 20.0));
    gameState.CorruptionLevel += (double) gameState.ForgeryLevel >= 80.0 ? (float) (((double) gameState.ForgeryLevel - 80.0) / 15.0) : 0.0f;
    gameState.ArmyIndustryEffectiveness -= gameState.RadicalsPower / 50f;
    gameState.ArmyIndustryEffectiveness -= (float) (gameState.Defcon - 1) / 5f;
    gameState.ServicesEffectiveness += gameState.FreedomLevel / 100f;
    gameState.RadicalsPower -= (float) (((double) gameState.IntelligentsiaLoyalty - 50.0) / 50.0);
    gameState.LiberalizationLevel -= (float) (((double) gameState.IntelligentsiaLoyalty - 50.0) / 25.0);
    gameState.UnityLevel += (float) (((double) gameState.IntelligentsiaLoyalty - 80.0) / 100.0);
    gameState.RadicalsPower -= (double) gameState.UnityLevel < 70.0 ? (float) (((double) gameState.UnityLevel - 70.0) / 20.0) : (float) (((double) gameState.UnityLevel - 50.0) / 50.0);
    gameState.PoliticalPower += (float) (int) (((double) gameState.IntelligentsiaLoyalty - 50.0) / 10.0);
    gameState.EducationAccess -= (float) CountryUtils.GetNumberOfRepublicsOfPlayer(gameState) / 5f;
    gameState.CorruptionLevel -= (double) gameState.LiberalizationLevel > 60.0 ? (float) (((double) gameState.LiberalizationLevel - 50.0) / 5.0) : ((double) gameState.LiberalizationLevel > 40.0 ? (float) (((double) gameState.LiberalizationLevel - 40.0) / 10.0) : 0.0f);
    gameState.RadicalsPower -= gameState.LiberalizationLevel / 75f;
    gameState.SpecialServices -= (double) gameState.LiberalizationLevel > 60.0 ? (float) (((double) gameState.LiberalizationLevel - 60.0) / 10.0) : 0.0f;
    gameState.FreedomLevel += (double) gameState.LiberalizationLevel > 60.0 ? (float) (((double) gameState.LiberalizationLevel - 60.0) / 25.0) : 0.0f;
    gameState.PoliticalPower -= (double) gameState.LiberalizationLevel > 60.0 ? (float) (int) (((double) gameState.LiberalizationLevel - 60.0) / 2.0) : 0.0f;
    gameState.UnityLevel -= (double) gameState.LiberalizationLevel > 90.0 ? (float) (((double) gameState.LiberalizationLevel - 80.0) / 5.0) : ((double) gameState.LiberalizationLevel > 70.0 ? (float) (((double) gameState.LiberalizationLevel - 70.0) / 10.0) : 0.0f);
    gameState.SelfFulfillment += gameState.FreedomLevel / 25f;
    gameState.LiberalizationLevel += (float) ((50.0 - (double) gameState.FreedomLevel) / 10.0);
    gameState.RadicalsPower -= gameState.FreedomLevel / 75f;
    gameState.UnityLevel -= (double) gameState.FreedomLevel > 80.0 ? (float) (((double) gameState.FreedomLevel - 80.0) / 10.0) : 0.0f;
    gameState.HealthCareAccess -= gameState.RadicalsPower / 100f;
    gameState.HealthCareAccess += gameState.LiberalizationLevel / 100f;
    gameState.LiberalizationLevel += (float) ((70.0 - (double) gameState.SpiritualContentment) / 50.0);
    gameState.IntelligentsiaLoyalty += (float) (((double) gameState.SpiritualContentment - 60.0) / 25.0);
    gameState.UnityLevel += (float) (((double) gameState.SpiritualContentment - 50.0) / 100.0);
    CountryUtils.AddLoyaltyToRepublicsOfPlayer(gameState, (double) gameState.SpiritualContentment > 90.0 ? (float) (((double) gameState.SpiritualContentment - 90.0) / 10.0) : 0.0f);
    gameState.Education += (float) (((double) gameState.IntelligentsiaLoyalty - 50.0) / 15.0);
    gameState.UnityLevel += (double) gameState.RadicalsPower < 25.0 ? (float) ((25.0 - (double) gameState.RadicalsPower) / 10.0) : 0.0f;
    gameState.ArmyLoyalty += (float) ((25.0 - (double) gameState.RadicalsPower) / 10.0);
    gameState.ArmyLoyalty += (double) gameState.UnityLevel < 70.0 ? (float) (((double) gameState.UnityLevel - 70.0) / 20.0) : gameState.UnityLevel / 50f;
    gameState.IntelligentsiaLoyalty += (float) ((30.0 - (double) gameState.RadicalsPower) / 25.0);
    gameState.OrderLevel -= gameState.RadicalsPower / 25f;
    gameState.ArmyQuantityLevel -= gameState.RadicalsPower / 50f;
    gameState.ArmyLoyalty -= gameState.RadicalsPower / 50f;
    gameState.SpecialServices += (float) (((double) gameState.IntelligentsiaLoyalty - 50.0) / 100.0);
    gameState.SpecialServices += (float) ((50.0 - (double) gameState.RadicalsPower) / 100.0);
    gameState.SpecialServices += (float) ((50.0 - (double) gameState.LiberalizationLevel) / 100.0);
    gameState.MilitaryStaffLoyalty -= gameState.LiberalizationLevel / 25f;
    gameState.MilitaryStaffLoyalty -= gameState.RadicalsPower / 100f;
    gameState.CorruptionLevel -= gameState.FreedomLevel / 10f;
    gameState.CorruptionLevel -= gameState.LiberalizationLevel / 10f;
    gameState.CorruptionLevel -= gameState.UnityLevel / 10f;
    gameState.CorruptionLevel -= gameState.Education / 10f;
    gameState.CorruptionLevel -= gameState.EducationAccess / 10f;
    gameState.CorruptionLevel -= gameState.IntelligentsiaLoyalty / 10f;
  }

  private static float GetDifferenceOfMinus(float current, float minus, float max, bool inverse = false)
  {
    float b = inverse ? max - current : current - max;
    return Mathf.Min(minus, b);
  }

  private static float CalculateCoef(float current, float k, float x, float max, bool invers = false)
  {
    float num = max / (1f + Mathf.Exp((float) (-(double) k * ((double) x - (double) current))));
    return invers ? num : max - num;
  }

  private static float CalculateFunction(float current, float a, float b, float k)
  {
    if ((double) current <= (double) k)
      return a * (current / k);
    float num = (float) (((double) b - (double) a) / (100.0 - (double) k));
    return a + num * (current - k);
  }

  private static float CalculateFunction(float current, float k, float b, bool invert = false)
  {
    if (invert)
    {
      current = 100f - current;
      k = 100f - k;
    }
    return VariablesInfluenceUtils.CalculateFunction(current, 0.0f, b, k);
  }

  private static float CalculateFunction(float current, float a, float k, float b, bool invert)
  {
    return VariablesInfluenceUtils.CalculateFunction(invert ? 100f - current : current, a, b, k);
  }

  public static void SetInfluenceFromPlannedEconomy(GameState gameState)
  {
    gameState.CorruptionLevel -= gameState.SpecialServices / 20f;
    gameState.CorruptionLevel += (float) ((30.0 - (double) gameState.CorruptionLevel) / 20.0);
    gameState.MilitaryStaffLoyalty -= (double) gameState.CorruptionLevel < 30.0 ? (float) ((30.0 - (double) gameState.CorruptionLevel) / 10.0) : 0.0f;
    gameState.SpecialServicesLoyalty -= (double) gameState.CorruptionLevel < 30.0 ? (float) ((30.0 - (double) gameState.CorruptionLevel) / 10.0) : 0.0f;
    gameState.SelfFulfillment -= (float) ((double) gameState.CorruptionLevel / 10.0 * 2.0);
    gameState.RadicalsPower += (float) (((double) gameState.CorruptionLevel - 30.0) / 50.0);
    gameState.PoliticalPower += (float) (int) ((double) gameState.CorruptionLevel / 50.0);
    gameState.HealthCareAccess -= gameState.CorruptionLevel / 10f;
    gameState.EducationAccess -= gameState.CorruptionLevel / 10f;
    gameState.ArmyLoyalty -= gameState.CorruptionLevel / 10f;
    gameState.SpecialServices -= gameState.CorruptionLevel / 10f;
    gameState.LiberalizationLevel += gameState.CorruptionLevel / 10f;
    gameState.LuxuryGoodsLevel -= gameState.CorruptionLevel / 10f;
    gameState.HousingLevel -= gameState.CorruptionLevel / 10f;
    gameState.ServicesEffectiveness = Mathf.Min(gameState.ServicesEffectiveness, 100f - gameState.ForgeryLevel);
    gameState.LightIndustryEffectiveness = Mathf.Min(gameState.LightIndustryEffectiveness, 100f - gameState.ForgeryLevel);
    gameState.HeavyIndustryEffectiveness = Mathf.Min(gameState.HeavyIndustryEffectiveness, (float) (100.0 - (double) gameState.ForgeryLevel / 2.0));
    gameState.ArmyIndustryEffectiveness = Mathf.Min(gameState.ArmyIndustryEffectiveness, (float) (100.0 - (double) gameState.ForgeryLevel / 2.0));
    gameState.AgroEffectiveness = Mathf.Min(gameState.AgroEffectiveness, 100f - gameState.ForgeryLevel);
  }

  public static void SetInfluenceFromMarketEconomy(GameState gameState)
  {
    gameState.CorruptionLevel += (float) ((50.0 - (double) gameState.CorruptionLevel) / 20.0);
    gameState.MilitaryStaffLoyalty -= (double) gameState.CorruptionLevel < 30.0 ? (float) ((30.0 - (double) gameState.CorruptionLevel) / 10.0) : 0.0f;
    gameState.SpecialServicesLoyalty -= (double) gameState.CorruptionLevel < 30.0 ? (float) ((30.0 - (double) gameState.CorruptionLevel) / 10.0) : 0.0f;
    gameState.SelfFulfillment -= (float) ((double) gameState.CorruptionLevel / 10.0 * 2.0);
    gameState.RadicalsPower += (float) (((double) gameState.CorruptionLevel - 50.0) / 25.0);
    gameState.PoliticalPower += (float) (int) ((double) gameState.CorruptionLevel / 25.0);
    gameState.HealthCare = Mathf.Min(gameState.ServicesEffectiveness, 100f - gameState.ForgeryLevel);
    gameState.Education = Mathf.Min(gameState.LightIndustryEffectiveness, 100f - gameState.ForgeryLevel);
    gameState.Ecology = Mathf.Min(gameState.HeavyIndustryEffectiveness, 100f - gameState.ForgeryLevel);
    gameState.HealthCareAccess = Mathf.Min(gameState.HealthCareAccess, 100f - gameState.ForgeryLevel);
    gameState.EducationAccess = Mathf.Min(gameState.EducationAccess, 100f - gameState.ForgeryLevel);
    gameState.OrderLevel = Mathf.Min(gameState.OrderLevel, 100f - gameState.ForgeryLevel);
    gameState.HousingLevel = Mathf.Min(gameState.HousingLevel, 100f - gameState.ForgeryLevel);
    gameState.EmploymentLevel = Mathf.Min(gameState.EmploymentLevel, 100f - gameState.ForgeryLevel);
  }

  public static void SetInfluenceOnPopulation(GameState gameState)
  {
    float num1 = (float) ((double) (4f + (float) (((double) gameState.UnityLevel - 70.0) / 10.0)) + ((double) gameState.SelfFulfillment > 70.0 ? ((double) gameState.SelfFulfillment - 70.0) / 10.0 : ((double) gameState.SelfFulfillment < 40.0 ? (40.0 - (double) gameState.SelfFulfillment) / 5.0 : 0.0)) + ((double) gameState.HealthCareAccess > 70.0 ? ((double) gameState.HealthCareAccess - 70.0) / 10.0 : ((double) gameState.HealthCareAccess < 50.0 ? ((double) gameState.HealthCareAccess - 50.0) / 5.0 : 0.0)) + ((double) gameState.HealthCare > 70.0 ? ((double) gameState.HealthCare - 70.0) / 10.0 : ((double) gameState.HealthCare < 50.0 ? ((double) gameState.HealthCare - 50.0) / 5.0 : 0.0)) - ((double) gameState.EducationAccess > 70.0 ? ((double) gameState.EducationAccess - 70.0) / 5.0 : ((double) gameState.EducationAccess < 40.0 ? ((double) gameState.EducationAccess - 40.0) / 10.0 : 0.0)) + ((double) gameState.HousingLevel > 70.0 ? ((double) gameState.HousingLevel - 70.0) / 10.0 : 0.0) + ((double) gameState.FirstNeedsGoods > 70.0 ? ((double) gameState.FirstNeedsGoods - 70.0) / 10.0 : 0.0) - ((double) gameState.Ecology < 50.0 ? (50.0 - (double) gameState.Ecology) / 5.0 : 0.0) + ((double) gameState.Ecology > 80.0 ? ((double) gameState.Ecology - 80.0) / 5.0 : 0.0)) + (float) ((50.0 - (double) gameState.LiberalizationLevel) / 10.0);
    if (gameState.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.TopRight && gameState.doctrines[DoctrineType.MigrationPolicy].number == 0 || gameState.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.Central)
    {
      float num2 = (double) StatisticUtils.GetIPI(gameState) * 10.0 <= (double) gameState.AmericanEconomyLevel ? num1 - 2f : num1 + 2f;
      float num3 = (double) StatisticUtils.GetHDI(gameState) <= (double) StatisticUtils.GetUsHDI(gameState) ? num2 - 2f : num2 + 2f;
      num1 = (double) ((IEnumerable<float>) new float[5]
      {
        50f,
        100f - gameState.RadicalsPower,
        CountryUtils.GetAverageLoyalty(gameState),
        gameState.SpiritualContentment,
        gameState.UnityLevel
      }).Average() <= (double) gameState.AmericanPopularHappiness ? num3 - 2f : num3 + 2f;
    }
    else if (gameState.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines[DoctrineType.MigrationPolicy].number == 0)
      num1 -= 4f;
    else if (gameState.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines[DoctrineType.MigrationPolicy].number == 1)
      num1 += 4f;
    if (gameState.activeModificators.ContainsKey(0) && gameState.activeModificators[0].level > 1)
      num1 -= (float) gameState.activeModificators[0].level * 0.25f;
    if (gameState.activeModificators.ContainsKey(68) && gameState.activeModificators[68].level == 5)
    {
      int number = gameState.doctrines[DoctrineType.RelationToReligion].number;
      float num4 = number == 0 ? 1f : (float) number * 0.25f;
      num1 += num4;
    }
    float num5 = (num1 + (float) (((double) StatisticUtils.GetAverageAge(gameState) - 90.0) / 10.0 + 8.5)) / 25f;
    foreach (Regions key in CountryUtils.GetContributorsToPopulation(gameState).SelectMany<Countries, Regions>((Func<Countries, IEnumerable<Regions>>) (s => (IEnumerable<Regions>) gameState.regionsStorage[s])))
      gameState.regions[key].population *= (float) (1.0 + (double) num5 / 100.0);
    gameState.Population = CountryUtils.GetPlayersPopulation(gameState);
  }

  public static void SetInfluenceFromPopulation(GameState gameState)
  {
    float num = (float) gameState.Population / 10f;
    gameState.FirstNeedsGoods -= (float) (((double) num - 272.0) / 25.0);
    gameState.HealthCareAccess -= (float) (((double) num - 272.0) / 25.0);
    gameState.LuxuryGoodsLevel -= (float) (((double) num - 272.0) / 25.0);
    gameState.EmploymentLevel -= (float) (((double) num - 272.0) / 8.0);
    gameState.EducationAccess -= (float) (((double) num - 272.0) / 25.0);
    gameState.ServicesEffectiveness -= (float) (((double) num - 272.0) / 25.0);
    gameState.HousingLevel -= (float) (((double) num - 272.0) / 25.0);
    gameState.OrderLevel -= (float) (((double) num - 272.0) / 25.0);
    gameState.ArmyQuantityLevel += (float) (((double) num - 272.0) / 18.0);
    gameState.ArmyLoyalty += (float) (((double) num - 272.0) / 25.0);
    gameState.LiberalizationLevel -= (float) (((double) num - 272.0) / 25.0);
  }

  public static void SetInfluenceFromReserve(GameState gameState)
  {
    if (gameState.Reserve >= 300)
      return;
    gameState.RadicalsPower += (float) (300 - gameState.Reserve) / 100f;
    gameState.MilitaryStaffLoyalty -= (float) (300 - gameState.Reserve) / 100f;
    gameState.SpecialServicesLoyalty -= (float) (300 - gameState.Reserve) / 100f;
    gameState.PoliticalPower -= (float) (300 - gameState.Reserve) / 10f;
    foreach (Country republicsOfPlayerValue in CountryUtils.GetRepublicsOfPlayerValues(gameState))
    {
      republicsOfPlayerValue.RelationshipWithPlayer -= (float) (300 - gameState.Reserve) / 100f;
      republicsOfPlayerValue.ForeignPolicyVector -= (float) (300 - gameState.Reserve) / 100f;
    }
  }

  private static void SetPolitPower(GameState gameState)
  {
    float num = 1f;
    if ((double) gameState.FreedomLevel > 50.0)
    {
      num += gameState.FreedomLevel / 50f;
      if (!DoctrineUtils.IsOneParty(gameState))
        ++num;
    }
    gameState.PoliticalPower -= (float) (int) ((double) gameState.ForgeryLevel / 5.0);
    gameState.PoliticalPower += (float) (int) ((double) gameState.UnityLevel / 25.0) * num;
    gameState.PoliticalPower -= (float) (int) ((double) gameState.RadicalsPower / 10.0);
    gameState.PoliticalPower += (float) (int) ((double) gameState.LiberalizationLevel / 10.0) * num;
    gameState.PoliticalPower += (float) (int) ((double) CountryUtils.GetRepublicsOfPlayer(gameState).Average<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, float>) (c => c.Value.RelationshipWithPlayer)) * ((double) gameState.FreedomLevel / 100.0)) * num;
    if (!gameState.activatedCheats.Contains(Cheats.DoublePoliticalPower))
      return;
    if ((double) gameState.PoliticalPower < 0.0)
    {
      gameState.PoliticalPower = 0.0f;
    }
    else
    {
      gameState.PoliticalPower *= 2f;
      if ((double) gameState.PoliticalPower <= 10000.0)
        return;
      gameState.PoliticalPower = 10000f;
    }
  }

  private static void SetRelFromLoan(GameState gameState)
  {
    foreach (KeyValuePair<Countries, Country> country in gameState.countries)
    {
      if (gameState.USLoan > 0 && country.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)
        country.Value.RelationshipWithPlayer += (float) gameState.USLoan / 200f;
      if (gameState.IMFLoan > 0 && (country.Value.zoneType == Country.ZoneType.WestEurope || country.Value.zoneType == Country.ZoneType.EastEurope))
      {
        Country.GovernmentType? governmentType1 = country.Value.governmentType;
        Country.GovernmentType governmentType2 = Country.GovernmentType.SocialDemocracy;
        if (!(governmentType1.GetValueOrDefault() == governmentType2 & governmentType1.HasValue))
        {
          Country.GovernmentType? governmentType3 = country.Value.governmentType;
          Country.GovernmentType governmentType4 = Country.GovernmentType.Centrism;
          if (!(governmentType3.GetValueOrDefault() == governmentType4 & governmentType3.HasValue))
          {
            Country.GovernmentType? governmentType5 = country.Value.governmentType;
            Country.GovernmentType governmentType6 = Country.GovernmentType.LiberalProgressive;
            if (!(governmentType5.GetValueOrDefault() == governmentType6 & governmentType5.HasValue))
            {
              Country.GovernmentType? governmentType7 = country.Value.governmentType;
              Country.GovernmentType governmentType8 = Country.GovernmentType.LiberalConservative;
              if (!(governmentType7.GetValueOrDefault() == governmentType8 & governmentType7.HasValue))
              {
                Country.GovernmentType? governmentType9 = country.Value.governmentType;
                Country.GovernmentType governmentType10 = Country.GovernmentType.ReactonaryAuthoritarian;
                if (!(governmentType9.GetValueOrDefault() == governmentType10 & governmentType9.HasValue))
                  goto label_11;
              }
            }
          }
        }
        country.Value.RelationshipWithPlayer += (float) gameState.IMFLoan / 200f;
      }
label_11:
      if (gameState.FraLoan > 0)
      {
        Countries? puppetOf = country.Value.puppetOf;
        Countries countries = Countries.France;
        if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue)
          goto label_14;
      }
      if (country.Key != Countries.France)
        continue;
label_14:
      country.Value.RelationshipWithPlayer += (float) gameState.FraLoan / 200f;
    }
  }

  public static void SetInfluenceFromDefcon(GameState gameState)
  {
    gameState.countries[Countries.USA].RelationshipWithPlayer += (float) (((double) (30 + (4 - gameState.Defcon) * 10) - (double) gameState.countries[Countries.USA].RelationshipWithPlayer) / 25.0);
    gameState.countries[Countries.France].RelationshipWithPlayer += (float) ((40.0 - (double) gameState.countries[Countries.France].RelationshipWithPlayer) / 25.0);
    gameState.countries[Countries.China].RelationshipWithPlayer += (float) ((40.0 - (double) gameState.countries[Countries.China].RelationshipWithPlayer) / 25.0);
    if (gameState.Defcon == 3)
    {
      gameState.countries[Countries.USA].RelationshipWithPlayer += 2f;
      if ((double) gameState.AmericanArmyLevel + (double) gameState.AmericanEconomyLevel + (double) gameState.AmericanPopularHappiness < 150.0)
        ++gameState.countries[Countries.USA].RelationshipWithPlayer;
      else if ((double) gameState.AmericanArmyLevel + (double) gameState.AmericanEconomyLevel + (double) gameState.AmericanPopularHappiness < 120.0)
        gameState.countries[Countries.USA].RelationshipWithPlayer += 2f;
      else if ((double) gameState.AmericanArmyLevel + (double) gameState.AmericanEconomyLevel + (double) gameState.AmericanPopularHappiness < 90.0)
      {
        gameState.countries[Countries.USA].RelationshipWithPlayer += 3f;
      }
      else
      {
        if ((double) gameState.AmericanArmyLevel + (double) gameState.AmericanEconomyLevel + (double) gameState.AmericanPopularHappiness >= 60.0)
          return;
        gameState.countries[Countries.USA].RelationshipWithPlayer += 4f;
      }
    }
    else if (gameState.Defcon == 2)
    {
      gameState.countries[Countries.USA].RelationshipWithPlayer += 5f;
      if ((double) gameState.AmericanArmyLevel + (double) gameState.AmericanEconomyLevel + (double) gameState.AmericanPopularHappiness < 180.0)
        ++gameState.countries[Countries.USA].RelationshipWithPlayer;
      else if ((double) gameState.AmericanArmyLevel + (double) gameState.AmericanEconomyLevel + (double) gameState.AmericanPopularHappiness < 150.0)
        gameState.countries[Countries.USA].RelationshipWithPlayer += 2f;
      else if ((double) gameState.AmericanArmyLevel + (double) gameState.AmericanEconomyLevel + (double) gameState.AmericanPopularHappiness < 120.0)
        gameState.countries[Countries.USA].RelationshipWithPlayer += 3f;
      else if ((double) gameState.AmericanArmyLevel + (double) gameState.AmericanEconomyLevel + (double) gameState.AmericanPopularHappiness < 90.0)
      {
        gameState.countries[Countries.USA].RelationshipWithPlayer += 4f;
      }
      else
      {
        if ((double) gameState.AmericanArmyLevel + (double) gameState.AmericanEconomyLevel + (double) gameState.AmericanPopularHappiness >= 60.0)
          return;
        gameState.countries[Countries.USA].RelationshipWithPlayer += 5f;
      }
    }
    else
    {
      if (gameState.Defcon != 1)
        return;
      gameState.countries[Countries.USA].RelationshipWithPlayer += 8f;
      if ((double) gameState.AmericanArmyLevel + (double) gameState.AmericanEconomyLevel + (double) gameState.AmericanPopularHappiness < 180.0)
        gameState.countries[Countries.USA].RelationshipWithPlayer += 2f;
      else if ((double) gameState.AmericanArmyLevel + (double) gameState.AmericanEconomyLevel + (double) gameState.AmericanPopularHappiness < 150.0)
        gameState.countries[Countries.USA].RelationshipWithPlayer += 3f;
      else if ((double) gameState.AmericanArmyLevel + (double) gameState.AmericanEconomyLevel + (double) gameState.AmericanPopularHappiness < 120.0)
        gameState.countries[Countries.USA].RelationshipWithPlayer += 4f;
      else if ((double) gameState.AmericanArmyLevel + (double) gameState.AmericanEconomyLevel + (double) gameState.AmericanPopularHappiness < 90.0)
      {
        gameState.countries[Countries.USA].RelationshipWithPlayer += 5f;
      }
      else
      {
        if ((double) gameState.AmericanArmyLevel + (double) gameState.AmericanEconomyLevel + (double) gameState.AmericanPopularHappiness >= 60.0)
          return;
        gameState.countries[Countries.USA].RelationshipWithPlayer += 6f;
      }
    }
  }

  public static void SetInfluenceFromDifficulties(GameState gameState)
  {
    if (gameState.difficulty == Difficulty.FreeMode)
    {
      gameState.SpecialServicesLoyalty += 5f;
      gameState.ArmyLoyalty += 5f;
      gameState.MilitaryStaffLoyalty += 5f;
      gameState.IntelligentsiaLoyalty += 5f;
      gameState.CorruptionLevel -= 5f;
      gameState.Ecology += 5f;
      gameState.SpecialServices += 5f;
      gameState.PoliticalPower += 150f;
      gameState.HealthCare += 5f;
      gameState.HealthCareAccess += 5f;
      gameState.Education += 5f;
      gameState.EducationAccess += 5f;
      gameState.UnityLevel += 5f;
      gameState.SpiritualContentment += 5f;
      gameState.Combatability += 5f;
    }
    else if (gameState.difficulty == Difficulty.Arcade)
    {
      gameState.SpecialServicesLoyalty += 2f;
      gameState.ArmyLoyalty += 2f;
      gameState.MilitaryStaffLoyalty += 2f;
      gameState.IntelligentsiaLoyalty += 2f;
      gameState.CorruptionLevel -= 2f;
      gameState.Ecology += 2f;
      gameState.SpecialServices += 2f;
      gameState.PoliticalPower += 50f;
      gameState.HealthCare += 2f;
      gameState.HealthCareAccess += 2f;
      gameState.Education += 2f;
      gameState.EducationAccess += 2f;
      gameState.UnityLevel += 2f;
      gameState.SpiritualContentment += 2f;
      gameState.Combatability += 2f;
    }
    else if (gameState.difficulty == Difficulty.Realism)
    {
      ++gameState.ArmyLoyalty;
      ++gameState.MilitaryStaffLoyalty;
      ++gameState.SpecialServicesLoyalty;
      gameState.Ecology += 2f;
      gameState.RadicalsPower -= 3f;
      gameState.IntelligentsiaLoyalty += 4f;
      gameState.LiberalizationLevel -= 2f;
      gameState.HealthCare += 3f;
      gameState.HealthCareAccess += 3f;
    }
    else if (gameState.difficulty == Difficulty.AntiSovietDream)
    {
      gameState.PoliticalPower += 150f;
      gameState.MilitaryStaffLoyalty += 5f;
      gameState.ArmyLoyalty += 5f;
      gameState.SpecialServicesLoyalty += 5f;
      gameState.SpecialServices += 5f;
      gameState.FreedomLevel -= 5f;
      gameState.RadicalsPower += 3f;
      gameState.LiberalizationLevel += 3f;
      gameState.LuxuryGoodsLevel -= 4f;
      gameState.FirstNeedsGoods -= 3f;
      gameState.AgroEffectiveness -= 3f;
      gameState.LightIndustryEffectiveness -= 4f;
      gameState.ServicesEffectiveness -= 4f;
      gameState.HeavyIndustryEffectiveness += 5f;
      gameState.ArmyIndustryEffectiveness += 5f;
      gameState.IntelligentsiaLoyalty -= 4f;
      gameState.SpiritualContentment -= 4f;
      gameState.ArmyQuantityLevel += 5f;
      gameState.WarheadsQuantity += 5f;
    }
    else if (gameState.difficulty == Difficulty.Avalanche)
    {
      gameState.SpecialServicesLoyalty -= (float) (gameState.date.Year - 1985);
      gameState.ArmyLoyalty -= (float) (gameState.date.Year - 1985);
      gameState.MilitaryStaffLoyalty -= (float) (gameState.date.Year - 1985);
      gameState.IntelligentsiaLoyalty -= (float) (gameState.date.Year - 1985);
      gameState.CorruptionLevel += (float) (gameState.date.Year - 1985);
      gameState.Ecology -= (float) (gameState.date.Year - 1985);
      gameState.SpecialServices -= (float) (gameState.date.Year - 1985);
      gameState.PoliticalPower -= (float) (gameState.date.Year - 1985) * 5f;
      gameState.HealthCare -= (float) (gameState.date.Year - 1985);
      gameState.HealthCareAccess -= (float) (gameState.date.Year - 1985);
      gameState.Education -= (float) (gameState.date.Year - 1985);
      gameState.EducationAccess -= (float) (gameState.date.Year - 1985);
      gameState.UnityLevel -= (float) (gameState.date.Year - 1985);
      gameState.SpiritualContentment -= (float) (gameState.date.Year - 1985);
      gameState.Combatability -= (float) (gameState.date.Year - 1985);
      gameState.RadicalsPower += (float) (gameState.date.Year - 1985);
      gameState.LuxuryGoodsLevel -= (float) (gameState.date.Year - 1985);
      gameState.FirstNeedsGoods -= (float) (gameState.date.Year - 1985);
      gameState.AgroEffectiveness -= (float) (gameState.date.Year - 1985);
      gameState.LightIndustryEffectiveness -= (float) (gameState.date.Year - 1985);
      gameState.ServicesEffectiveness -= (float) (gameState.date.Year - 1985);
      gameState.HeavyIndustryEffectiveness -= (float) (gameState.date.Year - 1985);
      gameState.ArmyIndustryEffectiveness -= (float) (gameState.date.Year - 1985);
      gameState.ArmyQuantityLevel -= (float) (gameState.date.Year - 1985);
    }
    else
    {
      if (gameState.difficulty != Difficulty.AntiRevisionism)
        return;
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
      {
        if (!c.Value.activeInGame)
          return false;
        Countries? puppetOf = c.Value.puppetOf;
        Countries countries = Countries.USSR;
        return !(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue);
      })))
      {
        keyValuePair.Value.RelationshipWithPlayer -= keyValuePair.Value.RelationshipWithPlayer / 15f;
        keyValuePair.Value.ForeignPolicyVector -= keyValuePair.Value.ForeignPolicyVector / 25f;
      }
    }
  }
}
