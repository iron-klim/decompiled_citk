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

[Event(101)]
public class Event101 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 185,
    startDate = new DateTime(1989, 2, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState) && gameState.parliamentState[Factions.Reformist] + gameState.parliamentState[Factions.NationalLiberal] + gameState.parliamentState[Factions.LiberalDemocracy] > 0 && gameState.doctrines[DoctrineType.ControlOfMedia].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft && gameState.doctrines[DoctrineType.ControlOfMedia].branch != AbstractDoctrine.DoctrineBranchType.BottomRight && gameState.doctrines[DoctrineType.ControlOfMedia].number != 2 && !DoctrineUtils.IsPlannedEconomy(gameState);
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 5;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray3 = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      if (index != 2 && index < 2)
        conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      else if (index != 2 && index > 2)
        conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    conditionsFormatterArray[0].HasTwoFactionDominate(gameState, Factions.NeoTrotskyist, Factions.Reformist, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddTraitCharacterCondition(gameState, gameState.politicPositions[PoliticPosition.SecondSecretary].Value, Traits.Intelligent, true);
    conditionsFormatterArray[1].HasFourFactionDominate(gameState, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, Factions.NationalLiberal, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddTraitCharacterCondition(gameState, gameState.politicPositions[PoliticPosition.SecondSecretary].Value, Traits.ProMarket, true);
    conditionsFormatterArray[3].HasTwoFactionDominate(gameState, Factions.SocialPatriot, Factions.NationalLiberal, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[4].HasFourFactionDominate(gameState, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative, Factions.NationalLiberal, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray1[0].AddChangeDoctrine(gameState, DoctrineType.ControlOfMedia, AbstractDoctrine.DoctrineBranchType.BottomLeft, 0);
    unitOfWorkArray1[1].ChangeDoctrineToOnePoint(gameState, DoctrineType.ControlOfMedia, false, AbstractDoctrine.DoctrineBranchType.BottomLeft);
    unitOfWorkArray1[3].ChangeDoctrineToOnePoint(gameState, DoctrineType.ControlOfMedia, false, AbstractDoctrine.DoctrineBranchType.BottomLeft);
    unitOfWorkArray1[4].ChangeDoctrineToOnePoint(gameState, DoctrineType.ControlOfMedia, true, AbstractDoctrine.DoctrineBranchType.BottomLeft);
    unitOfWorkArray1[0].AddReserveAction(-25).AddFreedomLevel(50f).AddSubjectDipVector(gameState, Countries.USSR, -10f).AddSubjectRels(gameState, Countries.USSR, -20f).AddIntelligentsiaLoyalty(50f).AddRadicalsPower(25f).AddUnityLevel(-15f).AddLiberalizationLevel(30f).AddTwoFactionLoyalNum(gameState, 5f, Factions.NeoTrotskyist, Factions.Reformist).AddFourFactionLoyalNum(gameState, -15f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative, Factions.NationalLiberal).AddTwoFactionLoyalNum(gameState, -10f, Factions.Moderate, Factions.LiberalDemocracy).AddPowerOfPoliticByTwoFaction(gameState, 5, Factions.NeoTrotskyist, Factions.Reformist).AddPowerOfPoliticByFourFaction(gameState, -7, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative, Factions.NationalLiberal);
    unitOfWorkArray1[1].AddUnityLevel(-5f).AddFreedomLevel(20f).AddLiberalizationLevel(5f).AddRadicalsPower(5f).AddIntelligentsiaLoyalty(10f).AddSubjectDipVector(gameState, Countries.USSR, 5f).AddSubjectRels(gameState, Countries.USSR, 5f).AddFourFactionLoyalNum(gameState, 5f, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, Factions.NationalLiberal).AddThreeFactionLoyalNum(gameState, -10f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative).AddPowerOfPoliticByFourFaction(gameState, 5, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, Factions.NationalLiberal).AddPowerOfPoliticByThreeFaction(gameState, -5, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative);
    unitOfWorkArray1[2].AddTwoFactionLoyalNum(gameState, 5f, Factions.Conservative, Factions.Moderate).AddThreeFactionLoyalNum(gameState, -10f, Factions.Reformist, Factions.LiberalDemocracy, Factions.NationalLiberal).AddPowerOfPoliticByTwoFaction(gameState, 3, Factions.Conservative, Factions.Moderate).AddPowerOfPoliticByThreeFaction(gameState, -5, Factions.Reformist, Factions.LiberalDemocracy, Factions.NationalLiberal).AddIntelligentsiaLoyalty(-5f).AddUnityLevel(5f).AddFreedomLevel(-10f).AddRadicalsPower(-5f).AddLiberalizationLevel(-5f);
    unitOfWorkArray1[3].AddTwoFactionLoyalNum(gameState, 10f, Factions.SocialPatriot, Factions.NationalLiberal).AddTwoFactionLoyalNum(gameState, -10f, Factions.Reformist, Factions.LiberalDemocracy).AddPowerOfPoliticByTwoFaction(gameState, 3, Factions.SocialPatriot, Factions.NationalLiberal).AddPowerOfPoliticByTwoFaction(gameState, -3, Factions.Reformist, Factions.LiberalDemocracy).AddIntelligentsiaLoyalty(-5f).AddCountryRelations(gameState, -20f, Countries.USA, change_name: true).AddCountryZoneRelations(-3f).AddLiberalizationLevel(5f).AddRadicalsPower(5f);
    unitOfWorkArray1[4].AddFourFactionLoyalNum(gameState, 5f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative, Factions.NationalLiberal).AddPowerOfPoliticByFourFaction(gameState, 5, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative, Factions.NationalLiberal).AddTwoFactionLoyalNum(gameState, -15f, Factions.Reformist, Factions.LiberalDemocracy).AddPowerOfPoliticByTwoFaction(gameState, -7, Factions.Reformist, Factions.LiberalDemocracy).AddRadicalsPower(-10f).AddLiberalizationLevel(-10f).AddIntelligentsiaLoyalty(-35f).AddSubjectDipVector(gameState, Countries.USSR, 7f).AddSubjectRels(gameState, Countries.USSR, 7f);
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
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray1[index].FinalizeInColor()}";
    }
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) HighCouncilUtils.GetOfficialParliamentName(gameState, 1));
  }
}
