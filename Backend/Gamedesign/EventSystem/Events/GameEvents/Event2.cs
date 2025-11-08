using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(2)]
public class Event2 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 10,
    startDate = new DateTime(1985, 4, 1),
    endDate = new DateTime(1985, 4, 15),
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private string[] politiki = new string[6];
  private string[] politiki2 = new string[6];

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (!this.IfThisEventWasEverDone(gameState) && gameState.partyStates.Any<KeyValuePair<Factions, MultiPartyClass>>((Func<KeyValuePair<Factions, MultiPartyClass>, bool>) (t => t.Value.nameType == 3)))
    {
      PoliticPosition? politicPosition1 = gameState.politicPositions[Characters.Chernenko];
      PoliticPosition politicPosition2 = PoliticPosition.President;
      if (!(politicPosition1.GetValueOrDefault() == politicPosition2 & politicPosition1.HasValue))
      {
        PoliticPosition? politicPosition3 = gameState.politicPositions[Characters.Gorbachev];
        PoliticPosition politicPosition4 = PoliticPosition.SecondSecretary;
        if (politicPosition3.GetValueOrDefault() == politicPosition4 & politicPosition3.HasValue)
          return true;
        PoliticPosition? politicPosition5 = gameState.politicPositions[Characters.Gorbachev];
        PoliticPosition politicPosition6 = PoliticPosition.President;
        if (!(politicPosition5.GetValueOrDefault() == politicPosition6 & politicPosition5.HasValue))
          return false;
        PoliticPosition? politicPosition7 = gameState.politicPositions[Characters.Ligachyov];
        PoliticPosition politicPosition8 = PoliticPosition.SecondSecretary;
        return politicPosition7.GetValueOrDefault() == politicPosition8 & politicPosition7.HasValue;
      }
    }
    return false;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    int[] numArray = new int[6]
    {
      32 /*0x20*/,
      20,
      11,
      25,
      15,
      0
    };
    for (int index = 0; index < numArray.Length; ++index)
      this.politiki[index] = $"<link=pol.{numArray[index]}><sprite=108><b>{PoliticUtils.GetPoliticFullName(gameState, (Characters) numArray[index])}</b></link=>";
    for (int index = 0; index < numArray.Length; ++index)
      this.politiki2[index] = $"<link=pol.{numArray[index]}><sprite=108><b>{PoliticUtils.GetSurname((Characters) numArray[index])}</b></link=>";
    eventDrawInfo.eventTitle = LanguageManager.inst["events", "events2Title"];
    EventDrawInfo eventDrawInfo1 = eventDrawInfo;
    LanguageManager inst = LanguageManager.inst;
    PoliticPosition? politicPosition1 = gameState.politicPositions[Characters.Gorbachev];
    PoliticPosition politicPosition2 = PoliticPosition.President;
    string str1 = $"events2Desc{(politicPosition1.GetValueOrDefault() == politicPosition2 & politicPosition1.HasValue ? 0 : 1)}";
    string str2 = string.Format(inst["events", str1], (object) this.politiki[0], (object) this.politiki[1], (object) this.politiki[2], (object) this.politiki[3], (object) this.politiki[4], (object) this.politiki[5]);
    eventDrawInfo1.eventDesc = str2;
    EventDrawInfo eventDrawInfo2 = eventDrawInfo;
    PoliticPosition? politicPosition3 = gameState.politicPositions[Characters.Gorbachev];
    PoliticPosition politicPosition4 = PoliticPosition.President;
    int num = politicPosition3.GetValueOrDefault() == politicPosition4 & politicPosition3.HasValue ? 5 : 6;
    eventDrawInfo2.optionsCount = num;
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.image = 2;
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatterArray1 = new Backend.Gamedesign.Utils.TextFormatter.TextFormatter[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatterArray2 = new Backend.Gamedesign.Utils.TextFormatter.TextFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      textFormatterArray1[index] = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
      textFormatterArray2[index] = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
      textFormatterArray1[index].AddCharacterTakesPost(gameState, (Characters) numArray[index], PoliticPosition.SecondSecretary, true);
      textFormatterArray1[index].AddText(CharacterUtils.GetPoliticDescriptionForLink(gameState, (Characters) numArray[index]).description);
      textFormatterArray2[index].AddPoliticalPower(25f);
      switch (index)
      {
        case 0:
          textFormatterArray2[index].AddFactionPowerNum(gameState, Factions.SocialPatriot, 5f);
          textFormatterArray2[index].AddFactionPowerNum(gameState, Factions.NeoStalinist, 20f);
          break;
        case 1:
          textFormatterArray2[index].AddFactionPowerNum(gameState, Factions.Conservative, 16f);
          break;
        case 2:
          textFormatterArray2[index].AddFactionPowerNum(gameState, Factions.Moderate, 17f);
          break;
        case 3:
          textFormatterArray2[index].AddFactionPowerNum(gameState, Factions.Reformist, 25f);
          break;
        case 4:
          textFormatterArray2[index].AddFactionPowerNum(gameState, Factions.Reformist, 10f);
          textFormatterArray2[index].AddFactionPowerNum(gameState, Factions.LiberalDemocracy, 15f);
          break;
        case 5:
          textFormatterArray2[index].AddFactionPowerNum(gameState, Factions.Reformist, 10f);
          break;
      }
    }
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      eventDrawInfo.optionsEnabled[index] = true;
      ref string local1 = ref eventDrawInfo.optionsNamesAlt[index];
      local1 = $"{local1}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n";
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsNamesAlt[index] += textFormatterArray2[index].Finalize();
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsNamesAlt[index] += textFormatterArray1[index].Finalize().TrimEnd();
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events2Answer{index}"];
      ref string local2 = ref eventDrawInfo.optionsNamesAlt[index];
      local2 = $"{local2}\n{CharacterUtils.GetEffectByPerson(gameState, (Characters) numArray[index], PoliticPosition.SecondSecretary)}";
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    switch (choice)
    {
      case 0:
        gameState.PoliticalPower += 25f;
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.SocialPatriot, 5f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.NeoStalinist, 10f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.Conservative, -3f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.Moderate, -6f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.Reformist, -7f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.LiberalDemocracy, -10f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.NationalLiberal, -8f);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.Conservative, -5f);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.Moderate, -3f);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.Reformist, -5f);
        gameState.parliamentState.TransformFromTo(Factions.Moderate, Factions.NeoStalinist, 20);
        gameState.parliamentState.TransformFromTo(Factions.Reformist, Factions.SocialPatriot, 5);
        gameState.politicPositions[Characters.Kosolapov] = new PoliticPosition?(PoliticPosition.SecondSecretary);
        gameState.characters[Characters.Kosolapov].RelationsToPlayer += 5f;
        gameState.characters[Characters.Kosolapov].Power += 10f;
        break;
      case 1:
        gameState.PoliticalPower += 25f;
        gameState.politicPositions[Characters.Demichev] = new PoliticPosition?(PoliticPosition.SecondSecretary);
        gameState.characters[Characters.Demichev].Power += 5f;
        gameState.characters[Characters.Demichev].RelationsToPlayer += 5f;
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.SocialPatriot, 3f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.NeoStalinist, 3f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.Conservative, 10f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.Moderate, -5f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.Reformist, -10f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.LiberalDemocracy, -10f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.NationalLiberal, -10f);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.Conservative, 5f);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.Moderate, -3f);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.Reformist, -5f);
        gameState.parliamentState.TransformFromTo(Factions.NeoStalinist, Factions.Conservative, 8);
        gameState.parliamentState.TransformFromTo(Factions.Moderate, Factions.Conservative, 8);
        break;
      case 2:
        gameState.PoliticalPower += 25f;
        gameState.politicPositions[Characters.Ligachyov] = new PoliticPosition?(PoliticPosition.SecondSecretary);
        gameState.characters[Characters.Ligachyov].Power += 5f;
        gameState.characters[Characters.Ligachyov].RelationsToPlayer += 5f;
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.SocialPatriot, -5f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.NeoStalinist, -5f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.Conservative, 5f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.Moderate, 10f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.Reformist, 5f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.LiberalDemocracy, -5f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.NationalLiberal, -5f);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.Conservative, -5f);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.Moderate, 5f);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.Reformist, 2f);
        gameState.parliamentState.TransformFromTo(Factions.Conservative, Factions.Moderate, 12);
        gameState.parliamentState.TransformFromTo(Factions.Reformist, Factions.Moderate, 5);
        break;
      case 3:
        gameState.PoliticalPower += 25f;
        gameState.politicPositions[Characters.Dolgikh] = new PoliticPosition?(PoliticPosition.SecondSecretary);
        gameState.characters[Characters.Dolgikh].Power += 5f;
        gameState.characters[Characters.Dolgikh].RelationsToPlayer += 5f;
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.SocialPatriot, -10f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.NeoStalinist, -10f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.Conservative, -5f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.Moderate, 2f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.Reformist, 10f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.LiberalDemocracy, 3f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.NationalLiberal, 3f);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.Conservative, -5f);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.Moderate, -2f);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.Reformist, 5f);
        gameState.parliamentState.TransformFromTo(Factions.Conservative, Factions.Reformist, 10);
        gameState.parliamentState.TransformFromTo(Factions.Moderate, Factions.Reformist, 15);
        break;
      case 4:
        gameState.PoliticalPower += 25f;
        gameState.politicPositions[Characters.Yakovlev] = new PoliticPosition?(PoliticPosition.SecondSecretary);
        gameState.characters[Characters.Yakovlev].Power += 5f;
        gameState.characters[Characters.Yakovlev].RelationsToPlayer += 5f;
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.SocialPatriot, -15f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.NeoStalinist, -15f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.Conservative, -7f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.Moderate, -5f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.Reformist, 5f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.LiberalDemocracy, 5f);
        PoliticUtils.ChangeLoyalByFaction(gameState, Factions.NationalLiberal, 5f);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.Conservative, -5f);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.Moderate, -5f);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.Reformist, 5f);
        PoliticUtils.ChangePoliticianPowerByFaction(gameState, Factions.LiberalDemocracy, 5f);
        gameState.parliamentState.TransformFromTo(Factions.Conservative, Factions.Reformist, 10);
        gameState.parliamentState.TransformFromTo(Factions.Moderate, Factions.LiberalDemocracy, 15);
        break;
      case 5:
        gameState.characters[Characters.Gorbachev].Power += 5f;
        gameState.characters[Characters.Gorbachev].RelationsToPlayer += 10f;
        gameState.parliamentState.TransformFromTo(Factions.Moderate, Factions.Reformist, 10);
        break;
    }
    return string.Format(LanguageManager.inst["events", $"events2Result{choice}"], (object) this.politiki[choice], (object) this.politiki2[choice]);
  }
}
