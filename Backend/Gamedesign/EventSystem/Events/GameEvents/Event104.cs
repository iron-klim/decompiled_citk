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

[Event(104)]
public class Event104 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 183,
    startDate = new DateTime(1986, 8, 1),
    endDate = new DateTime(1987, 6, 1),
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
    if (this.IfThisEventWasEverDone(gameState))
      return false;
    return gameState.eventsDone.ContainsKey(103) && gameState.eventsDone[103].choice == 1 && gameState.date.Month == 8 && gameState.date.Year == 1986 || gameState.eventsDone.ContainsKey(103) && gameState.eventsDone[103].choice != 1 && gameState.date.Month == 12 && gameState.date.Year == 1986 || gameState.date.Year > 1986;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState, gameState.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState, 4, true);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President, true);
    this.rulingPartyName = CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1;
    this.postCall = MinisterUtils.GetLeaderCallName(gameState, true);
    eventDrawInfo.optionsCount = 6;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) this.countryName, (object) LanguageManager.inst["events", $"events{this.Id}Adds{(gameState.gameCharacter == Characters.Kosolapov ? 2 : 0)}"], (object) LanguageManager.inst["events", $"events{this.Id}Adds{(gameState.gameCharacter == Characters.Romanov ? 2 : 1)}"]);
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
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter thirdCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
      switch (index)
      {
        case 0:
          conditionsFormatter.GetDoctrineType(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.BottomLeft, 0, false);
          conditionsFormatter.HasFourFactionDominate(gameState, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, Factions.NeoTrotskyist, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddFourFactionLoyalNum(gameState, 5f, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, Factions.NeoTrotskyist);
          unitOfWorkArray1[index].AddThreeFactionLoyalNum(gameState, -10f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative);
          unitOfWorkArray1[index].AddPowerOfPoliticByFourFaction(gameState, 3, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, Factions.NeoTrotskyist);
          unitOfWorkArray1[index].AddChangeDoctrine(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.BottomLeft, 0);
          break;
        case 1:
          conditionsFormatter.GetDoctrineType(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false);
          conditionsFormatter.CheckDoctrine(gameState, DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Top, 0, false);
          conditionsFormatter.HasFourFactionDominate(gameState, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, Factions.NeoTrotskyist, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddChangeDoctrine(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.BottomRight, 0);
          unitOfWorkArray1[index].AddFourFactionLoyalNum(gameState, 5f, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, Factions.NeoTrotskyist);
          unitOfWorkArray1[index].AddThreeFactionLoyalNum(gameState, -10f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative);
          unitOfWorkArray1[index].AddPowerOfPoliticByFourFaction(gameState, 3, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, Factions.NeoTrotskyist);
          break;
        case 2:
          conditionsFormatter.HasFourFactionDominate(gameState, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, Factions.NationalLiberal, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter.GetDoctrineType(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.Bottom, 1, false);
          unitOfWorkArray1[index].AddChangeDoctrine(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.Bottom, 1);
          unitOfWorkArray1[index].AddFourFactionLoyalNum(gameState, 5f, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, Factions.NationalLiberal);
          unitOfWorkArray1[index].AddThreeFactionLoyalNum(gameState, -10f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative);
          unitOfWorkArray1[index].AddPowerOfPoliticByFourFaction(gameState, 3, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, Factions.NeoTrotskyist);
          break;
        case 3:
          if (gameState.gameCharacter != Characters.Kosolapov)
            conditionsFormatter.HasThreeFactionDominate(gameState, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter.GetDoctrineType(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.TopRight, 0, false);
          unitOfWorkArray1[index].AddChangeDoctrine(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.TopRight, 0);
          unitOfWorkArray1[index].AddThreeFactionLoyalNum(gameState, 5f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative);
          unitOfWorkArray1[index].AddFourFactionLoyalNum(gameState, -10f, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, Factions.NationalLiberal);
          unitOfWorkArray1[index].AddPowerOfPoliticByThreeFaction(gameState, 3, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative);
          break;
        case 4:
          if (gameState.gameCharacter != Characters.Romanov)
            conditionsFormatter.HasThreeFactionDominate(gameState, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter.GetDoctrineType(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.TopLeft, 0, false);
          unitOfWorkArray1[index].AddChangeDoctrine(gameState, DoctrineType.TypeOfEconomy, AbstractDoctrine.DoctrineBranchType.TopLeft, 0);
          unitOfWorkArray1[index].AddThreeFactionLoyalNum(gameState, 5f, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative);
          unitOfWorkArray1[index].AddFourFactionLoyalNum(gameState, -10f, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy, Factions.NationalLiberal);
          unitOfWorkArray1[index].AddPowerOfPoliticByThreeFaction(gameState, 3, Factions.SocialPatriot, Factions.NeoStalinist, Factions.Conservative);
          break;
        case 5:
          DoctrineTransitionState doctrineTransitionState;
          if (!gameState.doctrineTransitions.TryGetValue(DoctrineType.TypeOfEconomy, out doctrineTransitionState) || !doctrineTransitionState.prolongedTransition || doctrineTransitionState.isDone)
          {
            unitOfWorkArray1[index].AddMinisterLoyalty(-25f);
            unitOfWorkArray1[index].AddFactionLoyalNum(gameState, Factions.Conservative, 5f);
            unitOfWorkArray1[index].AddThreeFactionLoyalNum(gameState, -10f, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy);
            unitOfWorkArray1[index].AddPoliticalPower(-100f);
            unitOfWorkArray1[index].AddSubjectDipVector(gameState, Countries.USSR, -10f);
            break;
          }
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
