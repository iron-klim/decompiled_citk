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

[Event(16 /*0x10*/)]
public class Event16 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 204,
    startDate = new DateTime(1985, 3, 11),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Dialog
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CanBeAddedOnlyManually => true;

  public override bool CheckConditions(GameState gameState)
  {
    ConspiracyInfo conspiracyInfo = gameState.conspiracies.FirstOrDefault<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (cons => cons.status == ConspiracyInfo.ConspiracyStatus.NeedEvent && cons.type == ConspiracyType.ChangeOfTheLaw));
    if (conspiracyInfo == null || !conspiracyInfo.leader.HasValue || gameState.characters[conspiracyInfo.leader.Value].status != CharacterInfo.PoliticStatus.Alive)
      return false;
    Characters? leader = conspiracyInfo.leader;
    Characters gameCharacter = gameState.gameCharacter;
    return !(leader.GetValueOrDefault() == gameCharacter & leader.HasValue);
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    string leaderCallName = MinisterUtils.GetLeaderCallName(gameState);
    ConspiracyInfo conspiracyInfo = gameState.conspiracies.FirstOrDefault<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (cons => cons.status == ConspiracyInfo.ConspiracyStatus.NeedEvent && cons.type == ConspiracyType.ChangeOfTheLaw));
    (DoctrineType, DoctrineState) valueTuple = conspiracyInfo.conspiracyLawTarget ?? (DoctrineType.COMECON, gameState.doctrines[DoctrineType.COMECON]);
    eventDrawInfo.eventTitle = string.Format(LanguageManager.inst["events", DoctrineUtils.IsOneParty(gameState) ? "events16Title0" : "events16Title1"], (object) LanguageManager.inst["doctrine_type_names", $"doctrine{(int) valueTuple.Item1}"]);
    string str1 = $"<u>{LanguageManager.inst["doctrine_type_names", $"doctrine{(int) valueTuple.Item1}"]}</u>";
    string str2 = $"<u>{DoctrineUtils.GetDoctrineVariantName(valueTuple.Item1, valueTuple.Item2.branch, valueTuple.Item2.number)}</u>";
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", DoctrineUtils.IsOneParty(gameState) ? "events16Desc0" : "events16Desc1"], (object) leaderCallName, (object) str1, (object) str2);
    eventDrawInfo.optionsCount = 3;
    eventDrawInfo.character = conspiracyInfo.leader;
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatterArray = new Backend.Gamedesign.Utils.TextFormatter.TextFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      textFormatterArray[index] = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
      if (index == 2)
        conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events16Answer{index}"], (object) LanguageManager.inst["doctrine_type_names", $"doctrine{(int) valueTuple.Item1}"]);
      eventDrawInfo.optionsEnabled[index] = true;
    }
    textFormatterArray[0].AddChangeDoctrine(gameState, valueTuple.Item1, valueTuple.Item2.branch, valueTuple.Item2.number);
    textFormatterArray[0].AddFactionPowerNum(gameState, PoliticUtils.GetFactionFromPolitician(gameState, conspiracyInfo.leader.Value), 10f);
    textFormatterArray[0].AddText(LanguageManager.inst["events", "events14Adds0"], "#006400");
    textFormatterArray[0].AddText(LanguageManager.inst["events", "events14Adds1"], "#006400");
    textFormatterArray[0].AddFactionLoyalNum(gameState, PoliticUtils.GetFactionFromPolitician(gameState, conspiracyInfo.leader.Value), 7f);
    textFormatterArray[0].AddPoliticalPower(-50f);
    textFormatterArray[1].AddText(LanguageManager.inst["events", "events16Adds0"], "#FF0000");
    textFormatterArray[1].AddPoliticalPower(-50f);
    textFormatterArray[1].AddIntelligentsiaLoyalty(-25f);
    textFormatterArray[1].AddSpecialServicesLoyalty(-25f);
    textFormatterArray[1].AddMilitaryStaffLoyalty(-25f);
    conditionsFormatterArray[2].AddPoliticalPowerCondition(gameState, 75, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    textFormatterArray[2].AddFactionPowerNum(gameState, PoliticUtils.GetFactionFromPolitician(gameState, conspiracyInfo.leader.Value), -15f);
    textFormatterArray[2].AddUnityLevel(20f);
    textFormatterArray[2].AddText(LanguageManager.inst["events", "events16Adds1"], "#FF0000");
    textFormatterArray[2].AddText(LanguageManager.inst["events", "events13Adds0"] + ": -5", "#FF0000");
    textFormatterArray[2].AddPoliticalPower(-75f);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index == 2 && conditionsFormatterArray[index].Finalize().Item1)
        eventDrawInfo.optionsEnabled[index] = true;
      if (index == 2)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
      }
      ref string local = ref eventDrawInfo.optionsNamesAlt[index];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>";
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsNamesAlt[index] += "\n";
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsNamesAlt[index] += textFormatterArray[index].Finalize();
    }
    eventDrawInfo.optionsNames[2] = !DoctrineUtils.IsOneParty(gameState) ? LanguageManager.inst["events", "events16Answer2var1"] : LanguageManager.inst["events", "events16Answer2var0"];
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    ConspiracyInfo conspiracyInfo = gameState.conspiracies.FirstOrDefault<ConspiracyInfo>((Func<ConspiracyInfo, bool>) (cons => cons.status == ConspiracyInfo.ConspiracyStatus.NeedEvent && cons.type == ConspiracyType.ChangeOfTheLaw));
    Characters? leader = conspiracyInfo.leader;
    int factionFromPolitician = (int) PoliticUtils.GetFactionFromPolitician(gameState, leader.Value);
    (DoctrineType, DoctrineState) valueTuple = conspiracyInfo.conspiracyLawTarget ?? (DoctrineType.COMECON, gameState.doctrines[DoctrineType.COMECON]);
    string leaderCallName = MinisterUtils.GetLeaderCallName(gameState, true);
    switch (choice)
    {
      case 0:
        DoctrineUtils.ChangeDoctrine(gameState, valueTuple.Item1, valueTuple.Item2.number, valueTuple.Item2.branch);
        gameState.PoliticalPower -= 50f;
        gameState.parliamentState[PoliticUtils.GetFactionFromPolitician(gameState, conspiracyInfo.leader.Value)] += 10;
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, PoliticUtils.GetFactionFromPolitician(gameState, conspiracyInfo.leader.Value), 3f);
        PoliticUtils.ChangeLoyalByFaction(gameState, PoliticUtils.GetFactionFromPolitician(gameState, conspiracyInfo.leader.Value), 7f);
        using (IEnumerator<KeyValuePair<Characters, CharacterInfo>> enumerator = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => conspiracyInfo.members.Contains(pol.Key))).GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            KeyValuePair<Characters, CharacterInfo> current = enumerator.Current;
            current.Value.RelationsToPlayer += 5f;
            current.Value.Power += 5f;
          }
          break;
        }
      case 1:
        gameState.PoliticalPower -= 50f;
        gameState.IntelligentsiaLoyalty -= 25f;
        gameState.MilitaryStaffLoyalty -= 25f;
        gameState.SpecialServicesLoyalty -= 25f;
        foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => conspiracyInfo.members.Contains(pol.Key))))
          keyValuePair.Value.RelationsToPlayer -= 7f;
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, PoliticUtils.GetFactionFromPolitician(gameState, conspiracyInfo.leader.Value), -7f);
        break;
      case 2:
        gameState.PoliticalPower -= 75f;
        gameState.UnityLevel += 20f;
        gameState.parliamentState[PoliticUtils.GetFactionFromPolitician(gameState, conspiracyInfo.leader.Value)] -= 15;
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, PoliticUtils.GetFactionFromPolitician(gameState, conspiracyInfo.leader.Value), -5f);
        using (IEnumerator<KeyValuePair<Characters, CharacterInfo>> enumerator = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => conspiracyInfo.members.Contains(pol.Key))).GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            KeyValuePair<Characters, CharacterInfo> current = enumerator.Current;
            current.Value.RelationsToPlayer -= 12f;
            current.Value.Power -= 5f;
          }
          break;
        }
    }
    conspiracyInfo.status = ConspiracyInfo.ConspiracyStatus.EventDone;
    ConspiracyUtils.EndConspiracy(gameState, conspiracyInfo, false);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    DoctrineState doctrine = gameState.doctrines[DoctrineType.TypeOfGovernment];
    if (choice == 0 && valueTuple.Item1 == DoctrineType.TypeOfGovernment)
      gameState.CheeckNeedParties(doctrine, gameState.doctrines[DoctrineType.TypeOfGovernment]);
    return string.Format(LanguageManager.inst["events", DoctrineUtils.IsOneParty(gameState) ? $"events16Result{choice}var0" : $"events16Result{choice}var1"], (object) leaderCallName);
  }
}
