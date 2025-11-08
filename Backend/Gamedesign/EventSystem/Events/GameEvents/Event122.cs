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

[Event(122)]
public class Event122 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1988, 12, 1),
    endDate = new DateTime(1988, 12, 31 /*0x1F*/),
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
    return !this.IfThisEventWasEverDone(gameState) && gameState.countries[Countries.Armenia].activeInGame && gameState.countries[Countries.Armenia].puppetType < Country.PuppetType.PuppetOtherState;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState, gameState.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState, 4, true);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President, true);
    this.rulingPartyName = CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1;
    this.postCall = MinisterUtils.GetLeaderCallName(gameState, true);
    eventDrawInfo.optionsCount = 3;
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
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter thirdCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
      switch (index)
      {
        case 0:
          if (gameState.countries[Countries.USA].activeInGame)
            conditionsFormatter2.AddDefconCondition(gameState, 5, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal);
          if (gameState.countries[Countries.France].activeInGame)
            conditionsFormatter2.AddRelationsWithCountryCondition(gameState, Countries.France, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          if (gameState.countries[Countries.China].activeInGame)
            conditionsFormatter2.AddRelationsWithCountryCondition(gameState, Countries.China, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddIntelligentsiaLoyalty(5f).AddRadicalsPower(5f).AddUnityLevel(-25f).AddTraitPoliticPowerByList(-10f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.StrongArm
          }).AddSubjectDipVector(gameState, Countries.USSR, -5f).AddSubjectRels(gameState, Countries.USSR, -5f);
          break;
        case 1:
          conditionsFormatter1.AddReserveCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddReserveAction(-100);
          break;
        case 2:
          if (gameState.countries[Countries.Armenia].leaderType == Country.LeaderType.Loyal)
            unitOfWorkArray1[index].AddChangeLeaderType(gameState, Countries.Armenia, Country.LeaderType.Moderate);
          else if (gameState.countries[Countries.Armenia].leaderType == Country.LeaderType.Moderate)
            unitOfWorkArray1[index].AddChangeLeaderType(gameState, Countries.Armenia, Country.LeaderType.Separatist);
          unitOfWorkArray1[index].AddCountryRelations(gameState, -50f, Countries.Armenia, change_name: true).AddDiplomacyVector(gameState, Countries.Armenia, -35f, change_name: true).AddSubjectRels(gameState, Countries.USSR, -15f, cou2: Countries.Armenia).AddSubjectDipVector(gameState, Countries.USSR, -15f, cou2: Countries.Armenia).AddArmyLoyalty(-15f);
          break;
      }
      eventDrawInfo.optionsConditions[index] = this.GenerateConditions(conditionsFormatter1, conditionsFormatter2, thirdCondition);
      eventDrawInfo.optionsEnabled[index] = this.CheckConditions(conditionsFormatter1, conditionsFormatter2, thirdCondition);
      eventDrawInfo.optionsNamesAlt[index] = this.GenerateOptionsNamesAlt(unitOfWorkArray1[index], unitOfWorkArray2[index]);
      unitOfWorkArray1[index] = this.ConvertDesctiptinonResult(gameState, this.result_number[index], unitOfWorkArray1[index], unitOfWorkArray2[index]);
    }
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.DoEvent(gameState, choice);
    string str = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President) ?? "";
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) str);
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
