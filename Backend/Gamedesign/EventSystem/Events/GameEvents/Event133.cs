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

[Event(133)]
public class Event133 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1991, 5, 30),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (this.IfThisEventWasEverDone(gameState) || !gameState.countries[Countries.USA].activeInGame || gameState.doctrines[DoctrineType.RelationToReligion].branch == AbstractDoctrine.DoctrineBranchType.Top || gameState.activeModificators.ContainsKey(68) && gameState.activeModificators[68].level == 1)
      return false;
    return !DoctrineUtils.IsOneParty(gameState) || gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.FreedomInArt].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.FreedomInArt].branch == AbstractDoctrine.DoctrineBranchType.Bottom || gameState.doctrines[DoctrineType.FreedomInArt].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.ControlOfMedia].branch != AbstractDoctrine.DoctrineBranchType.Top;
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
    conditionsFormatterArray[0].HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[1].HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.Moderate,
      Factions.NeoTrotskyist,
      Factions.Reformist
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (gameState.doctrines[DoctrineType.RelationToReligion].branch != AbstractDoctrine.DoctrineBranchType.BottomRight)
      unitOfWorkArray[0].AddChangeDoctrine(gameState, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomRight, 0);
    else if (gameState.doctrines[DoctrineType.RelationToReligion].branch == AbstractDoctrine.DoctrineBranchType.BottomRight && gameState.doctrines[DoctrineType.RelationToReligion].number == 1)
      unitOfWorkArray[0].ChangeDoctrineToOnePoint(gameState, DoctrineType.RelationToReligion, false);
    else
      unitOfWorkArray[0].AddChangeDoctrine(gameState, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomRight, 2);
    unitOfWorkArray[0].AddRadicalsPower(15f).AddUnityLevel(-15f).AddCountryRelations(gameState, 10f, Countries.USA, change_name: true).AddSpiritualContentment(25f).AddEducation(-20f).AddLiberalizationLevel(30f).AddFreedomLevel(15f).AddIntelligentsiaLoyalty(15f).AddFactionLoyalNumByList(gameState, 10f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    }).AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
    {
      Factions.NeoStalinist,
      Factions.NeoTrotskyist,
      Factions.Conservative,
      Factions.Moderate
    });
    unitOfWorkArray[1].AddRadicalsPower(5f).AddSpiritualContentment(15f).AddEducation(-10f).AddCountryRelations(gameState, 5f, Countries.USA, change_name: true).AddLiberalizationLevel(15f).AddUnityLevel(-5f).AddFreedomLevel(5f).AddFactionLoyalNumByList(gameState, 10f, new List<Factions>()
    {
      Factions.Moderate,
      Factions.NeoTrotskyist,
      Factions.Reformist
    }).AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
    {
      Factions.NeoStalinist,
      Factions.Conservative,
      Factions.Moderate
    });
    unitOfWorkArray[2].AddCountryRelations(gameState, -5f, Countries.USA, change_name: true).AddIntelligentsiaLoyalty(-25f).AddFactionLoyalNumByList(gameState, 10f, new List<Factions>()
    {
      Factions.NeoStalinist,
      Factions.Conservative,
      Factions.SocialPatriot
    }).AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    });
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index != 2)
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
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
  }
}
