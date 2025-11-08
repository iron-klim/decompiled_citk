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

[Event(129)]
public class Event129 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1989, 12, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState) && (gameState.doctrines[DoctrineType.RelationToReligion].branch != AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.RelationToReligion].number <= 0) && gameState.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.InternationalDepartment].branch != AbstractDoctrine.DoctrineBranchType.Top;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 4;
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
      Factions.Moderate,
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.LiberalDemocracy
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[1].CheckDoctrine(gameState, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.Central, 0, true).HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.LiberalDemocracy
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[2].HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.NeoStalinist,
      Factions.Conservative
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[0].AddUnityLevel(-5f).AddSpiritualContentment(5f);
    if (gameState.countries[Countries.USA].activeInGame)
      unitOfWorkArray[0].AddAmericanPopularHappiness(gameState, 5f).AddCountryRelations(gameState, 15f, Countries.USA, change_name: true);
    unitOfWorkArray[0].AddCountryZoneRelations(3f).AddIntelligentsiaLoyalty(15f);
    if (gameState.countries[Countries.Poland].activeInGame && gameState.countries[Countries.Poland].economyAlliance == gameState.countries[gameState.playerCountry].economyAlliance)
    {
      unitOfWorkArray[0].AddCountryLiberalization(gameState, -15f, Countries.Poland).AddCountryRelations(gameState, 10f, Countries.Poland);
      unitOfWorkArray[1].AddCountryLiberalization(gameState, -20f, Countries.Poland).AddCountryRelations(gameState, 15f, Countries.Poland);
    }
    if (gameState.countries[Countries.USA].activeInGame)
      unitOfWorkArray[1].AddCountryRelations(gameState, 25f, Countries.USA, change_name: true).AddAmericanPopularHappiness(gameState, 5f);
    unitOfWorkArray[1].AddCountryZoneRelations(5f).AddChangeDoctrine(gameState, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomLeft, 0).AddEducation(-15f).AddEducationAccess(-15f).AddIntelligentsiaLoyalty(15f).AddUnityLevel(-5f).AddSpiritualContentment(5f).AddPoliticalPower(-50f);
    if (gameState.doctrines[DoctrineType.RelationToReligion].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.RelationToReligion].branch == AbstractDoctrine.DoctrineBranchType.Top)
      unitOfWorkArray[2].ChangeDoctrineToOnePoint(gameState, DoctrineType.RelationToReligion, true);
    else
      unitOfWorkArray[2].AddChangeDoctrine(gameState, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.Central, 0);
    unitOfWorkArray[2].AddUnityLevel(-10f).AddPoliticalPower(-50f).AddSpiritualContentment(-5f).AddIntelligentsiaLoyalty(-5f).AddEducation(5f).AddEducationAccess(5f).AddFreedomLevel(-5f).AddRadicalsPower(-10f).AddLiberalizationLevel(-15f);
    unitOfWorkArray[3].AddIntelligentsiaLoyalty(-5f).AddUnityLevel(-3f).AddSpiritualContentment(-3f);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index != 3)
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
    string positionStringName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President);
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) positionStringName, (object) PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true));
  }
}
