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

[Event(124)]
public class Event124 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1989, 6, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState) && gameState.doctrines[DoctrineType.RelationToReligion].branch != AbstractDoctrine.DoctrineBranchType.Top && HighCouncilUtils.GetLeadingFaction(gameState) != Factions.Moderate;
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
    conditionsFormatterArray[0].AddPoliticalPowerCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).HasTwoFactionDominate(gameState, Factions.NeoStalinist, Factions.Conservative, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (gameState.doctrines[DoctrineType.RelationToReligion].branch != AbstractDoctrine.DoctrineBranchType.Central)
      unitOfWorkArray[0].AddChangeDoctrine(gameState, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.Central, 0);
    else
      unitOfWorkArray[0].AddChangeDoctrine(gameState, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.Top, 0);
    unitOfWorkArray[0].AddPoliticalPower(-50f);
    unitOfWorkArray[0].AddIntelligentsiaLoyalty(-10f).AddFreedomLevel(-10f).AddUnityLevel(-5f).AddSpiritualContentment(-5f).AddLiberalizationLevel(-10f).AddFactionLoyalNumByList(gameState, 10f, new List<Factions>()
    {
      Factions.NeoStalinist,
      Factions.Conservative
    }).AddPowerOfPoliticByFactionByList(gameState, 5, new List<Factions>()
    {
      Factions.NeoStalinist,
      Factions.Conservative
    }).AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal,
      Factions.SocialPatriot
    }).AddPowerOfPoliticByFactionByList(gameState, -10, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal,
      Factions.SocialPatriot
    });
    conditionsFormatterArray[1].AddPoliticalPowerCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).GetDoctrineType(gameState, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomLeft, 1, false).GetDoctrineType(gameState, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomLeft, 2, false);
    unitOfWorkArray[1].AddChangeDoctrine(gameState, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomLeft, 1).AddPoliticalPower(-50f).AddRadicalsPower(5f).AddEducation(10f).AddEducationAccess(10f).AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
    {
      Factions.NeoStalinist,
      Factions.Conservative
    }).AddPowerOfPoliticByFactionByList(gameState, -10, new List<Factions>()
    {
      Factions.NeoStalinist,
      Factions.Conservative
    }).AddFactionLoyalNumByList(gameState, 10f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal,
      Factions.SocialPatriot
    }).AddPowerOfPoliticByFactionByList(gameState, 5, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal,
      Factions.SocialPatriot
    });
    conditionsFormatterArray[2].GetDoctrineType(gameState, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomLeft, 0, false).HasFourFactionDominate(gameState, Factions.Reformist, Factions.LiberalDemocracy, Factions.NationalLiberal, Factions.SocialPatriot, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[2].AddChangeDoctrine(gameState, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomLeft, 0).AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.NeoStalinist,
      Factions.Conservative
    }).AddPowerOfPoliticByFactionByList(gameState, 5, new List<Factions>()
    {
      Factions.NeoStalinist,
      Factions.Conservative
    }).AddFactionLoyalNumByList(gameState, -10f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal,
      Factions.SocialPatriot
    }).AddPowerOfPoliticByFactionByList(gameState, -10, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal,
      Factions.SocialPatriot
    });
    unitOfWorkArray[3].AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NationalLiberal,
      Factions.SocialPatriot
    }).AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
    {
      Factions.NeoStalinist,
      Factions.Conservative
    });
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
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
  }
}
