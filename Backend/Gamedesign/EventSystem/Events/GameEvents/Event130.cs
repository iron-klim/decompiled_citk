using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(130)]
public class Event130 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1987, 8, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private string countryName = string.Empty;
  private string parliamentName = string.Empty;
  private string leaderName = string.Empty;
  private string postName = string.Empty;
  private string rulingPartyName = string.Empty;
  private string postCall = string.Empty;
  private int[] result_number = Array.Empty<int>();

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (this.IfThisEventWasEverDone(gameState) || !gameState.countries[Countries.USA].activeInGame || (gameState.doctrines[DoctrineType.MigrationPolicy].branch != AbstractDoctrine.DoctrineBranchType.TopRight || gameState.doctrines[DoctrineType.MigrationPolicy].number != 1) && gameState.doctrines[DoctrineType.MigrationPolicy].branch != AbstractDoctrine.DoctrineBranchType.TopLeft)
      return false;
    Country.GovernmentType? governmentType1 = gameState.countries[gameState.playerCountry].governmentType;
    Country.GovernmentType governmentType2 = Country.GovernmentType.LeftPragmatism;
    if (governmentType1.GetValueOrDefault() > governmentType2 & governmentType1.HasValue)
    {
      governmentType1 = gameState.countries[gameState.playerCountry].governmentType;
      Country.GovernmentType governmentType3 = Country.GovernmentType.PopulistConservative;
      if (governmentType1.GetValueOrDefault() < governmentType3 & governmentType1.HasValue)
        goto label_5;
    }
    governmentType1 = gameState.countries[gameState.playerCountry].governmentType;
    Country.GovernmentType governmentType4 = Country.GovernmentType.ReactonaryAuthoritarian;
    if (!(governmentType1.GetValueOrDefault() > governmentType4 & governmentType1.HasValue) && DoctrineUtils.IsOneParty(gameState) && DoctrineUtils.IsPlannedEconomy(gameState))
      return gameState.parliamentState[Factions.NeoTrotskyist] + gameState.parliamentState[Factions.Reformist] + gameState.parliamentState[Factions.LiberalDemocracy] > 200;
label_5:
    return true;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState, gameState.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState, 4, true);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President, true);
    this.rulingPartyName = CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1;
    this.postCall = MinisterUtils.GetLeaderCallName(gameState, true);
    eventDrawInfo.optionsCount = 4;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    this.result_number = new int[eventDrawInfo.optionsCount];
    this.result_number[0] = (double) gameState.AmericanEconomyLevel + (double) gameState.AmericanPopularHappiness < (double) gameState.FirstNeedsGoods + (double) gameState.SelfFulfillment ? 1 : 2;
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter thirdCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
      switch (index)
      {
        case 0:
          conditionsFormatter.HasFactionsDominateByList(gameState, new HashSet<Factions>()
          {
            Factions.NeoTrotskyist,
            Factions.Reformist,
            Factions.LiberalDemocracy
          }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddCountryRelations(gameState, 25f, Countries.USA, true, change_name: true).AddCountryZoneRelations(3f, needParagraph: true).AddIntelligentsiaLoyalty(35f, true).AddRadicalsPower(30f, true).AddUnityLevel(-30f, true).AddFreedomLevel(20f, true).AddLiberalizationLevel(30f, true).AddAmericanPopularHappiness(gameState, 10f, true).AddReserveAction(15, true).AddSelfFulfillment(5f, true).AddChangeDoctrine(gameState, DoctrineType.MigrationPolicy, AbstractDoctrine.DoctrineBranchType.Bottom, 0);
          unitOfWorkArray2[index].AddCountryRelations(gameState, 15f, Countries.USA, true, change_name: true).AddCountryZoneRelations(3f, needParagraph: true).AddIntelligentsiaLoyalty(35f, true).AddSelfFulfillment(5f, true).AddUnityLevel(15f, true).AddLiberalizationLevel(-10f, true).AddRadicalsPower(-15f, true).AddFreedomLevel(10f, true).AddReserveAction(30, true).AddAmericanPopularHappiness(gameState, -20f, true).AddChangeDoctrine(gameState, DoctrineType.MigrationPolicy, AbstractDoctrine.DoctrineBranchType.Bottom, 0);
          break;
        case 1:
          conditionsFormatter.HasFactionsDominateByList(gameState, new HashSet<Factions>()
          {
            Factions.Moderate,
            Factions.Reformist
          }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddCountryRelations(gameState, 15f, Countries.USA, change_name: true).AddCountryZoneRelations(2f).AddReserveAction(35).AddRadicalsPower(25f).AddUnityLevel(-5f).AddLiberalizationLevel(15f).AddFreedomLevel(5f).AddIntelligentsiaLoyalty(15f).AddFactionLoyalNumByList(gameState, 7f, new List<Factions>()
          {
            Factions.Moderate,
            Factions.Reformist
          }).AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
          {
            Factions.NeoStalinist,
            Factions.Conservative
          }).AddFactionPowerNumByList(gameState, 3, new List<Factions>()
          {
            Factions.Moderate,
            Factions.Reformist
          }).AddChangeDoctrine(gameState, DoctrineType.MigrationPolicy, AbstractDoctrine.DoctrineBranchType.TopRight, 0);
          break;
        case 2:
          unitOfWorkArray1[index].AddIntelligentsiaLoyalty(-15f).AddSelfFulfillment(-5f).AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
          {
            Factions.NeoStalinist,
            Factions.Conservative
          }).AddFactionPowerNumByList(gameState, 5, new List<Factions>()
          {
            Factions.NeoStalinist,
            Factions.Conservative
          });
          break;
        case 3:
          unitOfWorkArray1[index].AddChangeDoctrine(gameState, DoctrineType.MigrationPolicy, AbstractDoctrine.DoctrineBranchType.Central, 0).AddCountryRelations(gameState, 10f, Countries.USA, change_name: true).AddCountryZoneRelations(2f).AddRadicalsPower(-10f).AddFreedomLevel(5f).AddUnityLevel(-5f).AddRadicalsPower(5f).AddIntelligentsiaLoyalty(5f).AddReserveAction(10).AddFactionLoyalNumByList(gameState, 7f, new List<Factions>()
          {
            Factions.Moderate,
            Factions.NationalLiberal,
            Factions.SocialPatriot
          }).AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
          {
            Factions.NeoStalinist,
            Factions.Conservative
          }).AddFactionPowerNumByList(gameState, 3, new List<Factions>()
          {
            Factions.Moderate,
            Factions.NationalLiberal,
            Factions.SocialPatriot
          });
          conditionsFormatter.HasFactionsDominateByList(gameState, new HashSet<Factions>()
          {
            Factions.Moderate,
            Factions.NationalLiberal,
            Factions.SocialPatriot
          }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          break;
      }
      eventDrawInfo.optionsConditions[index] = this.GenerateConditions(conditionsFormatter, secondCondition, thirdCondition);
      eventDrawInfo.optionsEnabled[index] = this.CheckConditions(conditionsFormatter, secondCondition, thirdCondition);
      eventDrawInfo.optionsNamesAlt[index] = this.GenerateOptionsNamesAlt(unitOfWorkArray1[index], unitOfWorkArray2[index]);
      unitOfWorkArray1[index] = this.ConvertDesctiptinonResult(gameState, this.result_number[index], unitOfWorkArray1[index], unitOfWorkArray2[index]);
    }
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.DoEvent(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return this.FormatEndingText(gameState, choice);
  }

  private string FormatEndingText(
    GameState gamestate,
    int choice,
    params string[] additionalStrings)
  {
    StringBuilder stringBuilder = new StringBuilder();
    if (this.result_number[choice] > 0)
      stringBuilder.AppendLine($"<align=center><b>{LanguageManager.inst["events", $"outcome{this.result_number[choice]}"]}</b></align>");
    object[] array = ((IEnumerable<object>) new object[6]
    {
      (object) this.countryName,
      (object) this.parliamentName,
      (object) this.postName,
      (object) this.leaderName,
      (object) this.rulingPartyName,
      (object) this.postCall
    }).Concat<object>((IEnumerable<object>) additionalStrings).ToArray<object>();
    stringBuilder.AppendLine(string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice]}" : $"events{this.Id}Result{choice}"], array));
    return stringBuilder.ToString();
  }

  private UnitOfWork ConvertDesctiptinonResult(
    GameState gameState,
    int number,
    UnitOfWork desc,
    UnitOfWork desc2,
    bool yes = true)
  {
    if (number > 0 & yes)
      desc = number == 1 ? desc : desc2;
    return desc;
  }

  private string GenerateConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter thirdCondition)
  {
    string conditions = (string) null;
    if (firstCondition.HasConditions && secondCondition.HasConditions && thirdCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2 + secondCondition.Finalize().Item2 + thirdCondition.Finalize().Item2;
    else if (firstCondition.HasConditions && secondCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2 + secondCondition.Finalize().Item2;
    else if (firstCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2;
    else if (secondCondition.HasConditions)
      conditions = secondCondition.Finalize().Item2;
    return conditions;
  }

  private bool CheckConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter thirdCondition)
  {
    if (firstCondition.HasConditions && secondCondition.HasConditions && thirdCondition.HasConditions)
      return firstCondition.Finalize().Item1 && secondCondition.Finalize().Item1 && thirdCondition.Finalize().Item1;
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      return firstCondition.Finalize().Item1 && secondCondition.Finalize().Item1;
    if (firstCondition.HasConditions)
      return firstCondition.Finalize().Item1;
    return !secondCondition.HasConditions || secondCondition.Finalize().Item1;
  }

  private void DoEvent(GameState gameState, int choice)
  {
    if (!this.IfThisEventWasEverDone(gameState))
      this.MarkEventAsDone(gameState, choice);
    else
      gameState.eventsDone[this.Id].choice = choice;
  }

  private string GenerateOptionsNamesAlt(UnitOfWork desc, UnitOfWork desc2)
  {
    string optionsNamesAlt = string.Empty;
    if (desc.HasFormattedTexts && desc2.HasFormattedTexts)
      optionsNamesAlt = $"{$"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>"}\n<color=blue>{LanguageManager.inst["events", "events77Adds0"]}</color>\n{desc.FinalizeInColor()}\n<color=blue>{LanguageManager.inst["events", "events77Adds1"]}</color>\n{desc2.FinalizeInColor()}\n";
    else if (desc.HasFormattedTexts)
      optionsNamesAlt = $"{$"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>"}\n{desc.FinalizeInColor()}";
    else if (desc2.HasFormattedTexts)
      optionsNamesAlt = $"{$"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>"}\n{desc2.FinalizeInColor()}";
    return optionsNamesAlt;
  }
}
