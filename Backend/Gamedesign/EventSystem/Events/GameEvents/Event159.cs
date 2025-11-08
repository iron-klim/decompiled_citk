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

[Event(159)]
public class Event159 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = new DateTime(1992, 8, 3),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (this.IfThisEventWasEverDone(gameState))
      return false;
    return gameState.doctrines[DoctrineType.InternationalTreaties].branch != AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.InternationalTreaties].number < 0;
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
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray1 = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray2 = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray3 = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      unitOfWorkArray3[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray1[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      conditionsFormatterArray2[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    if (gameState.doctrines[DoctrineType.InternationalTreaties].branch != AbstractDoctrine.DoctrineBranchType.Bottom)
      unitOfWorkArray1[0].ChangeDoctrineToOnePoint(gameState, DoctrineType.InternationalTreaties, false);
    unitOfWorkArray1[0].AddMilitaryStaffLoyalty(-25f).AddArmyLoyalty(-15f).AddCombatability(-15f).AddPoliticalPower(-80f).AddCountryZoneRelations(5f);
    if (gameState.countries[Countries.USA].activeInGame)
    {
      unitOfWorkArray1[0].AddCountryRelations(gameState, 10f, Countries.USA, change_name: true);
      unitOfWorkArray1[0].AddAmericanArmyLevel(gameState, -10f);
    }
    if (gameState.countries[Countries.China].activeInGame)
      unitOfWorkArray1[0].AddCountryRelations(gameState, 10f, Countries.China, change_name: true);
    unitOfWorkArray1[1].AddChangeDoctrine(gameState, DoctrineType.InternationalTreaties, AbstractDoctrine.DoctrineBranchType.Top, 1);
    unitOfWorkArray1[1].AddCombatability(-5f).AddPoliticalPower(-80f).AddMilitaryStaffLoyalty(10f);
    unitOfWorkArray2[1].AddCountryZoneRelations(5f);
    if (gameState.countries[Countries.USA].activeInGame)
    {
      unitOfWorkArray2[1].AddCountryRelations(gameState, 10f, Countries.USA, change_name: true);
      unitOfWorkArray2[1].AddAmericanArmyLevel(gameState, -10f);
    }
    if (gameState.countries[Countries.China].activeInGame)
      unitOfWorkArray2[1].AddCountryRelations(gameState, 10f, Countries.China, change_name: true);
    unitOfWorkArray3[1].AddCountryZoneRelations(-15f);
    if (gameState.countries[Countries.USA].activeInGame)
      unitOfWorkArray3[1].AddCountryRelations(gameState, -15f, Countries.USA, change_name: true);
    if (gameState.countries[Countries.China].activeInGame)
      unitOfWorkArray3[1].AddCountryRelations(gameState, -15f, Countries.China, change_name: true);
    unitOfWorkArray1[2].AddIntelligentsiaLoyalty(-5f).AddAmericanArmyLevel(gameState, 5f).AddRadicalsPower(10f).AddMilitaryStaffLoyalty(15f).AddCombatability(15f).AddSpecialServicesLoyalty(15f).AddSpecialServices(15f);
    unitOfWorkArray1[2].AddCountryZoneRelations(-15f);
    if (gameState.countries[Countries.USA].activeInGame)
      unitOfWorkArray1[2].AddCountryRelations(gameState, -15f, Countries.USA, change_name: true);
    if (gameState.countries[Countries.China].activeInGame)
      unitOfWorkArray1[2].AddCountryRelations(gameState, -15f, Countries.China, change_name: true);
    conditionsFormatterArray2[1].GetDoctrineType(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 2, true).HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray2[2].GetDoctrineType(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 2, true).HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray1[2].GetDoctrineType(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false);
    conditionsFormatterArray1[2].CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Central, 0, true);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index == 1)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray2[index].Finalize().Item2;
        if (!conditionsFormatterArray2[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
        eventDrawInfo.optionsNamesAlt[index] = $"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}\n</color>";
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsNamesAlt[index] += unitOfWorkArray1[index].FinalizeInColor();
        ref string local1 = ref eventDrawInfo.optionsNamesAlt[index];
        local1 = $"{local1}\n<color=blue>{LanguageManager.inst["events", "events77Adds0"]}</color>\n";
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsNamesAlt[index] += unitOfWorkArray2[index].FinalizeInColor();
        ref string local2 = ref eventDrawInfo.optionsNamesAlt[index];
        local2 = $"{local2}\n<color=blue>{LanguageManager.inst["events", "events77Adds1"]}</color>\n";
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsNamesAlt[index] += unitOfWorkArray3[index].FinalizeInColor();
      }
      else if (index == 2)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray2[index].Finalize().Item2;
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray1[index].Finalize().Item2;
        if (!conditionsFormatterArray2[index].Finalize().Item1 || !conditionsFormatterArray1[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
      if (index != 1)
      {
        ref string local = ref eventDrawInfo.optionsNamesAlt[index];
        local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray1[index].FinalizeInColor()}";
      }
    }
    unitOfWorkArray2[1].AddCombatability(-5f).AddPoliticalPower(-80f).AddMilitaryStaffLoyalty(10f);
    unitOfWorkArray3[1].AddCombatability(-5f).AddPoliticalPower(-80f).AddMilitaryStaffLoyalty(10f);
    unitOfWorkArray2[1].AddChangeDoctrine(gameState, DoctrineType.InternationalTreaties, AbstractDoctrine.DoctrineBranchType.Top, 1);
    unitOfWorkArray3[1].AddChangeDoctrine(gameState, DoctrineType.InternationalTreaties, AbstractDoctrine.DoctrineBranchType.Top, 1);
    unitOfWorkArray1[1] = (double) gameState.SpecialServices >= 90.0 ? unitOfWorkArray2[1] : unitOfWorkArray3[1];
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (double) gameState.SpecialServices >= 90.0 ? (object) LanguageManager.inst["events", $"events{this.Id}Adds0"] : (object) "");
  }
}
