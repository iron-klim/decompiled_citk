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

[Event(165)]
public class Event165 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = DateTime.MinValue,
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    ModificatorState modificatorState;
    if (gameState.activeModificators.ContainsKey(97) || !PoliticUtils.CheckAllMinisters(gameState) || this.IfThisEventWasEverDone(gameState) || !gameState.countries[Countries.Ukraine].activeInGame || gameState.countries[Countries.Ukraine].puppetType >= Country.PuppetType.PuppetOtherState || gameState.countries[Countries.Ukraine].leaderType != Country.LeaderType.Separatist || !gameState.activeModificators.TryGetValue(93, out modificatorState))
      return false;
    return modificatorState.level == 1 || modificatorState.level == 3;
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
    unitOfWorkArray[2].AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative
    });
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
      unitOfWorkArray[2].AddCountryMilitaryAllianceRels(gameState, -10f, Country.MilitaryAllianceType.NATO);
    unitOfWorkArray[2].AddUnityLevel(5f).AddRadicalsPower(-5f).AddIntelligentsiaLoyalty(-10f).AddArmyLoyalty(-15f).AddCountryRelations(gameState, 15f, Countries.Ukraine, change_name: true).AddDiplomacyVector(gameState, Countries.Ukraine, 15f, change_name: true).AddSubjectPoliticLoyality(gameState, -15f, Countries.Ukraine).AddChangeLeaderType(gameState, Countries.Ukraine, Country.LeaderType.Loyal).AddSubjectRels(gameState, Countries.USSR, -5f, cou2: Countries.Ukraine);
    if (gameState.countries[Countries.Ukraine].puppetType == Country.PuppetType.EqualState && gameState.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Bottom)
      unitOfWorkArray[2].AddChangePuppetType(gameState, Countries.Ukraine, Countries.USSR, gameState.doctrines[DoctrineType.StateStructure].number == 2 ? Country.PuppetType.Autonomy : Country.PuppetType.InnerState);
    unitOfWorkArray[0].AddUnityLevel(-30f).AddLiberalizationLevel(15f).AddRadicalsPower(15f).AddFreedomLevel(10f).AddSubjectPoliticLoyality(gameState, 5f, Countries.Ukraine).AddCountryRelations(gameState, -15f, Countries.Ukraine, change_name: true).AddDiplomacyVector(gameState, Countries.Ukraine, -15f, change_name: true).AddSpiritualContentment(5f).AddEducationAccess(-5f).AddSubjectRels(gameState, Countries.USSR, -5f, cou2: Countries.Ukraine).AddSubjectDipVector(gameState, Countries.USSR, -5f, cou2: Countries.Ukraine).AddFactionLoyalNumByList(gameState, -8f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative,
      Factions.Moderate,
      Factions.NationalLiberal
    });
    unitOfWorkArray[1].AddCountryRelations(gameState, -50f, Countries.Ukraine, change_name: true).AddDiplomacyVector(gameState, Countries.Ukraine, -5f, change_name: true).AddLiberalizationLevel(5f).AddUnityLevel(-5f).AddRadicalsPower(30f);
    if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
      unitOfWorkArray[1].AddCountryMilitaryAllianceRels(gameState, -5f, Country.MilitaryAllianceType.NATO);
    unitOfWorkArray[1].AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative,
      Factions.Moderate,
      Factions.NationalLiberal
    });
    unitOfWorkArray[1].AddSubjectPoliticLoyality(gameState, -10f, Countries.Ukraine);
    conditionsFormatterArray[1].CheckDoctrine(gameState, DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Central, 0, true).HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative,
      Factions.Moderate,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[2].CheckDoctrine(gameState, DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Top, 0, true).AddKGBLoyalCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).HasFactionsDominateByList(gameState, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.Conservative
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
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
    string officialParliamentName1 = HighCouncilUtils.GetOfficialParliamentName(gameState, 4, true);
    string officialParliamentName2 = HighCouncilUtils.GetOfficialParliamentName(gameState, 4, true, Countries.Ukraine, !gameState.acceptedDecisions.Contains(112 /*0x70*/) ? "SS" : "PR");
    string officialParliamentName3 = HighCouncilUtils.GetOfficialParliamentName(gameState, 1, true, Countries.Ukraine, !gameState.acceptedDecisions.Contains(112 /*0x70*/) ? "SS" : "PR");
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) officialParliamentName2, (object) officialParliamentName1, (object) officialParliamentName3);
  }
}
