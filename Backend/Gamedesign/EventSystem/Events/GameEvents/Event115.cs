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

[Event(115)]
public class Event115 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 178,
    startDate = new DateTime(1987, 12, 1),
    endDate = new DateTime(1988, 10, 21),
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (!DoctrineUtils.IsOneParty(gameState) || this.IfThisEventWasEverDone(gameState) || gameState.acceptedDecisions.Contains(112 /*0x70*/) || gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom || HighCouncilUtils.GetLeadingFaction(gameState) == Factions.NeoStalinist || HighCouncilUtils.GetLeadingFaction(gameState) == Factions.SocialPatriot)
      return false;
    return gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch == AbstractDoctrine.DoctrineBranchType.Top;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 6;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1);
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
    if (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.TopRight)
      unitOfWorkArray[0].AddChangeDoctrine(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopRight, 0);
    if (gameState.doctrines[DoctrineType.ChambersOfParliament].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft || gameState.doctrines[DoctrineType.ChambersOfParliament].number != 1)
      unitOfWorkArray[0].AddChangeDoctrine(gameState, DoctrineType.ChambersOfParliament, AbstractDoctrine.DoctrineBranchType.BottomLeft, 1);
    if (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.TopRight)
      unitOfWorkArray[1].AddChangeDoctrine(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.TopRight, 0);
    if (gameState.doctrines[DoctrineType.ChambersOfParliament].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft || gameState.doctrines[DoctrineType.ChambersOfParliament].number != 1)
      unitOfWorkArray[1].AddChangeDoctrine(gameState, DoctrineType.ChambersOfParliament, AbstractDoctrine.DoctrineBranchType.BottomLeft, 1);
    unitOfWorkArray[1].AddChangeDoctrine(gameState, DoctrineType.AppointmentOfHeadOfState, AbstractDoctrine.DoctrineBranchType.BottomLeft, 1);
    unitOfWorkArray[2].AddChangeDoctrine(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.BottomRight, 1);
    unitOfWorkArray[2].AddChangeDoctrine(gameState, DoctrineType.AppointmentOfHeadOfState, AbstractDoctrine.DoctrineBranchType.BottomLeft, 0);
    if (gameState.doctrines[DoctrineType.TypeOfGovernment].branch != AbstractDoctrine.DoctrineBranchType.Central)
      unitOfWorkArray[3].AddChangeDoctrine(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.Central, 0);
    unitOfWorkArray[3].AddChangeDoctrine(gameState, DoctrineType.AppointmentOfHeadOfState, AbstractDoctrine.DoctrineBranchType.BottomRight, 1);
    unitOfWorkArray[4].AddChangeDoctrine(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.BottomRight, 0);
    conditionsFormatterArray[0].HasThreeFactionDominate(gameState, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[1].HasThreeFactionDominate(gameState, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[2].HasThreeFactionDominate(gameState, Factions.NeoTrotskyist, Factions.LiberalDemocracy, Factions.NationalLiberal, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[3].HasTwoFactionDominate(gameState, Factions.Moderate, Factions.Reformist, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[4].HasFactionsDominate(gameState, Factions.Moderate, true).GetDoctrineType(gameState, DoctrineType.TypeOfGovernment, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false);
    unitOfWorkArray[0].AddThreeFactionLoyalNum(gameState, 15f, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy);
    unitOfWorkArray[0].AddThreeFactionLoyalNum(gameState, -15f, Factions.NeoStalinist, Factions.SocialPatriot, Factions.Conservative);
    unitOfWorkArray[1].AddThreeFactionLoyalNum(gameState, 20f, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy);
    unitOfWorkArray[1].AddThreeFactionLoyalNum(gameState, -15f, Factions.NeoStalinist, Factions.SocialPatriot, Factions.Conservative);
    unitOfWorkArray[2].AddFourFactionLoyalNum(gameState, 15f, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy, Factions.NationalLiberal);
    unitOfWorkArray[2].AddFourFactionLoyalNum(gameState, -15f, Factions.NeoStalinist, Factions.SocialPatriot, Factions.Conservative, Factions.Moderate);
    unitOfWorkArray[3].AddTwoFactionLoyalNum(gameState, 10f, Factions.Moderate, Factions.Reformist);
    unitOfWorkArray[3].AddThreeFactionLoyalNum(gameState, -15f, Factions.Conservative, Factions.NeoStalinist, Factions.LiberalDemocracy);
    unitOfWorkArray[4].AddFactionLoyalNum(gameState, Factions.Moderate, 10f);
    unitOfWorkArray[4].AddThreeFactionLoyalNum(gameState, -10f, Factions.Conservative, Factions.LiberalDemocracy, Factions.LiberalDemocracy);
    unitOfWorkArray[5].AddThreeFactionLoyalNum(gameState, 5f, Factions.Conservative, Factions.SocialPatriot, Factions.NeoStalinist);
    unitOfWorkArray[5].AddFourFactionLoyalNum(gameState, -15f, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy, Factions.NationalLiberal);
    unitOfWorkArray[0].AddThreeFactionPowerNum(gameState, 10, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy);
    unitOfWorkArray[1].AddThreeFactionPowerNum(gameState, 10, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy);
    unitOfWorkArray[2].AddFourFactionPowerNum(gameState, 7, Factions.NeoTrotskyist, Factions.Reformist, Factions.LiberalDemocracy, Factions.NationalLiberal);
    unitOfWorkArray[3].AddTwoFactionPowerNum(gameState, 10, Factions.Moderate, Factions.Reformist);
    unitOfWorkArray[4].AddFactionPowerNum(gameState, Factions.Moderate, 10);
    unitOfWorkArray[5].AddThreeFactionPowerNum(gameState, 10, Factions.Conservative, Factions.SocialPatriot, Factions.NeoStalinist);
    unitOfWorkArray[0].AddFreedomLevel(15f).AddLiberalizationLevel(10f).AddSubjectRels(gameState, Countries.USSR, -5f).AddIntelligentsiaLoyalty(10f).AddSubjectDipVector(gameState, Countries.USSR, -5f);
    unitOfWorkArray[1].AddFreedomLevel(20f).AddLiberalizationLevel(10f).AddRadicalsPower(5f).AddUnityLevel(-5f).AddIntelligentsiaLoyalty(15f).AddSubjectRels(gameState, Countries.USSR, -10f).AddSubjectDipVector(gameState, Countries.USSR, -10f);
    unitOfWorkArray[2].AddFreedomLevel(25f).AddLiberalizationLevel(20f).AddRadicalsPower(10f).AddUnityLevel(-10f).AddIntelligentsiaLoyalty(50f).AddSubjectRels(gameState, Countries.USSR, -15f).AddSubjectDipVector(gameState, Countries.USSR, -15f);
    unitOfWorkArray[3].AddFreedomLevel(5f).AddLiberalizationLevel(5f).AddRadicalsPower(5f).AddPoliticalPower(-25f).AddIntelligentsiaLoyalty(5f);
    unitOfWorkArray[4].AddFreedomLevel(7f).AddIntelligentsiaLoyalty(5f);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index != eventDrawInfo.optionsCount - 1)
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
    if (choice > 1 && choice < 5)
    {
      foreach (KeyValuePair<Factions, FactionState> factionsState in gameState.factionsStates)
        gameState.factionsStates[factionsState.Key].factionBanState = FactionState.FactionBanState.Legal;
    }
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1);
  }
}
