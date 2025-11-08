using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(106)]
public class Event106 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 183,
    startDate = new DateTime(1992, 10, 5),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return gameState.countries[Countries.USA].activeInGame && !this.IfThisEventWasEverDone(gameState) && gameState.doctrines[DoctrineType.RelationToReligion].branch != AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.RelationToReligion].branch != 0;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 3;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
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
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    if (gameState.doctrines[DoctrineType.RelationToReligion].number < 1)
    {
      unitOfWorkArray[0].ChangeDoctrineToOnePoint(gameState, DoctrineType.RelationToReligion, false, AbstractDoctrine.DoctrineBranchType.BottomLeft);
      unitOfWorkArray[1].ChangeDoctrineToOnePoint(gameState, DoctrineType.RelationToReligion, false, AbstractDoctrine.DoctrineBranchType.BottomLeft);
    }
    List<List<Traits>> traitsListList1 = new List<List<Traits>>()
    {
      new List<Traits>() { Traits.Atlantophile, Traits.Dissident },
      new List<Traits>()
      {
        Traits.Atlantophobe,
        Traits.Chauvinist
      },
      new List<Traits>() { Traits.Radical, Traits.Maoist }
    };
    List<List<Traits>> traitsListList2 = new List<List<Traits>>()
    {
      new List<Traits>()
      {
        Traits.Chauvinist,
        Traits.ConspiracyTheorist
      },
      new List<Traits>() { Traits.Atlantophile, Traits.Dissident },
      new List<Traits>() { Traits.Intelligent, Traits.Dissident }
    };
    List<List<Factions>> factionsListList1 = new List<List<Factions>>()
    {
      new List<Factions>()
      {
        Factions.Reformist,
        Factions.LiberalDemocracy
      },
      new List<Factions>()
      {
        Factions.SocialPatriot,
        Factions.NationalLiberal
      },
      new List<Factions>()
      {
        Factions.NeoTrotskyist,
        Factions.Conservative,
        Factions.Moderate
      }
    };
    List<List<Factions>> factionsListList2 = new List<List<Factions>>()
    {
      new List<Factions>()
      {
        Factions.SocialPatriot,
        Factions.NeoTrotskyist,
        Factions.NationalLiberal,
        Factions.Conservative,
        Factions.NeoStalinist
      },
      new List<Factions>()
      {
        Factions.NeoTrotskyist,
        Factions.Conservative,
        Factions.Moderate
      },
      new List<Factions>()
      {
        Factions.LiberalDemocracy,
        Factions.NationalLiberal
      }
    };
    List<List<Factions>> factionsListList3 = new List<List<Factions>>()
    {
      new List<Factions>()
      {
        Factions.Reformist,
        Factions.LiberalDemocracy
      },
      new List<Factions>()
      {
        Factions.SocialPatriot,
        Factions.NationalLiberal
      },
      new List<Factions>()
      {
        Factions.NeoTrotskyist,
        Factions.Conservative,
        Factions.Moderate
      }
    };
    List<List<Factions>> factionsListList4 = new List<List<Factions>>()
    {
      new List<Factions>()
      {
        Factions.SocialPatriot,
        Factions.NeoTrotskyist,
        Factions.NationalLiberal,
        Factions.Conservative,
        Factions.NeoStalinist
      },
      new List<Factions>()
      {
        Factions.NeoTrotskyist,
        Factions.Conservative,
        Factions.Moderate
      },
      new List<Factions>()
      {
        Factions.LiberalDemocracy,
        Factions.NationalLiberal
      }
    };
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (traitsListList1[index].Count > 0)
        unitOfWorkArray[index].AddTraitPoliticLoyalityByList(5f, traitsListList1[index]);
      if (traitsListList2[index].Count > 0)
        unitOfWorkArray[index].AddTraitPoliticLoyalityByList(-5f, traitsListList2[index]);
      if (factionsListList2[index].Count > 0)
        unitOfWorkArray[index].AddFactionLoyalNumByList(gameState, -5f, factionsListList2[index]);
      if (factionsListList1[index].Count > 0)
        unitOfWorkArray[index].AddFactionLoyalNumByList(gameState, 5f, factionsListList1[index]);
      if (factionsListList4[index].Count > 0)
        unitOfWorkArray[index].AddFactionLoyalNumByList(gameState, -5f, factionsListList4[index]);
      if (factionsListList3[index].Count > 0)
        unitOfWorkArray[index].AddFactionLoyalNumByList(gameState, 5f, factionsListList3[index]);
    }
    unitOfWorkArray[0].AddFreedomLevel(25f).AddIntelligentsiaLoyalty(-15f);
    if (gameState.countries[Countries.USA].activeInGame)
      unitOfWorkArray[0].AddAmericanPopularHappiness(gameState, 20f).AddCountryRelations(gameState, 40f, Countries.USA, change_name: true);
    unitOfWorkArray[0].AddMilitaryStaffLoyalty(-10f).AddArmyLoyalty(-10f).AddSpecialServicesLoyalty(-10f).AddPoliticalPower(-20f).AddCountryZoneRelations(3f).AddSpiritualContentment(10f);
    unitOfWorkArray[1].AddIntelligentsiaLoyalty(15f).AddFreedomLevel(5f).AddPoliticalPower(20f);
    if (gameState.countries[Countries.USA].activeInGame)
      unitOfWorkArray[1].AddCountryRelations(gameState, 15f, Countries.USA, change_name: true).AddAmericanPopularHappiness(gameState, -10f);
    unitOfWorkArray[1].AddArmyLoyalty(5f).AddSpiritualContentment(10f);
    unitOfWorkArray[2].AddIntelligentsiaLoyalty(-5f);
    if (gameState.countries[Countries.USA].activeInGame)
      unitOfWorkArray[2].AddCountryRelations(gameState, -10f, Countries.USA, change_name: true);
    unitOfWorkArray[2].AddSpiritualContentment(-20f);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (conditionsFormatterArray[index].HasConditions)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
      }
      if (!conditionsFormatterArray[index].Finalize().Item1)
        eventDrawInfo.optionsEnabled[index] = false;
      ref string local = ref eventDrawInfo.optionsNamesAlt[index];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
  }
}
