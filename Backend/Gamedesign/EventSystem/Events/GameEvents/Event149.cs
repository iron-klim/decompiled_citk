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

[Event(149)]
public class Event149 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 121,
    startDate = new DateTime(1988, 6, 15),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private Countries country;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState) && gameState.doctrines[DoctrineType.JudicialPower].branch != AbstractDoctrine.DoctrineBranchType.Bottom && gameState.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Bottom;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 5;
    this.country = gameState.doctrines[DoctrineType.StateStructure].number != 2 ? Countries.Russia : Countries.USSR;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState, this.country, true, true));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    conditionsFormatterArray[0].HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NeoTrotskyist
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[1].HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.Moderate,
      Factions.NeoTrotskyist,
      Factions.Reformist,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[2].HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.LiberalDemocracy,
      Factions.Reformist,
      Factions.NeoTrotskyist
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
    conditionsFormatterArray[3].HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.Conservative,
      Factions.NeoStalinist
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[4].HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[0].ChangeDoctrineToOnePoint(gameState, DoctrineType.JudicialPower, false);
    unitOfWorkArray[1].ChangeDoctrineToOnePoint(gameState, DoctrineType.JudicialPower, false);
    if (gameState.doctrines[DoctrineType.JudicialPower].branch != AbstractDoctrine.DoctrineBranchType.TopRight && gameState.doctrines[DoctrineType.JudicialPower].number != 1)
      unitOfWorkArray[3].ChangeDoctrineToOnePoint(gameState, DoctrineType.JudicialPower, true);
    else if (gameState.doctrines[DoctrineType.LawEnforcement].branch != AbstractDoctrine.DoctrineBranchType.Top || gameState.doctrines[DoctrineType.LawEnforcement].number != 1)
      unitOfWorkArray[3].ChangeDoctrineToOnePoint(gameState, DoctrineType.LawEnforcement, true);
    else if (gameState.doctrines[DoctrineType.ControlOfMedia].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.ControlOfMedia].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      unitOfWorkArray[3].ChangeDoctrineToOnePoint(gameState, DoctrineType.ControlOfMedia, true);
    if (gameState.doctrines[DoctrineType.LawEnforcement].branch == AbstractDoctrine.DoctrineBranchType.BottomLeft || gameState.doctrines[DoctrineType.LawEnforcement].branch == AbstractDoctrine.DoctrineBranchType.BottomRight)
      unitOfWorkArray[4].ChangeDoctrineToOnePoint(gameState, DoctrineType.LawEnforcement, true);
    else if (gameState.doctrines[DoctrineType.ControlOfMedia].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      unitOfWorkArray[4].ChangeDoctrineToOnePoint(gameState, DoctrineType.ControlOfMedia, true);
    unitOfWorkArray[0].AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NeoTrotskyist
    });
    unitOfWorkArray[1].AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.Moderate,
      Factions.NeoTrotskyist,
      Factions.Reformist,
      Factions.NationalLiberal
    });
    unitOfWorkArray[2].AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.Conservative,
      Factions.NeoStalinist
    });
    unitOfWorkArray[3].AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.Conservative,
      Factions.NeoStalinist
    });
    unitOfWorkArray[4].AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    });
    unitOfWorkArray[0].AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
    {
      Factions.NeoStalinist,
      Factions.Conservative,
      Factions.SocialPatriot
    });
    unitOfWorkArray[1].AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
    {
      Factions.NeoStalinist,
      Factions.SocialPatriot
    });
    unitOfWorkArray[2].AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
    {
      Factions.LiberalDemocracy,
      Factions.Reformist,
      Factions.NeoTrotskyist
    });
    unitOfWorkArray[3].AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
    {
      Factions.LiberalDemocracy,
      Factions.Reformist,
      Factions.NeoTrotskyist,
      Factions.NationalLiberal
    });
    unitOfWorkArray[4].AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
    {
      Factions.NeoTrotskyist,
      Factions.Reformist
    });
    unitOfWorkArray[0].AddFactionPowerNumByList(gameState, 5, new List<Factions>()
    {
      Factions.Reformist,
      Factions.LiberalDemocracy,
      Factions.NeoTrotskyist
    });
    unitOfWorkArray[1].AddFactionPowerNumByList(gameState, 5, new List<Factions>()
    {
      Factions.Moderate,
      Factions.NeoTrotskyist,
      Factions.Reformist,
      Factions.NationalLiberal
    });
    unitOfWorkArray[2].AddFactionPowerNumByList(gameState, 5, new List<Factions>()
    {
      Factions.Conservative,
      Factions.NeoStalinist
    });
    unitOfWorkArray[3].AddFactionPowerNumByList(gameState, 5, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.Conservative,
      Factions.NeoStalinist
    });
    unitOfWorkArray[4].AddFactionPowerNumByList(gameState, 5, new List<Factions>()
    {
      Factions.LiberalDemocracy,
      Factions.NationalLiberal
    });
    unitOfWorkArray[0].AddLiberalizationLevel(20f).AddFreedomLevel(20f).AddSpecialServices(-15f).AddSpecialServicesLoyalty(-15f).AddUnityLevel(-5f).AddIntelligentsiaLoyalty(10f);
    unitOfWorkArray[1].AddLiberalizationLevel(10f).AddFreedomLevel(10f).AddSpecialServices(-7f).AddSpecialServicesLoyalty(-7f).AddUnityLevel(-5f).AddSubjectRels(gameState, Countries.USSR, -5f).AddIntelligentsiaLoyalty(5f);
    unitOfWorkArray[2].AddRadicalsPower(5f).AddIntelligentsiaLoyalty(-10f).AddFreedomLevel(-5f);
    unitOfWorkArray[3].AddFreedomLevel(-10f).AddSpecialServicesLoyalty(5f).AddMilitaryStaffLoyalty(5f).AddLiberalizationLevel(-10f).AddPoliticalPower(-30f).AddUnityLevel(5f).AddIntelligentsiaLoyalty(-15f);
    unitOfWorkArray[4].AddIntelligentsiaLoyalty(5f).AddSelfFulfillment(-5f).AddUnityLevel(-5f).AddRadicalsPower(-10f).AddLiberalizationLevel(-5f);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      conditionsFormatterArray[index].GetDoctrineType(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopLeft, 2, true);
      if (index != 2)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
        if (!conditionsFormatterArray[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
      else if (conditionsFormatterArray[0].Finalize().Item1 || conditionsFormatterArray[1].Finalize().Item1 || conditionsFormatterArray[3].Finalize().Item1 || conditionsFormatterArray[4].Finalize().Item1)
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
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) string.Format(LanguageManager.inst["events", $"events{this.Id}Adds{(this.country == Countries.USSR ? 1 : 0)}"], (object) CountryUtils.GetCountryName(gameState, this.country, true, true), (object) HighCouncilUtils.GetOfficialParliamentName(gameState, 1)));
  }
}
