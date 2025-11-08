using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(145)]
public class Event145 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 124,
    startDate = new DateTime(1988, 11, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private string text = "";

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    Country country = gameState.countries[Countries.Kazakhstan];
    if (!this.IfThisEventWasEverDone(gameState) && !gameState.activeModificators.ContainsKey(97))
    {
      if ((double) ((IEnumerable<float>) new float[5]
      {
        100f - country.ForeignPolicyVector,
        100f - country.RelationshipWithPlayer,
        gameState.RadicalsPower,
        gameState.LiberalizationLevel,
        100f - gameState.SpecialServices
      }).Average() > 20.0)
        return gameState.countries[Countries.Kazakhstan].puppetType > Country.PuppetType.PuppetOtherState || !gameState.eventsDone.ContainsKey(108) || gameState.eventsDone[108].choice != 5;
    }
    return false;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = gameState.countries[Countries.DDR].activeInGame ? 7 : 6;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
    if (gameState.countries[Countries.Kazakhstan].activeInGame && gameState.countries[Countries.Kazakhstan].puppetType < Country.PuppetType.PuppetOtherState)
      eventDrawInfo.eventDesc += LanguageManager.inst["events", $"events{this.Id}Adds0"];
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) CountryUtils.GetCountryName(gameState, gameState.countries[Countries.UnitedGermany].activeInGame ? Countries.UnitedGermany : Countries.FRG, true));
      switch (index)
      {
        case 0:
          conditionsFormatterArray[index].HasFactionsDominateByList(gameState, new HashSet<Factions>()
          {
            Factions.SocialPatriot,
            Factions.Conservative,
            Factions.NeoStalinist,
            Factions.NationalLiberal
          }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
          conditionsFormatterArray[index].AddReserveCondition(gameState, 15, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          if (gameState.countries[Countries.UnitedGermany].activeInGame)
            unitOfWorkArray[index].AddCountryRelations(gameState, 10f, Countries.UnitedGermany, change_name: true);
          if (gameState.countries[Countries.DDR].activeInGame)
            unitOfWorkArray[index].AddCountryRelations(gameState, 10f, Countries.DDR, change_name: true);
          if (gameState.countries[Countries.FRG].activeInGame)
            unitOfWorkArray[index].AddCountryRelations(gameState, 10f, Countries.FRG, change_name: true);
          unitOfWorkArray[index].AddFreedomLevel(10f).AddLiberalizationLevel(5f).AddRadicalsPower(-10f).AddUnityLevel(-5f).AddHousingLevel(-5f).AddEmploymentLevel(-5f).AddReserveAction(-15).AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.Conservative,
            Factions.NeoStalinist,
            Factions.NationalLiberal
          });
          if (gameState.countries[Countries.Kazakhstan].activeInGame)
          {
            unitOfWorkArray[index].AddCountryRelations(gameState, -10f, Countries.Kazakhstan, change_name: true);
            break;
          }
          break;
        case 1:
          conditionsFormatterArray[index].HasFactionsDominateByList(gameState, new HashSet<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.NationalLiberal
          }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
          conditionsFormatterArray[index].AddReserveCondition(gameState, 10, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatterArray[index].AddCountryIsInOurCountryCondition(gameState, Countries.Kazakhstan, true);
          if (gameState.countries[Countries.UnitedGermany].activeInGame)
            unitOfWorkArray[index].AddCountryRelations(gameState, 5f, Countries.UnitedGermany, change_name: true);
          if (gameState.countries[Countries.DDR].activeInGame)
            unitOfWorkArray[index].AddCountryRelations(gameState, 5f, Countries.DDR, change_name: true);
          if (gameState.countries[Countries.FRG].activeInGame)
            unitOfWorkArray[index].AddCountryRelations(gameState, 5f, Countries.FRG, change_name: true);
          unitOfWorkArray[index].AddFreedomLevel(5f).AddLiberalizationLevel(5f).AddRadicalsPower(-5f).AddUnityLevel(-2f).AddReserveAction(-10).AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.NationalLiberal
          });
          break;
        case 2:
          conditionsFormatterArray[index].HasFactionsDominateByList(gameState, new HashSet<Factions>()
          {
            Factions.Reformist,
            Factions.NeoTrotskyist,
            Factions.LiberalDemocracy
          }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
          conditionsFormatterArray[index].AddKGBLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatterArray[index].AddKGBPowerCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          if (gameState.countries[Countries.UnitedGermany].activeInGame)
            unitOfWorkArray[index].AddCountryRelations(gameState, -10f, Countries.UnitedGermany, change_name: true);
          if (gameState.countries[Countries.DDR].activeInGame)
            unitOfWorkArray[index].AddCountryRelations(gameState, -10f, Countries.DDR, change_name: true);
          if (gameState.countries[Countries.FRG].activeInGame)
            unitOfWorkArray[index].AddCountryRelations(gameState, -10f, Countries.FRG, change_name: true);
          unitOfWorkArray[index].AddFreedomLevel(-5f).AddLiberalizationLevel(-15f).AddRadicalsPower(-15f).AddUnityLevel(-10f).AddPoliticalPower(-50f).AddSpecialServices(-10f).AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
          {
            Factions.Reformist,
            Factions.NeoTrotskyist,
            Factions.LiberalDemocracy
          });
          if (gameState.doctrines[DoctrineType.MigrationPolicy].branch != AbstractDoctrine.DoctrineBranchType.TopLeft && gameState.doctrines[DoctrineType.MigrationPolicy].branch != AbstractDoctrine.DoctrineBranchType.TopRight)
          {
            unitOfWorkArray[index].AddEducationAccess(-10f).AddEducation(-10f).AddEmploymentLevel(-10f).AddHousingLevel(5f).AddSelfFulfillment(-5f);
            this.text += LanguageManager.inst["events", $"events{this.Id}Adds1"];
            break;
          }
          break;
        case 3:
          conditionsFormatterArray[index].AddPoliticalPowerCondition(gameState, 70, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState, 5, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBLoyalCondition(gameState, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray[index].AddLiberalizationLevel(-5f).AddRadicalsPower(-5f).AddUnityLevel(5f).AddReserveAction(-10).AddPoliticalPower(-50f).AddSpecialServices(-5f);
          break;
        case 4:
          unitOfWorkArray[index].AddRadicalsPower(5f).AddLiberalizationLevel(5f).AddUnityLevel(-10f);
          if (gameState.countries[Countries.UnitedGermany].activeInGame)
            unitOfWorkArray[index].AddCountryRelations(gameState, -10f, Countries.UnitedGermany, change_name: true);
          if (gameState.countries[Countries.DDR].activeInGame)
            unitOfWorkArray[index].AddCountryRelations(gameState, -10f, Countries.DDR, change_name: true);
          if (gameState.countries[Countries.FRG].activeInGame)
            unitOfWorkArray[index].AddCountryRelations(gameState, -10f, Countries.FRG, change_name: true);
          if (gameState.doctrines[DoctrineType.MigrationPolicy].branch != AbstractDoctrine.DoctrineBranchType.TopLeft && gameState.doctrines[DoctrineType.MigrationPolicy].branch != AbstractDoctrine.DoctrineBranchType.TopRight)
          {
            this.text += LanguageManager.inst["events", $"events{this.Id}Adds1"];
            unitOfWorkArray[index].AddEducationAccess(-10f).AddEducation(-10f).AddEmploymentLevel(-10f).AddHousingLevel(5f).AddSelfFulfillment(-5f);
            break;
          }
          break;
        case 5:
          conditionsFormatterArray[index].HasFactionsDominateByList(gameState, new HashSet<Factions>()
          {
            Factions.SocialPatriot,
            Factions.Conservative,
            Factions.NeoStalinist,
            Factions.NationalLiberal
          }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
          Countries key = Countries.FRG;
          if (gameState.countries[Countries.UnitedGermany].activeInGame)
          {
            key = Countries.UnitedGermany;
            unitOfWorkArray[index].AddCountryRelations(gameState, 10f, Countries.UnitedGermany, change_name: true);
          }
          else if (gameState.countries[Countries.FRG].activeInGame)
            unitOfWorkArray[index].AddCountryRelations(gameState, 10f, Countries.FRG, change_name: true);
          if (gameState.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.TopLeft && gameState.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.TopRight)
          {
            if (gameState.countries[key].economyAlliance != gameState.countries[Countries.USSR].economyAlliance)
              unitOfWorkArray[index].AddChangeDoctrine(gameState, DoctrineType.MigrationPolicy, AbstractDoctrine.DoctrineBranchType.Central, 0);
            else if (gameState.doctrines[DoctrineType.MigrationPolicy].branch != AbstractDoctrine.DoctrineBranchType.TopRight || gameState.doctrines[DoctrineType.MigrationPolicy].number != 0)
              unitOfWorkArray[index].AddChangeDoctrine(gameState, DoctrineType.MigrationPolicy, AbstractDoctrine.DoctrineBranchType.TopRight, 1);
          }
          unitOfWorkArray[index].AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.Conservative,
            Factions.NeoStalinist,
            Factions.NationalLiberal
          });
          if (gameState.countries[Countries.Kazakhstan].activeInGame)
            unitOfWorkArray[index].AddCountryRelations(gameState, -10f, Countries.Kazakhstan, change_name: true);
          unitOfWorkArray[index].AddEducationAccess(-10f).AddEducation(-10f).AddLightIndustryEffectiveness(-10f).AddHeavyIndustryEffectiveness(-10f).AddServicesEffectiveness(-10f).AddAgroEffectiveness(-10f).AddEmploymentLevel(-10f).AddHousingLevel(5f).AddSelfFulfillment(-5f);
          break;
        case 6:
          if (gameState.countries[Countries.USSR].economyAlliance != Country.EconomyAllianceType.None)
            conditionsFormatterArray[index].AddEconomyAllianceCondition(gameState, Countries.DDR, true, gameState.countries[Countries.USSR].economyAlliance);
          conditionsFormatterArray[index].AddCheckCountry(gameState, Countries.DDR, true, true);
          Countries countries = Countries.DDR;
          if (gameState.countries[Countries.UnitedGermany].activeInGame)
            countries = Countries.UnitedGermany;
          unitOfWorkArray[index].AddCountryRelations(gameState, 10f, countries, change_name: true);
          unitOfWorkArray[index].AddCountryRelations(gameState, 10f, Countries.FRG, change_name: true);
          if (gameState.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.TopLeft && gameState.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.TopRight)
          {
            if (gameState.countries[countries].economyAlliance != gameState.countries[Countries.USSR].economyAlliance)
              unitOfWorkArray[index].AddChangeDoctrine(gameState, DoctrineType.MigrationPolicy, AbstractDoctrine.DoctrineBranchType.Central, 0);
            else if (gameState.doctrines[DoctrineType.MigrationPolicy].branch != AbstractDoctrine.DoctrineBranchType.TopRight || gameState.doctrines[DoctrineType.MigrationPolicy].number != 0)
              unitOfWorkArray[index].AddChangeDoctrine(gameState, DoctrineType.MigrationPolicy, AbstractDoctrine.DoctrineBranchType.TopRight, 1);
          }
          unitOfWorkArray[index].AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.Conservative,
            Factions.NeoStalinist,
            Factions.NationalLiberal
          });
          if (gameState.countries[Countries.Kazakhstan].activeInGame)
            unitOfWorkArray[index].AddCountryRelations(gameState, -10f, Countries.Kazakhstan, change_name: true);
          unitOfWorkArray[index].AddEducationAccess(-10f).AddEducation(-10f).AddLightIndustryEffectiveness(-10f).AddHeavyIndustryEffectiveness(-10f).AddServicesEffectiveness(-10f).AddAgroEffectiveness(-10f).AddEmploymentLevel(-10f).AddHousingLevel(5f).AddSelfFulfillment(-5f);
          break;
      }
    }
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index != 4)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
        if (!conditionsFormatterArray[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
      ref string local = ref eventDrawInfo.optionsNamesAlt[index];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    Countries country1 = gameState.countries[Countries.UnitedGermany].activeInGame ? Countries.UnitedGermany : Countries.FRG;
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) HighCouncilUtils.GetOfficialParliamentName(gameState), (object) CountryUtils.GetCountryName(gameState, country1, true), (object) CountryUtils.GetCountryName(gameState, Countries.DDR, true), (object) this.text);
  }
}
