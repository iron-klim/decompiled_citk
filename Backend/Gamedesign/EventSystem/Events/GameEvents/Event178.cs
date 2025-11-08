using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(178)]
public class Event178 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = new DateTime(1988, 10, 1),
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
    if (!PoliticUtils.CheckAllMinisters(gameState) || this.IfThisEventWasEverDone(gameState))
      return false;
    return gameState.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.Bottom || gameState.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.TopRight && gameState.doctrines[DoctrineType.MigrationPolicy].number == 1 || (double) gameState.HealthCare < 40.0 || gameState.doctrines[DoctrineType.PolicyOfRecruitment].branch == AbstractDoctrine.DoctrineBranchType.TopRight;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState, gameState.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState, 4, true);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President, true);
    this.rulingPartyName = CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1;
    this.postCall = MinisterUtils.GetLeaderCallName(gameState, true);
    int num = 2;
    if (gameState.doctrines[DoctrineType.PolicyOfRecruitment].branch == AbstractDoctrine.DoctrineBranchType.TopRight)
      num = 0;
    else if (gameState.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.Bottom || gameState.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.Central || gameState.doctrines[DoctrineType.MigrationPolicy].branch == AbstractDoctrine.DoctrineBranchType.TopRight && gameState.doctrines[DoctrineType.MigrationPolicy].number == 1)
      num = 1;
    eventDrawInfo.optionsCount = 4;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc{num}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    this.result_number = new int[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
      textFormatter.AddActiveModifies(gameState, 94, true);
      if (index < 2)
        textFormatter.AddHealthCare(-0.2f).AddHealthCareAccess(-0.2f).AddFreedomLevel(-0.2f).AddRadicalsPower(0.2f).AddSelfFulfillment(-0.33333334f);
      else
        textFormatter.AddHealthCare(-0.4f).AddHealthCareAccess(-0.4f).AddFreedomLevel(-0.4f).AddRadicalsPower(0.4f).AddSelfFulfillment(-0.6666667f);
      textFormatter.AddText(LanguageManager.inst["events", "events178Adds0"]);
      switch (index)
      {
        case 0:
          conditionsFormatter1.AddReserveCondition(gameState, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddReserveAction(-25);
          unitOfWorkArray1[index].AddHealthCare(5f).AddHealthCareAccess(5f).AddSelfFulfillment(5f).AddRadicalsPower(-5f).AddLiberalizationLevel(-5f);
          unitOfWorkArray1[index].AddUnityLevel(-5f);
          unitOfWorkArray1[index].AddTraitPoliticLoyality(-25f, Traits.ConspiracyTheorist);
          break;
        case 1:
          unitOfWorkArray1[index].AddTraitPoliticLoyality(-25f, Traits.ConspiracyTheorist);
          unitOfWorkArray1[index].AddUnityLevel(-5f);
          break;
        case 2:
          unitOfWorkArray1[index].AddTraitPoliticLoyality(25f, Traits.ConspiracyTheorist);
          unitOfWorkArray1[index].AddHealthCare(-10f).AddHealthCareAccess(-10f).AddRadicalsPower(10f).AddLiberalizationLevel(10f).AddUnityLevel(-10f);
          break;
        case 3:
          conditionsFormatter2.HasFactionsDominateByList(gameState, new HashSet<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NationalLiberal
          }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter2.AddCondition(LanguageManager.inst["events", "events178Adds1"], gameState.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (p => gameState.politicPositions[p.Key].HasValue && p.Value.traits.Contains(Traits.ConspiracyTheorist))));
          conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false);
          conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, false);
          unitOfWorkArray1[index].AddTraitPoliticLoyality(30f, Traits.ConspiracyTheorist);
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, 10f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NationalLiberal
          });
          unitOfWorkArray1[index].AddHealthCare(-10f).AddHealthCareAccess(-10f).AddRadicalsPower(10f).AddLiberalizationLevel(10f).AddUnityLevel(-10f);
          unitOfWorkArray1[index].AddChangeDoctrine(gameState, DoctrineType.RelationToReligion, AbstractDoctrine.DoctrineBranchType.BottomRight, 0);
          break;
      }
      eventDrawInfo.optionsConditions[index] = this.GenerateConditions(conditionsFormatter1, conditionsFormatter2);
      eventDrawInfo.optionsEnabled[index] = this.CheckConditions(conditionsFormatter1, conditionsFormatter2);
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsNamesAlt[index] += textFormatter.Finalize();
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsNamesAlt[index] += this.GenerateOptionsNamesAlt(unitOfWorkArray1[index], unitOfWorkArray2[index]);
      unitOfWorkArray1[index] = this.ConvertDesctiptinonResult(gameState, this.result_number[index], unitOfWorkArray1[index], unitOfWorkArray2[index]);
      unitOfWorkArray1[index].AddActiveModifies(gameState, 94, true, level: index < 2 ? 1 : 2, progressToNextLevel: index < 2 ? 100f : 200f);
    }
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    string str = (double) gameState.Education <= 80.0 || (double) gameState.EducationAccess <= 80.0 ? LanguageManager.inst["events", "events178Adds2"] : (string) null;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice]}" : $"events{this.Id}Result{choice}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall, (object) str);
  }

  private UnitOfWork ConvertDesctiptinonResult(
    GameState gameState,
    int number,
    UnitOfWork desc,
    UnitOfWork desc2)
  {
    if (number > 0)
      desc = number == 1 ? desc : desc2;
    return desc;
  }

  private string GenerateConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    string conditions = (string) null;
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2 + secondCondition.Finalize().Item2;
    else if (firstCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2;
    else if (secondCondition.HasConditions)
      conditions = secondCondition.Finalize().Item2;
    return conditions;
  }

  private bool CheckConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      return firstCondition.Finalize().Item1 && secondCondition.Finalize().Item1;
    if (firstCondition.HasConditions)
      return firstCondition.Finalize().Item1;
    return !secondCondition.HasConditions || secondCondition.Finalize().Item1;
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
