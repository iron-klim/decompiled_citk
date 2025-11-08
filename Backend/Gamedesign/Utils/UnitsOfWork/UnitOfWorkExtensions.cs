using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EndingsSystem.Utils;
using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.WarButtonsSystem;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.Utils.UnitsOfWork;

public static class UnitOfWorkExtensions
{
  public static UnitOfWork AddReserveAction(
    this UnitOfWork unitOfWork,
    int value,
    bool needParagraph = false,
    bool change_color = false,
    bool equal = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddReserveAction((float) value, needParagraph, change_color, equal)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) =>
    {
      if (equal)
        gameState.Reserve = value;
      else
        gameState.Reserve += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddPoliticalPower(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddPoliticalPower(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.PoliticalPower += value));
    return unitOfWork;
  }

  public static UnitOfWork AddSpecialServices(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddSpecialServices(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.SpecialServices += value));
    return unitOfWork;
  }

  public static UnitOfWork AddSpecialServicesLoyalty(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddSpecialServicesLoyalty(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.SpecialServicesLoyalty += value));
    return unitOfWork;
  }

  public static UnitOfWork AddMilitaryStaffLoyalty(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddMilitaryStaffLoyalty(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.MilitaryStaffLoyalty += value));
    return unitOfWork;
  }

  public static UnitOfWork AddAllSciencePointsPerCent(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddAllSciencePointsPerCent(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => { }));
    return unitOfWork;
  }

  public static UnitOfWork AddCombatability(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCombatability(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.Combatability += value));
    return unitOfWork;
  }

  public static UnitOfWork AddArmyLoyalty(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddArmyLoyalty(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.ArmyLoyalty += value));
    return unitOfWork;
  }

  public static UnitOfWork AddIntelligentsiaLoyalty(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddIntelligentsiaLoyalty(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.IntelligentsiaLoyalty += value));
    return unitOfWork;
  }

  public static UnitOfWork AddSelfFulfillment(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddSelfFulfillment(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.SelfFulfillment += value));
    return unitOfWork;
  }

  public static UnitOfWork AddInflation(
    this UnitOfWork unitOfWork,
    float value,
    float real_effect,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddInflation(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.PriceIndex *= real_effect));
    return unitOfWork;
  }

  public static UnitOfWork AddCompetitivenessLevel(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCompetitivenessLevel(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.CompetitivenessLevel += value));
    return unitOfWork;
  }

  public static UnitOfWork AddForgeryLevel(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddForgeryLevel(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.ForgeryLevel += value));
    return unitOfWork;
  }

  public static UnitOfWork AddCorruptionLevel(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCorruptionLevel(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.CorruptionLevel += value));
    return unitOfWork;
  }

  public static UnitOfWork AddEducation(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddEducation(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.Education += value));
    return unitOfWork;
  }

  public static UnitOfWork AddEducationAccess(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddEducationAccess(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.EducationAccess += value));
    return unitOfWork;
  }

  public static UnitOfWork AddHealthCare(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddHealthCare(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.HealthCare += value));
    return unitOfWork;
  }

  public static UnitOfWork AddHealthCareAccess(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddHealthCareAccess(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.HealthCareAccess += value));
    return unitOfWork;
  }

  public static UnitOfWork AddArmyQuantityLevel(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddArmyQuantityLevel(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.ArmyQuantityLevel += value));
    return unitOfWork;
  }

  public static UnitOfWork AddExport(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddExport(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.Export += value));
    return unitOfWork;
  }

  public static UnitOfWork AddLightIndustryEffectiveness(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddLightIndustryEffectiveness(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.LightIndustryEffectiveness += value));
    return unitOfWork;
  }

  public static UnitOfWork AddHeavyIndustryEffectiveness(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddHeavyIndustryEffectiveness(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.HeavyIndustryEffectiveness += value));
    return unitOfWork;
  }

  public static UnitOfWork AddServicesEffectiveness(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddServicesEffectiveness(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.ServicesEffectiveness += value));
    return unitOfWork;
  }

  public static UnitOfWork AddAgroEffectiveness(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddAgroEffectiveness(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.AgroEffectiveness += value));
    return unitOfWork;
  }

  public static UnitOfWork AddArmyIndustryEffectiveness(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddArmyIndustryEffectiveness(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.ArmyIndustryEffectiveness += value));
    return unitOfWork;
  }

  public static UnitOfWork AddHousingLevel(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddHousingLevel(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.HousingLevel += value));
    return unitOfWork;
  }

  public static UnitOfWork AddEmploymentLevel(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddEmploymentLevel(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.EmploymentLevel += value));
    return unitOfWork;
  }

  public static UnitOfWork AddFirstNeedsGoods(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddFirstNeedsGoods(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.FirstNeedsGoods += value));
    return unitOfWork;
  }

  public static UnitOfWork AddLuxuryGoodsLevel(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddLuxuryGoodsLevel(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.LuxuryGoodsLevel += value));
    return unitOfWork;
  }

  public static UnitOfWork AddOrderLevel(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddOrderLevel(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.OrderLevel += value));
    return unitOfWork;
  }

  public static UnitOfWork AddSpiritualContentment(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddSpiritualContentment(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.SpiritualContentment += value));
    return unitOfWork;
  }

  public static UnitOfWork AddWarheadsQuantity(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddWarheadsQuantity(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.WarheadsQuantity += value));
    return unitOfWork;
  }

  public static UnitOfWork AddFreedomLevel(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddFreedomLevel(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.FreedomLevel += value));
    return unitOfWork;
  }

  public static UnitOfWork AddFlagNumber(
    this UnitOfWork unitOfWork,
    int value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.countryFlagId = value));
    return unitOfWork;
  }

  public static UnitOfWork AddRadicalsPower(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddRadicalsPower(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.RadicalsPower += value));
    return unitOfWork;
  }

  public static UnitOfWork AddLiberalizationLevel(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddLiberalizationLevel(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.LiberalizationLevel += value));
    return unitOfWork;
  }

  public static UnitOfWork AddUSLoan(
    this UnitOfWork unitOfWork,
    int value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddLoan(value, 1)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.USLoan += value));
    return unitOfWork;
  }

  public static UnitOfWork AddFranceLoan(
    this UnitOfWork unitOfWork,
    int value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddLoan(value, 2)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.FraLoan += value));
    return unitOfWork;
  }

  public static UnitOfWork AddIMFLoan(
    this UnitOfWork unitOfWork,
    int value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddLoan(value, 3)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.IMFLoan += value));
    return unitOfWork;
  }

  public static UnitOfWork AddAmericanArmyLevel(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddAmericanArmyLevel(gameState1, value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.AmericanArmyLevel += value));
    return unitOfWork;
  }

  public static UnitOfWork AddAmericanEconomyLevel(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddAmericanEconomyLevel(gameState1, value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.AmericanEconomyLevel += value));
    return unitOfWork;
  }

  public static UnitOfWork AddUnityLevel(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddUnityLevel(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.UnityLevel += value));
    return unitOfWork;
  }

  public static UnitOfWork AddEcology(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddEcology(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.Ecology += value));
    return unitOfWork;
  }

  public static UnitOfWork AddAmericanPopularHappiness(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddAmericanPopularHappiness(gameState1, value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.AmericanPopularHappiness += value));
    return unitOfWork;
  }

  public static UnitOfWork AddDefcon(
    this UnitOfWork unitOfWork,
    int value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddDefcon(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.Defcon += value));
    return unitOfWork;
  }

  public static UnitOfWork AddCountryRelations(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    Countries country,
    bool needParagraph = false,
    bool change_color = false,
    bool change_name = false,
    bool equal = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCountryRelations(gameState1, value, country, needParagraph, change_color, change_name)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (!equal)
        gameState2.countries[country].RelationshipWithPlayer += value;
      else
        gameState2.countries[country].RelationshipWithPlayer = value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddArabsCountriesRelations(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddArabsCountriesRelations(gameState1, value)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (Countries key in new HashSet<Countries>()
      {
        Countries.Palestina,
        Countries.Iraq,
        Countries.Syria,
        Countries.SouthYemen,
        Countries.UnitedYemen,
        Countries.Oman,
        Countries.Libia,
        Countries.NorthYemen,
        Countries.SaudiArabia,
        Countries.Egypt,
        Countries.Jordan,
        Countries.Qatar,
        Countries.Kuwait
      })
      {
        if (gameState2.countries[key].activeInGame)
          gameState2.countries[key].RelationshipWithPlayer += value;
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddRelationsWithDemocraticCountries(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddRelationsWithDemocraticCountries(value)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
      {
        if (!c.Value.activeInGame)
          return false;
        return gameRules.liberal_left.Contains(c.Value.governmentType.Value) || gameRules.liberal_right.Contains(c.Value.governmentType.Value);
      })))
        keyValuePair.Value.RelationshipWithPlayer += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddRelationsWithAutoritarianCountries(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddRelationsWithAutoritarianCountries(value)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
      {
        if (!c.Value.activeInGame)
          return false;
        return gameRules.authoritarian_left.Contains(c.Value.governmentType.Value) || gameRules.authoritarian_right.Contains(c.Value.governmentType.Value);
      })))
        keyValuePair.Value.RelationshipWithPlayer += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddRelationsWithLeftCountries(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddRelationsWithLeftCountries(value)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
      {
        if (!c.Value.activeInGame)
          return false;
        return gameRules.authoritarian_left.Contains(c.Value.governmentType.Value) || gameRules.liberal_left.Contains(c.Value.governmentType.Value);
      })))
        keyValuePair.Value.RelationshipWithPlayer += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddRelationsWithRightCountries(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddRelationsWithRightCountries(value)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
      {
        if (!c.Value.activeInGame)
          return false;
        return gameRules.authoritarian_right.Contains(c.Value.governmentType.Value) || gameRules.liberal_right.Contains(c.Value.governmentType.Value);
      })))
        keyValuePair.Value.RelationshipWithPlayer += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddRelationsWithAutoritarianLeftCountries(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddRelationsWithAutoritarianLeftCountries(value)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && gameRules.authoritarian_left.Contains(c.Value.governmentType.Value))))
        keyValuePair.Value.RelationshipWithPlayer += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddRelationsWithAutoritarianRightCountries(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddRelationsWithAutoritarianRightCountries(value)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && gameRules.authoritarian_right.Contains(c.Value.governmentType.Value))))
        keyValuePair.Value.RelationshipWithPlayer += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddRelationsWithLiberalLeftCountries(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddRelationsWithLiberalLeftCountries(value)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && gameRules.liberal_left.Contains(c.Value.governmentType.Value))))
        keyValuePair.Value.RelationshipWithPlayer += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddRelationsWithLiberalRightCountries(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddRelationsWithLiberalRightCountries(value)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && gameRules.liberal_right.Contains(c.Value.governmentType.Value))))
        keyValuePair.Value.RelationshipWithPlayer += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddCountryModifies(
    this UnitOfWork unitOfWork,
    Countries country,
    int modifiesNumber,
    bool enable)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCountryModifies(country, modifiesNumber, enable)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => { }));
    return unitOfWork;
  }

  public static UnitOfWork AddDiplomacyVector(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    Countries country,
    bool yes = false,
    bool needParagraph = false,
    bool change_color = false,
    bool change_name = false,
    bool equal = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddDiplomacyVector(gameState1, country, value, yes, needParagraph, change_color, change_name, equal)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (!yes)
      {
        if (equal)
          gameState2.countries[country].ForeignPolicyVector = value;
        else
          gameState2.countries[country].ForeignPolicyVector += value;
      }
      else
      {
        foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && !CountryUtils.ShouldLibVectorBeDisplayed(gameState2, c.Key))))
          keyValuePair.Value.ForeignPolicyVector += value;
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddDiplomacyVector(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries country,
    float value,
    bool yes = false,
    bool needParagraph = false,
    bool change_color = false,
    bool change_name = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddDiplomacyVector(gameState1, country, value, yes, needParagraph, change_color, change_name)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (!yes)
      {
        gameState2.countries[country].ForeignPolicyVector += value;
      }
      else
      {
        foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && !CountryUtils.ShouldLibVectorBeDisplayed(gameState2, c.Key))))
          keyValuePair.Value.ForeignPolicyVector += value;
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddCountryLiberalization(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    Countries country,
    bool yes = false,
    bool needParagraph = false,
    bool change_color = false,
    bool change_name = false,
    Countries cou2 = Countries.USSR)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCountryLiberalization(gameState1, value, country, yes, needParagraph, change_color, change_name)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (!yes)
      {
        gameState2.countries[country].LiberalizationVector += value;
      }
      else
      {
        foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Key != cou2 && CountryUtils.ShouldLibVectorBeDisplayed(gameState2, c.Key))))
          keyValuePair.Value.LiberalizationVector += value;
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddCountryZoneRelations(
    this UnitOfWork unitOfWork,
    float value,
    Country.ZoneType zone = Country.ZoneType.WestEurope,
    bool needParagraph = false,
    bool change_color = false,
    bool change_name = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCountryZoneRelations(value, zone, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => CountryUtils.ChangeZoneRelations(gameState, value, zone)));
    return unitOfWork;
  }

  public static UnitOfWork AddCountryZoneDiplomacyVector(
    this UnitOfWork unitOfWork,
    float value,
    Country.ZoneType zone = Country.ZoneType.WestEurope,
    bool needParagraph = false,
    bool change_color = false,
    bool change_name = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCountryZoneDiplomacyVector(value, zone, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => CountryUtils.ChangeZoneForeignPolicyVector(gameState, value, zone)));
    return unitOfWork;
  }

  public static UnitOfWork AddChangePuppetType(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries cou1,
    Countries cou2,
    Country.PuppetType puppet = Country.PuppetType.None,
    bool yes = true,
    bool change_name1 = false,
    bool change_name2 = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddChangePuppetType(gameState1, cou1, cou2, puppet, yes, change_name1, change_name2)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (puppet == Country.PuppetType.None || !yes)
      {
        gameState2.countries[cou1].puppetType = Country.PuppetType.None;
        gameState2.countries[cou1].puppetOf = new Countries?();
      }
      else
      {
        gameState2.countries[cou1].puppetType = puppet;
        gameState2.countries[cou1].puppetOf = new Countries?(cou2);
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddCountryOnMap(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries cou1,
    bool yes,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCountryOnMap(gameState1, cou1, yes, needParagraph)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      gameState2.countries[cou1].activeInGame = yes;
      if (yes)
        return;
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
      {
        Countries? puppetOf = c.Value.puppetOf;
        Countries countries = cou1;
        return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
      })))
      {
        keyValuePair.Value.puppetOf = new Countries?();
        keyValuePair.Value.puppetType = Country.PuppetType.None;
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddDeleteCountriesWithoutRegions(
    this UnitOfWork unitOfWork,
    GameState gameState1)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (Countries countries in Enum.GetValues(typeof (Countries)))
      {
        if (gameState2.countries.ContainsKey(countries) && gameState2.regionsStorage[countries] == null)
          CountryUtils.DeleteCountry(gameState2, countries);
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddCountryOnMapWithRegions(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries cou1,
    bool yes,
    List<Regions> regions,
    Country.PartyName partyName = Country.PartyName.None,
    Country.GovernmentType governmentType = Country.GovernmentType.ConstructingCommunism,
    int dip_vector = 0,
    int relations = 0,
    int proAmerican = 0,
    Country couInfo = null,
    Countries? puppetOf = null,
    Country.PuppetType? puppetType = null,
    bool neededText = true,
    bool deleteCountryIfNoRegions = true)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      if (!neededText)
        return;
      textFormatter.AddCountryOnMap(gameState1, cou1, yes);
    }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      Country country = gameState2.countries[cou1];
      if (couInfo == null)
      {
        country.activeInGame = yes;
        if (partyName != Country.PartyName.None)
          country.rulingPartyName = partyName;
        if (governmentType != Country.GovernmentType.ConstructingCommunism)
          country.governmentType = new Country.GovernmentType?(governmentType);
        if (relations > 0)
          country.RelationshipWithPlayer = (float) relations;
        if (dip_vector > 0)
          country.ForeignPolicyVector = (float) dip_vector;
        if (proAmerican > 0)
          country.treasonTimer = proAmerican;
        if (puppetOf.HasValue)
          country.puppetOf = puppetOf;
        if (puppetType.HasValue)
          country.puppetType = puppetType.Value;
      }
      else
      {
        country.activeInGame = couInfo.activeInGame;
        country.rulingPartyName = couInfo.rulingPartyName;
        country.governmentType = new Country.GovernmentType?(couInfo.governmentType.Value);
        country.RelationshipWithPlayer = couInfo.RelationshipWithPlayer;
        country.ForeignPolicyVector = couInfo.ForeignPolicyVector;
        country.treasonTimer = couInfo.treasonTimer;
        country.puppetOf = couInfo.puppetOf;
        country.puppetType = couInfo.puppetType;
        country.militaryAlliance = couInfo.militaryAlliance;
        country.economyAlliance = couInfo.economyAlliance;
        country.trade = couInfo.trade;
      }
      foreach (Regions region in regions)
        CountryUtils.TransferRegion(gameState2, region, cou1, deleteCountryIfNoRegions);
      if (yes)
        return;
      CountryUtils.DeleteCountry(gameState2, cou1);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddNuclearPower(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries country,
    bool yes)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddNuclearPower(gameState1, country, yes)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.countries[country].nuclearPower = yes));
    return unitOfWork;
  }

  public static UnitOfWork AddNuclearWeapon(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries country,
    bool yes,
    bool isActive = true)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddNuclearWeapon(gameState1, country, yes)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      gameState2.countries[country].hasNuclearWeapon = yes;
      gameState2.countries[country].isNuclearWeaponActive = isActive;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddNuclearWeaponByRegion(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    HashSet<Regions> regions)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (Regions region in regions)
      {
        gameState2.countries[gameState2.regionsStorage[region]].hasNuclearWeapon = true;
        gameState2.countries[gameState2.regionsStorage[region]].isNuclearWeaponActive = true;
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddCountryInCountry(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries cou1,
    Countries cou2,
    bool yes,
    Country.LeaderType leader = Country.LeaderType.Loyal)
  {
    bool change_name = cou2 == gameState1.playerCountry;
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCountryInCountry(gameState1, cou1, cou2, yes, change_name)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      Country country = gameState2.countries[cou1];
      if (yes)
      {
        country.economyAlliance = Country.EconomyAllianceType.None;
        country.leaderType = leader;
        country.governmentType = gameState2.countries[cou2].governmentType;
        country.rulingPartyName = gameState2.countries[cou2].rulingPartyName;
        country.militaryAlliance = Country.MilitaryAllianceType.None;
        country.hasBase = Country.BasesType.None;
        country.trade = false;
        country.zoneType = Country.ZoneType.SovietZone;
        country.RelationshipWithPlayer = 100f;
        country.ForeignPolicyVector = 100f;
        country.LiberalizationVector = 0.0f;
        country.puppetOf = new Countries?(cou2);
        country.puppetType = gameState2.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Bottom ? (gameState2.doctrines[DoctrineType.StateStructure].number != 2 ? Country.PuppetType.InnerState : Country.PuppetType.Autonomy) : Country.PuppetType.EqualState;
        for (int key = 0; key < 1000; ++key)
        {
          if (gameState2.activeDiplomacyButtons.ContainsKey(key) && gameState2.activeDiplomacyButtons[key].ContainsKey(cou1))
            gameState2.activeDiplomacyButtons[key].Remove(cou1);
        }
      }
      else
        CountryUtils.SecessionFromPlayer(gameState2, cou1, ecType: Country.EconomyAllianceType.TiesDisruption, leader: leader);
    }));
    return unitOfWork;
  }

  public static UnitOfWork GetCoupdEtat(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries country)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.countries[country].isCoupAvailable = true));
    return unitOfWork;
  }

  public static UnitOfWork AddCountryIdeology(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries country,
    Country.GovernmentType govtype,
    bool change_party = false,
    bool change_name = false,
    Country.PartyName? partyName = null)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCountryIdeology(gameState1, country, govtype, change_name)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      gameState2.countries[country].governmentType = new Country.GovernmentType?(govtype);
      if (change_party)
      {
        gameState2.countries[country].rulingPartyName = CountryUtils.GetPartyNameFromGovernmentType(govtype);
      }
      else
      {
        if (!partyName.HasValue)
          return;
        gameState2.countries[country].rulingPartyName = partyName.Value;
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddCountryParty(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries country,
    Country.PartyName partyName)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCountryParty(gameState1, country, partyName)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.countries[country].rulingPartyName = partyName));
    return unitOfWork;
  }

  public static UnitOfWork AddRegionsCountryToCountry(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Regions reg,
    Countries cou,
    bool change = true,
    bool change_color = false,
    bool change_name = false,
    bool change_name2 = false,
    bool add_text = true,
    bool deleteCountryIfNoRegions = true)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddRegionsCountryToCountry(gameState1, reg, cou, change, change_color, change_name, change_name2, add_text)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (!gameState2.countries[cou].activeInGame)
      {
        Dictionary<Countries, HashSet<Regions>> dictionary = new Dictionary<Countries, HashSet<Regions>>()
        {
          [Countries.Russia] = new HashSet<Regions>()
          {
            Regions.MainRussia
          },
          [Countries.Ukraine] = new HashSet<Regions>()
          {
            Regions.MainUkraine
          },
          [Countries.Moldavia] = new HashSet<Regions>()
          {
            Regions.MainMoldavia
          },
          [Countries.Belorussia] = new HashSet<Regions>()
          {
            Regions.MainBelorussia
          },
          [Countries.Poland] = new HashSet<Regions>()
          {
            Regions.MainPoland
          },
          [Countries.Bulgaria] = new HashSet<Regions>()
          {
            Regions.Bulgaria
          },
          [Countries.Finland] = new HashSet<Regions>()
          {
            Regions.Finland
          },
          [Countries.Mongolia] = new HashSet<Regions>()
          {
            Regions.MainMongolia
          },
          [Countries.Litva] = new HashSet<Regions>()
          {
            Regions.MainLitva
          },
          [Countries.Latvia] = new HashSet<Regions>()
          {
            Regions.MainLatvia
          },
          [Countries.Estonia] = new HashSet<Regions>()
          {
            Regions.MainEstonia
          },
          [Countries.Armenia] = new HashSet<Regions>()
          {
            Regions.MainArmenia
          },
          [Countries.Azerbaijan] = new HashSet<Regions>()
          {
            Regions.MainAzerbaijan
          },
          [Countries.Georgia] = new HashSet<Regions>()
          {
            Regions.MainGeorgia
          },
          [Countries.Kazakhstan] = new HashSet<Regions>()
          {
            Regions.MainKasakhstan
          },
          [Countries.Uzbekistan] = new HashSet<Regions>()
          {
            Regions.MainUzbekistan
          },
          [Countries.Kyrgizia] = new HashSet<Regions>()
          {
            Regions.MainKyrgizia
          },
          [Countries.Turkmenia] = new HashSet<Regions>()
          {
            Regions.MainTurkmenia
          },
          [Countries.Tajikistan] = new HashSet<Regions>()
          {
            Regions.MainTajikistan
          }
        };
        if (!dictionary.Keys.Contains<Countries>(cou))
          return;
        CountryUtils.TransferRegion(gameState2, reg, gameState2.regionsStorage[dictionary[cou].First<Regions>()], deleteCountryIfNoRegions);
      }
      else
        CountryUtils.TransferRegion(gameState2, reg, cou, deleteCountryIfNoRegions);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddCountryGovTypeRelationsByList(
    this UnitOfWork unitOfWork,
    float value,
    List<Country.GovernmentType> govtype)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      string str1 = "";
      foreach (Country.GovernmentType governmentType in govtype)
        str1 = $"{str1} {LanguageManager.inst["government_type", governmentType.ToString() ?? ""]}{","}";
      string str2 = str1.Remove(str1.Length - 1);
      textFormatter.AddText($"{LanguageManager.inst["conditions", $"Adds{(govtype.Count == 1 ? 60 : 61)}"]}{str2}: {value:+0.##;-0.##}", (double) value >= 0.0 ? "#006400" : "#FF0000");
    }), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Key != gameState.playerCountry && govtype.Contains(c.Value.governmentType.Value))))
        keyValuePair.Value.RelationshipWithPlayer += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddCountryGovTypeDipVectorByList(
    this UnitOfWork unitOfWork,
    float value,
    List<Country.GovernmentType> govtype)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      string str1 = "";
      foreach (Country.GovernmentType governmentType in govtype)
        str1 = $"{str1} {LanguageManager.inst["government_type", governmentType.ToString() ?? ""]}{","}";
      string str2 = str1.Remove(str1.Length - 1);
      textFormatter.AddText($"{LanguageManager.inst["conditions", $"Adds{(govtype.Count == 1 ? 34 : 59)}"]}{str2}: {value:+0.##;-0.##}", (double) value >= 0.0 ? "#006400" : "#FF0000");
    }), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Key != gameState.playerCountry && govtype.Contains(c.Value.governmentType.Value) && c.Value.puppetType > Country.PuppetType.EqualState)))
        keyValuePair.Value.RelationshipWithPlayer += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddCountryBase(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries cou1,
    Countries cou2,
    bool yes = false,
    bool change_name = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCountryBase(gameState1, cou1, cou2, yes, change_name)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.countries[cou1].hasBase = yes ? (cou2 == Countries.USSR ? Country.BasesType.Soviet : Country.BasesType.American) : Country.BasesType.None));
    return unitOfWork;
  }

  public static UnitOfWork AddCountryTrade(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries country,
    bool yes,
    bool needParagraph = false,
    bool change_color = false,
    bool change_name = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCountryTrade(gameState1, country, yes, needParagraph, change_color, change_name)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      gameState2.countries[country].trade = yes;
      if (yes)
      {
        if (!gameState2.activeDiplomacyButtons.ContainsKey(2))
          gameState2.activeDiplomacyButtons.Add(2, new Dictionary<Countries, DiplomacyButtonState>());
        if (gameState2.activeDiplomacyButtons[2].ContainsKey(country))
          return;
        gameState2.activeDiplomacyButtons[2].Add(country, new DiplomacyButtonState());
      }
      else
      {
        Dictionary<Countries, DiplomacyButtonState> dictionary;
        if (!gameState2.activeDiplomacyButtons.TryGetValue(2, out dictionary) || !dictionary.ContainsKey(country))
          return;
        gameState2.activeDiplomacyButtons[2].Remove(country);
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddChangeLeaderType(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries country,
    Country.LeaderType leader)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddChangeLeaderType(gameState1, country, leader)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.countries[country].leaderType = leader));
    return unitOfWork;
  }

  public static UnitOfWork AddCountrySanctions(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries country,
    bool yes,
    bool needParagraph = false,
    bool change_color = false,
    bool change_name = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCountrySanctions(gameState1, country, yes, needParagraph, change_color, change_name)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      gameState2.countries[country].underOurSanctions = yes;
      if (yes)
      {
        if (!gameState2.activeDiplomacyButtons.ContainsKey(29))
          gameState2.activeDiplomacyButtons.Add(29, new Dictionary<Countries, DiplomacyButtonState>());
        Dictionary<Countries, DiplomacyButtonState> dictionary;
        if (gameState2.activeDiplomacyButtons.TryGetValue(29, out dictionary) && dictionary.ContainsKey(Countries.Iraq))
          return;
        gameState2.activeDiplomacyButtons[29].Add(country, new DiplomacyButtonState());
      }
      else
      {
        if (!gameState2.activeDiplomacyButtons.ContainsKey(29))
          gameState2.activeDiplomacyButtons.Add(29, new Dictionary<Countries, DiplomacyButtonState>());
        gameState2.activeDiplomacyButtons[29].Remove(country);
        if (gameState2.activeDiplomacyButtons[29].Count > 0)
          return;
        gameState2.activeDiplomacyButtons.Remove(29);
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddDiplomacyButtonAvailable(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries country,
    int buttonNumber,
    DiplomacyButtonType diplomacyButton = DiplomacyButtonType.OneTimeButton,
    bool change_name = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddDiplomacyButtonAvailable(gameState1, country, buttonNumber, diplomacyButton, change_name)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => { }));
    return unitOfWork;
  }

  public static UnitOfWork AddActivateDiplomacyButton(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries country,
    int buttonNumber,
    bool enabled,
    DiplomacyButtonType diplomacyButton = DiplomacyButtonType.OneTimeButton)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddActivateDiplomacyButton(gameState1, country, buttonNumber, enabled, diplomacyButton)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (enabled)
      {
        if (!gameState2.activeDiplomacyButtons.ContainsKey(buttonNumber))
          gameState2.activeDiplomacyButtons.Add(buttonNumber, new Dictionary<Countries, DiplomacyButtonState>());
        gameState2.activeDiplomacyButtons[buttonNumber].Add(country, new DiplomacyButtonState());
      }
      else
      {
        if (!gameState2.activeDiplomacyButtons.ContainsKey(buttonNumber))
          gameState2.activeDiplomacyButtons.Add(buttonNumber, new Dictionary<Countries, DiplomacyButtonState>());
        gameState2.activeDiplomacyButtons[buttonNumber].Remove(country);
        if (gameState2.activeDiplomacyButtons[buttonNumber].Count > 0)
          return;
        gameState2.activeDiplomacyButtons.Remove(buttonNumber);
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddAccepteDiplomacyButton(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries country,
    int buttonNumber,
    bool enabled,
    DiplomacyButtonType diplomacyButton = DiplomacyButtonType.OneTimeButton)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddAccepteDiplomacyButton(gameState1, country, buttonNumber, enabled, diplomacyButton)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (enabled)
      {
        if (!gameState2.acceptedDiplomacyButtons.ContainsKey(buttonNumber))
          gameState2.acceptedDiplomacyButtons.Add(buttonNumber, new Dictionary<Countries, DiplomacyAcceptedButtonState>());
        gameState2.acceptedDiplomacyButtons[buttonNumber].Add(country, new DiplomacyAcceptedButtonState());
      }
      else
      {
        if (!gameState2.acceptedDiplomacyButtons.ContainsKey(buttonNumber))
          gameState2.acceptedDiplomacyButtons.Add(buttonNumber, new Dictionary<Countries, DiplomacyAcceptedButtonState>());
        gameState2.acceptedDiplomacyButtons[buttonNumber].Remove(country);
        if (gameState2.acceptedDiplomacyButtons[buttonNumber].Count > 0)
          return;
        gameState2.acceptedDiplomacyButtons.Remove(buttonNumber);
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddCountryMilitaryAlliance(
    this UnitOfWork unitOfWork,
    bool yes,
    GameState gameState1,
    Countries country,
    Country.MilitaryAllianceType milTyupe = Country.MilitaryAllianceType.None)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCountryMilitaryAlliance(yes, gameState1, country, milTyupe)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.countries[country].militaryAlliance = yes ? milTyupe : Country.MilitaryAllianceType.None));
    return unitOfWork;
  }

  public static UnitOfWork AddCountryEconomyAlliance(
    this UnitOfWork unitOfWork,
    bool yes,
    GameState gameState1,
    Countries country,
    Country.EconomyAllianceType econTuype = Country.EconomyAllianceType.None,
    bool change_name = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCountryEconomyAlliance(yes, gameState1, country, econTuype, change_name)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      gameState2.countries[country].economyAlliance = yes ? econTuype : Country.EconomyAllianceType.None;
      if (!yes)
        return;
      gameState2.countries[country].trade = false;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddCountryLiberalizationAlliance(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    Country.MilitaryAllianceType miltipe = Country.MilitaryAllianceType.None,
    Country.EconomyAllianceType econtype = Country.EconomyAllianceType.None,
    bool needParagraph = false,
    bool change_color = false,
    Countries cou2 = Countries.USSR)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCountryLiberalizationAlliance(gameState1, value, miltipe, econtype, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (miltipe != Country.MilitaryAllianceType.None)
      {
        foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == miltipe && c.Key != cou2)))
          keyValuePair.Value.LiberalizationVector += value;
      }
      else
      {
        foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == econtype && c.Key != cou2)))
          keyValuePair.Value.LiberalizationVector += value;
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddSubjectRels(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries country,
    float value,
    bool needParagraph = false,
    bool change_color = false,
    bool change_name = true,
    Countries cou2 = Countries.USSR)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddSubjectRels(gameState1, country, value, needParagraph, change_color, change_name, cou2)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      Dictionary<Countries, Country> republicsOfPlayer = CountryUtils.GetRepublicsOfPlayer(gameState2);
      if (cou2 != Countries.USSR)
        republicsOfPlayer.Remove(cou2);
      foreach (KeyValuePair<Countries, Country> keyValuePair in republicsOfPlayer)
        keyValuePair.Value.RelationshipWithPlayer += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddSubjectDipVector(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries country,
    float value,
    bool needParagraph = false,
    bool change_color = false,
    bool change_name = true,
    Countries cou2 = Countries.USSR)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddSubjectDipVector(gameState1, country, value, needParagraph, change_color, change_name, cou2)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      Dictionary<Countries, Country> republicsOfPlayer = CountryUtils.GetRepublicsOfPlayer(gameState2);
      if (cou2 != Countries.USSR)
        republicsOfPlayer.Remove(cou2);
      foreach (KeyValuePair<Countries, Country> keyValuePair in republicsOfPlayer)
        keyValuePair.Value.ForeignPolicyVector += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddPuppetRels(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    Countries country,
    bool change_name = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddPuppetRels(gameState1, value, country, change_name, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
      {
        if (c.Value.activeInGame)
        {
          Countries? puppetOf = c.Value.puppetOf;
          Countries countries = country;
          if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue)
            return c.Value.puppetType > Country.PuppetType.EqualState;
        }
        return false;
      })))
        keyValuePair.Value.RelationshipWithPlayer += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddPuppetDiplomacyVector(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    Countries country,
    bool change_name = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddPuppetDiplomacyVector(gameState1, value, country, change_name, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
      {
        if (c.Value.activeInGame)
        {
          Countries? puppetOf = c.Value.puppetOf;
          Countries countries = country;
          if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue)
            return c.Value.puppetType > Country.PuppetType.EqualState;
        }
        return false;
      })))
        keyValuePair.Value.ForeignPolicyVector += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddCountryMilitaryAllianceRels(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    Country.MilitaryAllianceType miltipe = Country.MilitaryAllianceType.None,
    bool needParagraph = false,
    bool change_color = false,
    Countries cou2 = Countries.USSR)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCountryMilitaryAllianceRels(gameState1, value, miltipe, change_color, needParagraph)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (miltipe == Country.MilitaryAllianceType.None)
        return;
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == miltipe && c.Key != cou2)))
        keyValuePair.Value.RelationshipWithPlayer += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddDiplomacyVectorOfMilitaryAlliance(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    Country.MilitaryAllianceType miltipe = Country.MilitaryAllianceType.None,
    bool needParagraph = false,
    bool change_color = false,
    Countries cou2 = Countries.USSR)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddDiplomacyVectorOfMilitaryAlliance(gameState1, value, miltipe, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (miltipe == Country.MilitaryAllianceType.None)
        return;
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == miltipe && c.Key != cou2)))
        keyValuePair.Value.ForeignPolicyVector += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddDiplomacyVectorOfEconomyAlliance(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    Country.EconomyAllianceType econType = Country.EconomyAllianceType.None,
    bool needParagraph = false,
    bool change_color = false,
    Countries cou2 = Countries.USSR)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCountryEconomyAllianceDiplomacyVector(gameState1, value, econType, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (econType == Country.EconomyAllianceType.None)
        return;
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == econType && c.Key != cou2)))
        keyValuePair.Value.ForeignPolicyVector += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddCountryEconomyAllianceRels(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    Country.EconomyAllianceType econtype = Country.EconomyAllianceType.None,
    bool needParagraph = false,
    bool change_color = false,
    Countries cou2 = Countries.USSR)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCountryEconomyAllianceRels(gameState1, value, econtype, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.economyAlliance == econtype && c.Key != cou2)))
        keyValuePair.Value.RelationshipWithPlayer += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddPLOPower(this UnitOfWork unitOfWork, GameState gameState1, int value)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      Country country = gameState1.countries[Countries.Israel];
      textFormatter.AddText($"{LanguageManager.inst["country_additionalDescription", "Israel0"]}: {value:+0.##;-0.##} ({LanguageManager.inst["country_additionalDescription", "nowLevel"]}: {country.additionalValues[0]})", "#C71585");
    }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.countries[Countries.Israel].additionalValues[0] += value));
    return unitOfWork;
  }

  public static UnitOfWork AddHamasPower(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      Country country = gameState1.countries[Countries.Israel];
      textFormatter.AddText($"{LanguageManager.inst["country_additionalDescription", "Israel1"]}: {value:+0.##;-0.##} ({LanguageManager.inst["country_additionalDescription", "nowLevel"]}: {country.additionalValues[1]})", "#C71585");
    }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.countries[Countries.Israel].additionalValues[1] += value));
    return unitOfWork;
  }

  public static UnitOfWork AddMilosevicPower(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      Country country = gameState1.countries[Countries.Yugoslavia].activeInGame ? gameState1.countries[Countries.Yugoslavia] : gameState1.countries[Countries.SecondYugoslavia];
      textFormatter.AddText($"{LanguageManager.inst["country_additionalDescription", "Yugoslavia0"]}: {value:+0.##;-0.##} ({LanguageManager.inst["country_additionalDescription", "nowLevel"]}: {country.additionalValues[0]})", "#C71585");
    }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => (gameState2.countries[Countries.Yugoslavia].activeInGame ? gameState2.countries[Countries.Yugoslavia] : gameState2.countries[Countries.SecondYugoslavia]).additionalValues[0] += value));
    return unitOfWork;
  }

  public static UnitOfWork AddSheshelPower(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      Country country = gameState1.countries[Countries.Yugoslavia].activeInGame ? gameState1.countries[Countries.Yugoslavia] : gameState1.countries[Countries.SecondYugoslavia];
      textFormatter.AddText($"{LanguageManager.inst["country_additionalDescription", "Yugoslavia1"]}: {value:+0.##;-0.##} ({LanguageManager.inst["country_additionalDescription", "nowLevel"]}: {country.additionalValues[1]})", "#C71585");
    }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => (gameState2.countries[Countries.Yugoslavia].activeInGame ? gameState2.countries[Countries.Yugoslavia] : gameState2.countries[Countries.SecondYugoslavia]).additionalValues[1] += value));
    return unitOfWork;
  }

  public static UnitOfWork AddYugoslavianLeftPower(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      Country country = gameState1.countries[Countries.SecondYugoslavia];
      textFormatter.AddText($"{LanguageManager.inst["country_additionalDescription", "SecondYugoslavia2"]}: {value:+0.##;-0.##} ({LanguageManager.inst["country_additionalDescription", "nowLevel"]}: {country.additionalValues[2]})", "#C71585");
    }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.countries[Countries.SecondYugoslavia].additionalValues[2] += value));
    return unitOfWork;
  }

  public static UnitOfWork AddYugoslavianDemocraticPower(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      Country country = gameState1.countries[Countries.SecondYugoslavia];
      textFormatter.AddText($"{LanguageManager.inst["country_additionalDescription", "SecondYugoslavia3"]}: {value:+0.##;-0.##} ({LanguageManager.inst["country_additionalDescription", "nowLevel"]}: {country.additionalValues[3]})", "#C71585");
    }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.countries[Countries.SecondYugoslavia].additionalValues[3] += value));
    return unitOfWork;
  }

  public static UnitOfWork AddOldYugoslavsPower(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      Country country = gameState1.countries[Countries.Yugoslavia];
      textFormatter.AddText($"{LanguageManager.inst["country_additionalDescription", "Yugoslavia2"]}: {value:+0.##;-0.##} ({LanguageManager.inst["country_additionalDescription", "nowLevel"]}: {country.additionalValues[2]})", "#C71585");
    }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.countries[Countries.Yugoslavia].additionalValues[2] += value));
    return unitOfWork;
  }

  public static UnitOfWork AddMilitaryYugoslavsPower(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      Country country = gameState1.countries[Countries.Yugoslavia];
      textFormatter.AddText($"{LanguageManager.inst["country_additionalDescription", "Yugoslavia3"]}: {value:+0.##;-0.##} ({LanguageManager.inst["country_additionalDescription", "nowLevel"]}: {country.additionalValues[3]})", "#C71585");
    }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.countries[Countries.Yugoslavia].additionalValues[3] += value));
    return unitOfWork;
  }

  public static UnitOfWork AddNewYugoslavsPower(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      Country country = gameState1.countries[Countries.Yugoslavia];
      textFormatter.AddText($"{LanguageManager.inst["country_additionalDescription", "Yugoslavia4"]}: {value:+0.##;-0.##} ({LanguageManager.inst["country_additionalDescription", "nowLevel"]}: {country.additionalValues[4]})", "#C71585");
    }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.countries[Countries.Yugoslavia].additionalValues[4] += value));
    return unitOfWork;
  }

  public static UnitOfWork AddFactionLegal(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Factions fac0,
    bool yes)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddFactionLegal(gameState1, fac0, yes)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.factionsStates[fac0].factionBanState = yes ? FactionState.FactionBanState.Legal : FactionState.FactionBanState.Banned));
    return unitOfWork;
  }

  public static UnitOfWork AddAchievementCondition(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int Id,
    int number,
    bool eqaul = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => AchievmentUtils.AddAchievementCondition(gameState2, Id, number, eqaul)));
    return unitOfWork;
  }

  public static UnitOfWork AddMonthsOfIllness(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Characters character,
    int months)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.characters[character].monthsOfIllness += months));
    return unitOfWork;
  }

  public static UnitOfWork AddFactionLoyalNum(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Factions fac0,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddFactionLoyalNum(gameState1, fac0, value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => PoliticUtils.ChangeLoyalByFaction(gameState2, fac0, value)));
    return unitOfWork;
  }

  public static UnitOfWork AddFactionLoyalNumByList(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    List<Factions> factions,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      string str1 = "";
      foreach (Factions faction in factions)
        str1 = $"{str1} {HighCouncilUtils.GetCurrentFactionName(gameState1, faction)}{","}";
      string str2 = str1.Remove(str1.Length - 1);
      textFormatter.AddText($"{LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState1) ? (factions.Count == 1 ? "FactionLoyalPlusNum" : "FactionLoyalPlus2") : (factions.Count == 1 ? "FactionLoyalPlus4" : "FactionLoyalPlus3")]}{str2}: {value:+0.##;-0.##}", (double) value >= 0.0 ? "#006400" : "#FF0000", needParagraph);
    }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (Factions faction in factions)
        PoliticUtils.ChangeLoyalByFaction(gameState2, faction, value);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddTwoFactionLoyalNum(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    Factions fac0,
    Factions fac1,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddTwoFactionLoyalNum(gameState1, value, fac0, fac1, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (Factions faction in new List<Factions>()
      {
        fac0,
        fac1
      })
        PoliticUtils.ChangeLoyalByFaction(gameState2, faction, value);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddThreeFactionLoyalNum(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddThreeFactionLoyalNum(gameState1, value, fac0, fac1, fac2, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (Factions faction in new List<Factions>()
      {
        fac0,
        fac1,
        fac2
      })
        PoliticUtils.ChangeLoyalByFaction(gameState2, faction, value);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddFourFactionLoyalNum(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    Factions fac3,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddFourFactionLoyalNum(gameState1, value, fac0, fac1, fac2, fac3, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (Factions faction in new List<Factions>()
      {
        fac0,
        fac1,
        fac2,
        fac3
      })
        PoliticUtils.ChangeLoyalByFaction(gameState2, faction, value);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddIncomeSource(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    bool yes,
    IncomeSource income = IncomeSource.Base,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddIncomeSource(gameState1, value, yes, income, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => { }));
    return unitOfWork;
  }

  public static UnitOfWork AddFiveFactionLoyalNum(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    Factions fac3,
    Factions fac4,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddFiveFactionLoyalNum(gameState1, value, fac0, fac1, fac2, fac3, fac4, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (Factions faction in new List<Factions>()
      {
        fac0,
        fac1,
        fac2,
        fac3,
        fac4
      })
        PoliticUtils.ChangeLoyalByFaction(gameState2, faction, value);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddSixFactionLoyalNum(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    Factions fac3,
    Factions fac4,
    Factions fac5,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddSixFactionLoyalNum(gameState1, value, fac0, fac1, fac2, fac3, fac4, fac5, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (Factions faction in new List<Factions>()
      {
        fac0,
        fac1,
        fac2,
        fac3,
        fac4,
        fac5
      })
        PoliticUtils.ChangeLoyalByFaction(gameState2, faction, value);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddFactionPowerNum(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Factions fac0,
    int value,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddFactionPowerNum(gameState1, fac0, (float) value, needParagraph)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.parliamentState[(int) fac0] += value));
    return unitOfWork;
  }

  public static UnitOfWork AddTranserFactionPowerNum(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Factions fac0,
    Factions fac1,
    int value,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddFactionPowerNum(gameState1, fac0, (float) value, needParagraph)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.parliamentState.TransformFromTo(fac0, fac1, value)));
    return unitOfWork;
  }

  public static UnitOfWork AddFactionPowerNumByList(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value,
    List<Factions> factions)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      string str1 = "";
      foreach (Factions faction in factions)
        str1 = $"{str1} {HighCouncilUtils.GetCurrentFactionName(gameState1, faction)}{","}";
      string str2 = str1.Remove(str1.Length - 1);
      textFormatter.AddText($"{LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState1) ? (factions.Count == 1 ? "FactionsUpOneParty" : "FactionsUpOneParty0") : (factions.Count == 1 ? "FactionsUpManyParty" : "FactionsUpManyParty0")]}{str2}: {value:+0.##;-0.##}", "#C71585");
    }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (int faction in factions)
        gameState2.parliamentState[faction] += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddTwoFactionPowerNum(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value,
    Factions fac0,
    Factions fac1,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddTwoFactionPowerNum(gameState1, (float) value, fac0, fac1, needParagraph)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (int i in new List<Factions>() { fac0, fac1 })
        gameState2.parliamentState[i] += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddThreeFactionPowerNum(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddThreeFactionPowerNum(gameState1, (float) value, fac0, fac1, fac2, needParagraph)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (int i in new List<Factions>()
      {
        fac0,
        fac1,
        fac2
      })
        gameState2.parliamentState[i] += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddFourFactionPowerNum(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    Factions fac3,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddFourFactionPowerNum(gameState1, (float) value, fac0, fac1, fac2, fac3, needParagraph)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (int i in new List<Factions>()
      {
        fac0,
        fac1,
        fac2,
        fac3
      })
        gameState2.parliamentState[i] += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddFiveFactionPowerNum(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    Factions fac3,
    Factions fac4,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddFiveFactionPowerNum(gameState1, (float) value, fac0, fac1, fac2, fac3, fac4, needParagraph)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (int i in new List<Factions>()
      {
        fac0,
        fac1,
        fac2,
        fac3,
        fac4
      })
        gameState2.parliamentState[i] += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddSixFactionPowerNum(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    Factions fac3,
    Factions fac4,
    Factions fac5,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddSixFactionPowerNum(gameState1, (float) value, fac0, fac1, fac2, fac3, fac4, fac5, needParagraph)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (int i in new List<Factions>()
      {
        fac0,
        fac1,
        fac2,
        fac3,
        fac4,
        fac5
      })
        gameState2.parliamentState[i] += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddPowerOfPoliticByFaction(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Factions fac0,
    float value,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddFactionPoliticalPower(gameState1, fac0, value, needParagraph, true)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => PoliticUtils.ChangePoliticianPowerByFaction(gameState2, fac0, value)));
    return unitOfWork;
  }

  public static UnitOfWork AddPowerOfPoliticByFactionByList(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value,
    List<Factions> factions)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      string str1 = "";
      foreach (Factions faction in factions)
        str1 = $"{str1} {HighCouncilUtils.GetCurrentFactionName(gameState1, faction)}{","}";
      string str2 = str1.Remove(str1.Length - 1);
      textFormatter.AddText($"{LanguageManager.inst["conditions", DoctrineUtils.IsOneParty(gameState1) ? $"FactionPoliticalPower{(factions.Count == 1 ? 0 : 2)}" : $"FactionPoliticalPower{(factions.Count == 1 ? 1 : 3)}"]}{str2}: {value:+0.##;-0.##}", "#C71585");
    }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (Factions faction in factions)
        PoliticUtils.ChangePoliticianPowerByFaction(gameState2, faction, (float) value);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddPowerOfPoliticByTwoFaction(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value,
    Factions fac0,
    Factions fac1,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddTwoFactionPowerNum(gameState1, (float) value, fac0, fac1, needParagraph, true)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (Factions faction in new List<Factions>()
      {
        fac0,
        fac1
      })
        PoliticUtils.ChangePoliticianPowerByFaction(gameState2, faction, (float) value);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddPowerOfPoliticByThreeFaction(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddThreeFactionPowerNum(gameState1, (float) value, fac0, fac1, fac2, needParagraph, true)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (Factions faction in new List<Factions>()
      {
        fac0,
        fac1,
        fac2
      })
        PoliticUtils.ChangePoliticianPowerByFaction(gameState2, faction, (float) value);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddPowerOfPoliticByFourFaction(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    Factions fac3,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddFourFactionPowerNum(gameState1, (float) value, fac0, fac1, fac2, fac3, needParagraph, true)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (Factions faction in new List<Factions>()
      {
        fac0,
        fac1,
        fac2,
        fac3
      })
        PoliticUtils.ChangePoliticianPowerByFaction(gameState2, faction, (float) value);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddPowerOfPoliticByFiveFaction(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    Factions fac3,
    Factions fac4,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddFiveFactionPowerNum(gameState1, (float) value, fac0, fac1, fac2, fac3, fac4, needParagraph, true)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (Factions faction in new List<Factions>()
      {
        fac0,
        fac1,
        fac2,
        fac3,
        fac4
      })
        PoliticUtils.ChangePoliticianPowerByFaction(gameState2, faction, (float) value);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddPowerOfPoliticBySixFaction(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value,
    Factions fac0,
    Factions fac1,
    Factions fac2,
    Factions fac3,
    Factions fac4,
    Factions fac5,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddSixFactionPowerNum(gameState1, (float) value, fac0, fac1, fac2, fac3, fac4, fac5, needParagraph, true)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (Factions faction in new List<Factions>()
      {
        fac0,
        fac1,
        fac2,
        fac3,
        fac4,
        fac5
      })
        PoliticUtils.ChangePoliticianPowerByFaction(gameState2, faction, (float) value);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddMinisterLoyalty(
    this UnitOfWork unitOfWork,
    float value,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddMinisterLoyalty(value, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pos => gameState.politicPositions[pos.Key].HasValue)))
        keyValuePair.Value.RelationsToPlayer += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddTraitPoliticLoyality(
    this UnitOfWork unitOfWork,
    float value,
    Traits trait,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddTraitPoliticLoyality(value, trait, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => PoliticUtils.ChangeLoyalByTrait(gameState, trait, value)));
    return unitOfWork;
  }

  public static UnitOfWork AddTraitPoliticPower(
    this UnitOfWork unitOfWork,
    float value,
    Traits trait,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddTraitPoliticPower(value, trait, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => PoliticUtils.ChangePoliticalPowerByTrait(gameState, trait, value)));
    return unitOfWork;
  }

  public static UnitOfWork AddTraitPoliticPowerByList(
    this UnitOfWork unitOfWork,
    float value,
    List<Traits> trait)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      string str1 = "";
      foreach (Traits traits in trait)
        str1 = $"{str1} {LanguageManager.inst["trait_titles", $"trait{(int) traits}"]}{","}";
      string str2 = str1.Remove(str1.Length - 1);
      textFormatter.AddText($"{LanguageManager.inst["conditions", $"AddManyTraitPoliticPower{(trait.Count<Traits>() == 1 ? 0 : 1)}"]}{str2}: {value:+0.##;-0.##}", "#C71585");
    }), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) =>
    {
      foreach (Traits trait1 in trait)
        PoliticUtils.ChangePoliticalPowerByTrait(gameState, trait1, value);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddTraitPoliticLoyalityByList(
    this UnitOfWork unitOfWork,
    float value,
    List<Traits> trait,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      string str1 = "";
      foreach (Traits traits in trait)
        str1 = $"{str1} {LanguageManager.inst["trait_titles", $"trait{(int) traits}"]}{","}";
      string str2 = str1.Remove(str1.Length - 1);
      textFormatter.AddText($"{LanguageManager.inst["conditions", $"AddManyTraitPoliticLoyality{(trait.Count<Traits>() == 1 ? 0 : 1)}"]}{str2}: {value:+0.##;-0.##}", (double) value >= 0.0 ? "#006400" : "#FF0000", needParagraph);
    }), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) =>
    {
      foreach (Traits trait1 in trait)
        PoliticUtils.ChangeLoyalByTrait(gameState, trait1, value);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddPoliticLoyalty(
    this UnitOfWork unitOfWork,
    int value,
    Characters character,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddPoliticLoyality(value, character, needParagraph)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.characters[character].RelationsToPlayer += (float) value));
    return unitOfWork;
  }

  public static UnitOfWork AddDeleteCharacter(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Characters character,
    bool yes)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddDeleteCharacter(gameState1, character, yes)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (!yes)
      {
        PoliticUtils.RemovePolitician(gameState2, character);
        gameState2.characters[character].status = CharacterInfo.PoliticStatus.NotPresented;
      }
      else
        PoliticUtils.RemovePolitician(gameState2, character);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddCharacterTrait(
    this UnitOfWork unitOfWork,
    Characters character,
    Traits trait,
    bool yes,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCharacterTrait(character, trait, yes, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) =>
    {
      if (!yes)
        gameState.characters[character].traits.Remove(trait);
      else
        gameState.characters[character].traits.Add(trait);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddPoliticPower(
    this UnitOfWork unitOfWork,
    int value,
    Characters character)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddPoliticPower(value, character)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => gameState.characters[character].Power += (float) value));
    return unitOfWork;
  }

  public static UnitOfWork AddSubjectPoliticLoyality(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    Countries country,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddSubjectPoliticLoyality(gameState1, value, country, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState2.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Value.homeLand == country && gameState2.countries[country].activeInGame)))
        keyValuePair.Value.RelationsToPlayer += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddSubjectPoliticPower(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    Countries country,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddSubjectPoliticPower(gameState1, value, country, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState2.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Value.homeLand == country && gameState2.countries[country].activeInGame)))
        keyValuePair.Value.Power += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddAllSubjectPoliticLoyality(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    Countries country,
    bool needParagraph = false,
    bool change_color = false,
    Countries cou2 = Countries.USSR)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddAllSubjectPoliticLoyality(gameState1, value, country, needParagraph, change_color, cou2)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState2.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Value.homeLand != cou2 && gameState2.countries[country].activeInGame)))
        keyValuePair.Value.RelationsToPlayer += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddAllSubjectPoliticPower(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    float value,
    Countries country,
    bool needParagraph = false,
    bool change_color = false,
    Countries cou2 = Countries.USSR)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddAllSubjectPoliticPower(gameState1, value, country, needParagraph, change_color, cou2)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState2.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Value.homeLand != cou2 && gameState2.countries[country].activeInGame)))
        keyValuePair.Value.Power += value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddCharacterTakesPost(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Characters character,
    PoliticPosition position,
    bool yes)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCharacterTakesPost(gameState1, character, position, yes)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (yes)
        gameState2.politicPositions[character] = new PoliticPosition?(position);
      else
        gameState2.politicPositions[character] = new PoliticPosition?();
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddPolitburoCharacter(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Characters character,
    bool yes)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddPolitburoCharacter(gameState1, character, yes)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (yes)
        gameState2.politBuro.Add(character);
      else
        gameState2.politBuro.Remove(character);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddCharacter(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Characters character,
    bool yes = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCharacter(gameState1, character)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      List<Characters> pol = PoliticUtils.GetWeakPoliticians(gameState2, 1);
      gameState2.characters[pol[0]].status = CharacterInfo.PoliticStatus.NotPresented;
      gameState2.politicPositions[pol[0]] = new PoliticPosition?();
      foreach (KeyValuePair<Wars, WarInfo> keyValuePair in gameState2.currentWars.Where<KeyValuePair<Wars, WarInfo>>((Func<KeyValuePair<Wars, WarInfo>, bool>) (w =>
      {
        Characters? playersAdvisor = w.Value.playersAdvisor;
        Characters characters = pol[0];
        return playersAdvisor.GetValueOrDefault() == characters & playersAdvisor.HasValue;
      })))
        keyValuePair.Value.playersAdvisor = new Characters?();
      foreach (ConspiracyInfo conspiracyInfo in gameState2.conspiracies.Where<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (c => c.members.Contains(pol[0]))))
        conspiracyInfo.members.Remove(pol[0]);
      gameState2.characters[character].status = CharacterInfo.PoliticStatus.Alive;
    }));
    return unitOfWork;
  }

  public static UnitOfWork ChangeDoctrineToOnePoint(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    DoctrineType doctrine,
    bool higher,
    AbstractDoctrine.DoctrineBranchType branch = AbstractDoctrine.DoctrineBranchType.Central)
  {
    DoctrineState cringe = DoctrineUtils.SetSpecialSubDoctrineState(gameState1, doctrine, higher, branch);
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.ChangeDoctrineToOnePoint(gameState1, doctrine, higher, branch)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => DoctrineUtils.ChangeDoctrine(gameState2, doctrine, cringe.number, cringe.branch)));
    return unitOfWork;
  }

  public static UnitOfWork AddChangeDoctrine(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    DoctrineType doctrine,
    AbstractDoctrine.DoctrineBranchType branch,
    int number,
    int days = 0)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddChangeDoctrine(gameState1, doctrine, branch, number)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      DoctrineUtils.ChangeDoctrine(gameState2, doctrine, number, branch);
      if (days <= 0)
        return;
      gameState2.AddDoctrineBlocking(doctrine, TimeSpan.FromDays((double) days));
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddActiveModifies(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int num,
    bool yes,
    bool time = false,
    int month = 0,
    int level = 0,
    float progressToNextLevel = 0.0f,
    bool change_color = false,
    bool noText = false,
    string addText = null)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      if (noText)
        return;
      textFormatter.AddActiveModifies(gameState1, num, yes, time, month, change_color, addText);
    }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (yes)
      {
        if (gameState2.activeModificators.ContainsKey(num))
          return;
        gameState2.activeModificators.Add(num, new ModificatorState()
        {
          level = level,
          progressToNextLevel = progressToNextLevel
        });
        if (!time)
          return;
        gameState2.activeModificators[num].endingDate = new DateTime?(gameState2.date.AddMonths(month));
      }
      else
      {
        if (!gameState2.activeModificators.ContainsKey(num))
          return;
        gameState2.activeModificators.Remove(num);
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddChangeModifies(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int num,
    int level,
    bool time = false,
    int month = 0,
    float progressToNextLevel = 0.0f,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddChangeModifies(gameState1, num, level, time, month, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (!gameState2.activeModificators.ContainsKey(num))
      {
        gameState2.activeModificators.Add(num, new ModificatorState()
        {
          level = level,
          progressToNextLevel = progressToNextLevel
        });
        if (!time)
          return;
        gameState2.activeModificators[num].endingDate = new DateTime?(gameState2.date.AddMonths(month));
      }
      else
      {
        gameState2.activeModificators[num].level = level;
        gameState2.activeModificators[num].progressToNextLevel = progressToNextLevel;
        if (!time)
          return;
        gameState2.activeModificators[num].endingDate = new DateTime?(gameState2.date.AddMonths(month));
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddLevelModifies(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int num,
    int value,
    bool change_color = false,
    string addedColor = null)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddLevelModifies(gameState1, num, value, change_color, addedColor = (string) null)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (!gameState2.activeModificators.ContainsKey(num))
        return;
      gameState2.activeModificators[num].level += value;
      gameState2.activeModificators[num].progressToNextLevel += (float) (value * 10);
      gameState2.activeModificators[num].lastProgressToNextLevel += (float) (value * 10);
    }));
    return unitOfWork;
  }

  public static UnitOfWork StartWar(
    this UnitOfWork unitOfWork,
    Wars war,
    bool yes,
    WarInfo warInfo = null,
    WarEndingInfo warEndingInfo = null)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.StartWar(war, yes)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) =>
    {
      if (yes)
      {
        gameState.currentWars.Add(war, warInfo);
      }
      else
      {
        if (!gameState.currentWars.ContainsKey(war))
          return;
        if (warEndingInfo != null)
          gameState.endedWars.Add(war, warEndingInfo);
        gameState.currentWars.Remove(war);
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddBlockWarButton(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Wars war,
    WarButtonsTypes buttonType,
    int years)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      if (!gameState1.currentWars.ContainsKey(war))
        return;
      textFormatter.AddBlockWarButton(gameState1, war, buttonType, years);
    }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (!gameState2.currentWars.ContainsKey(war))
        return;
      DateTime date = gameState2.date;
      gameState2.currentWars[Wars.AfganWar].activateButtons.Remove(buttonType);
      if (buttonType == WarButtonsTypes.IntroduceTroops)
      {
        if (gameState2.countries[gameState2.currentWars[war].secondSideMapCountry].hasBase == Country.BasesType.Soviet && gameState2.playerCountry == Countries.USSR)
          gameState2.countries[gameState2.currentWars[war].secondSideMapCountry].hasBase = Country.BasesType.None;
        if (gameState2.countries[gameState2.currentWars[war].firstSideMapCountry].hasBase == Country.BasesType.Soviet && gameState2.playerCountry == Countries.USSR)
          gameState2.countries[gameState2.currentWars[war].firstSideMapCountry].hasBase = Country.BasesType.None;
      }
      if (gameState2.currentWars[war].dateEndButtons.ContainsKey(buttonType))
        gameState2.currentWars[war].dateEndButtons[buttonType] = gameState2.currentWars[war].dateEndButtons[buttonType].AddYears(years);
      else
        gameState2.currentWars[war].dateEndButtons.Add(buttonType, date.AddYears(years));
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddWarFactionLoyalty(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value,
    Wars war,
    int subSide,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddWarFactionLoyalty(gameState1, (float) value, war, subSide, needParagraph)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      int num = subSide == 1 ? value : -value;
      WarInfo currentWar = gameState2.currentWars[war];
      if (currentWar.PlayersSide(gameState2).Value == 1)
        currentWar.FirstSideBalance += num;
      else
        currentWar.SecondSideBalance -= num;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddWarSupportFaction(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Wars war,
    int side,
    int subside)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddWarSupportFaction(gameState1, war, subside)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      WarInfo currentWar = gameState2.currentWars[war];
      if (side != 1)
        return;
      currentWar.FirstSideBalance = 1;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddWarMorale(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value,
    Wars war,
    int side)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddWarMorale(gameState1, (float) value, war, side)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      WarInfo currentWar = gameState2.currentWars[war];
      if (side == 1)
      {
        foreach (WarInfo.WarSectorInfo sector in currentWar.sectors)
          sector.FirstSideMorale += (float) value;
      }
      else
      {
        foreach (WarInfo.WarSectorInfo sector in currentWar.sectors)
          sector.SecondSideMorale += (float) value;
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddWarMoraleToOurSide(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value,
    Wars war,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddWarMoraleToOurSide(gameState1, (float) value, war, needParagraph)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.currentWars[war].AddOurSideSectorsMorale(gameState2, (float) value)));
    return unitOfWork;
  }

  public static UnitOfWork AddWarMoraleToEnemySide(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value,
    Wars war,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddWarMoraleToEnemySide(gameState1, (float) value, war, needParagraph)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.currentWars[war].AddEnemySideSectorsMorale(gameState2, (float) value)));
    return unitOfWork;
  }

  public static UnitOfWork AddWarControlToAllRegions(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value,
    Wars war,
    int side,
    bool needParagraph = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddWarControlToAllRegions(gameState1, (float) value, war, side, needParagraph)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (WarInfo.WarSectorInfo sector in gameState2.currentWars[war].sectors)
        sector.Control += side == 1 ? (float) -value : (float) value;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddWarControlToAllRegions(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    int value,
    Wars war,
    int side,
    int[] sectors)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddWarControlToAllRegions(gameState1, (float) value, war, side)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      WarInfo currentWar = gameState2.currentWars[war];
      for (int index = 0; index < currentWar.sectors.Length; ++index)
      {
        if (((IEnumerable<int>) sectors).Contains<int>(index))
          currentWar.sectors[index].Control += side == 1 ? (float) -value : (float) value;
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddWarSide(
    this UnitOfWork unitOfWork,
    GameState gameState1,
    Countries country,
    Wars war,
    int side,
    bool yes = false,
    bool change_name = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddWarSide(gameState1, country, war, side, yes, change_name)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      WarInfo currentWar = gameState2.currentWars[war];
      if (yes)
      {
        if (side == 1)
          currentWar.firstSideSupporters.Add(country);
        else
          currentWar.secondSideSupporters.Add(country);
      }
      else if (side == 1)
        currentWar.firstSideSupporters.Remove(country);
      else
        currentWar.secondSideSupporters.Remove(country);
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddBadEnding(this UnitOfWork unitOfWork, int num, int? var = null)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", "events18Adds3"], "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => EndingsManager.inst.ExecuteEnding(num, gameState)));
    return unitOfWork;
  }

  public static UnitOfWork AddActiveEvent(
    this UnitOfWork unitOfWork,
    string name,
    int num,
    bool yes = true,
    string addColor = null,
    bool shouldNotConditionsBeCheckedAfterItsAdded = true)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddActiveEvent(name, color: addColor)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => EventManager.inst.ProccessEventImmediately(gameState, num, yes, shouldNotConditionsBeCheckedAfterItsAdded)));
    return unitOfWork;
  }

  public static UnitOfWork AddEventTimerWithoutText(
    this UnitOfWork unitOfWork,
    int Id,
    int Month = 0,
    int choice = 0,
    int variat = 0)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) =>
    {
      if (!gameState.eventsDone.ContainsKey(Id))
      {
        gameState.eventsDone.Add(Id, new EventCompletionState(choice, variat, gameState.date.AddMonths(Month), gameState.date));
      }
      else
      {
        gameState.eventsDone.Remove(Id);
        gameState.eventsDone.Add(Id, new EventCompletionState(choice, variat, gameState.date.AddMonths(Month), gameState.date));
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddCoutnryName(
    this UnitOfWork unitOfWork,
    Countries country,
    Country.GovernmentType governmentType)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddCoutnryName(country, governmentType)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => { }));
    return unitOfWork;
  }

  public static UnitOfWork AddDecisionAvailable(this UnitOfWork unitOfWork, int num, bool color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddDecisionAvailable(num, color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => { }));
    return unitOfWork;
  }

  public static UnitOfWork AddUseAnswerOption(this UnitOfWork unitOfWork, int Id, int answer)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      Dictionary<int, EventAnswerState> dictionary;
      if (!GameStateManager.inst.GameState.eventIdToChosenOptions.TryGetValue(Id, out dictionary) || !dictionary.ContainsKey(answer))
        return;
      textFormatter.AddText(string.Format(LanguageManager.inst["conditions", "AnswerUsesLeftDecision"], (object) (GameStateManager.inst.GameState.eventIdToChosenOptions[Id][answer].usesLeft > 0 ? GameStateManager.inst.GameState.eventIdToChosenOptions[Id][answer].usesLeft - 1 : 0)), "#FF0000");
    }), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) =>
    {
      Dictionary<int, EventAnswerState> dictionary;
      if (!gameState.eventIdToChosenOptions.TryGetValue(Id, out dictionary) || !dictionary.ContainsKey(answer))
        return;
      --gameState.eventIdToChosenOptions[Id][answer].usesLeft;
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddDecisionComplete(
    this UnitOfWork unitOfWork,
    int decision,
    bool yes = true,
    bool needParagraph = false,
    bool change_color = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddDecisionComplete(decision, yes, needParagraph, change_color)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) =>
    {
      if (yes)
      {
        if (gameState.acceptedDecisions.Contains(decision))
          return;
        gameState.activeDecisions.Remove(decision);
        gameState.acceptedDecisions.Add(decision);
      }
      else
      {
        if (!gameState.acceptedDecisions.Contains(decision))
          return;
        gameState.acceptedDecisions.Remove(decision);
      }
    }));
    return unitOfWork;
  }

  public static UnitOfWork AddText(
    this UnitOfWork unitOfWork,
    string text,
    string color = "",
    bool needParagraph = false,
    bool notNeedLine = false)
  {
    unitOfWork.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(text, color, needParagraph, notNeedLine)), (Action<GameState, GameRules, GameScenario>) ((gameState, gameRules, gameScenario) => { }));
    return unitOfWork;
  }
}
