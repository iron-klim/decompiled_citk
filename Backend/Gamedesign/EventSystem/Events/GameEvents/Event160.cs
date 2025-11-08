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

[Event(160 /*0xA0*/)]
public class Event160 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = new DateTime(1992, 8, 23),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private List<List<Characters>> characterGroups = new List<List<Characters>>()
  {
    new List<Characters>(),
    new List<Characters>(),
    new List<Characters>(),
    new List<Characters>(),
    new List<Characters>(),
    new List<Characters>(),
    new List<Characters>(),
    new List<Characters>(),
    new List<Characters>(),
    new List<Characters>(),
    new List<Characters>()
  };
  private List<Factions> legalFactionKeys = new List<Factions>();

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState) => false;

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = gameState1.factionsStates.Count<KeyValuePair<Factions, FactionState>>((Func<KeyValuePair<Factions, FactionState>, bool>) (f => f.Value.factionBanState == FactionState.FactionBanState.Legal)) + 2;
    this.legalFactionKeys.AddRange(gameState1.factionsStates.Where<KeyValuePair<Factions, FactionState>>((Func<KeyValuePair<Factions, FactionState>, bool>) (f => f.Value.factionBanState == FactionState.FactionBanState.Legal)).Select<KeyValuePair<Factions, FactionState>, Factions>((Func<KeyValuePair<Factions, FactionState>, Factions>) (f => f.Key)));
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true), (object) HighCouncilUtils.GetOfficialParliamentName(gameState1, includeCountryName: true));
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
      eventDrawInfo.optionsNames[index] = "";
      if (index < gameState1.factionsStates.Count<KeyValuePair<Factions, FactionState>>((Func<KeyValuePair<Factions, FactionState>, bool>) (f => f.Value.factionBanState == FactionState.FactionBanState.Legal)))
        eventDrawInfo.optionsNames[index] = $"{LanguageManager.inst["events", $"events{this.Id}Answer0"]} {HighCouncilUtils.GetCurrentFactionName(gameState1, this.legalFactionKeys[index], short_name: true)}";
    }
    int index1 = 0;
    foreach (Factions legalFactionKey in this.legalFactionKeys)
    {
      Factions fac = legalFactionKey;
      Factions leading_faction = fac;
      int count1 = gameState1.politBuro.Count - 1;
      IEnumerable<KeyValuePair<Characters, CharacterInfo>> source = gameState1.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState1.gameCharacter));
      List<Characters> list_powerfullByfaction = source.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.traits.Contains((Traits) (30 + leading_faction)))).OrderByDescending<KeyValuePair<Characters, CharacterInfo>, float>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Value.Power)).Take<KeyValuePair<Characters, CharacterInfo>>(count1).Select<KeyValuePair<Characters, CharacterInfo>, Characters>((Func<KeyValuePair<Characters, CharacterInfo>, Characters>) (pol => pol.Key)).ToList<Characters>();
      List<Characters> newPolitburoMembers = new List<Characters>();
      List<Characters> additionalMembers = new List<Characters>();
      if (list_powerfullByfaction.Count < count1)
      {
        int count2 = count1 - list_powerfullByfaction.Count;
        additionalMembers = source.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => !list_powerfullByfaction.Contains(pol.Key))).OrderByDescending<KeyValuePair<Characters, CharacterInfo>, float>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Value.Power)).Take<KeyValuePair<Characters, CharacterInfo>>(count2).Select<KeyValuePair<Characters, CharacterInfo>, Characters>((Func<KeyValuePair<Characters, CharacterInfo>, Characters>) (pol => pol.Key)).ToList<Characters>();
      }
      if (PoliticUtils.GetFactionFromPolitician(gameState1.characters[gameState1.gameCharacter]) == fac)
        list_powerfullByfaction.Add(gameState1.gameCharacter);
      else
        additionalMembers.Add(gameState1.gameCharacter);
      newPolitburoMembers.AddRange((IEnumerable<Characters>) additionalMembers);
      newPolitburoMembers.AddRange((IEnumerable<Characters>) list_powerfullByfaction);
      this.characterGroups[index1].AddRange((IEnumerable<Characters>) newPolitburoMembers);
      unitOfWorkArray[index1].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
      {
        if (list_powerfullByfaction.Count > 0)
          textFormatter.AddText($"<b>{LanguageManager.inst["events", "events160Adds0"]} {HighCouncilUtils.GetCurrentFactionName(gameState1, fac, short_name: true)}:</b>\n{string.Join(", ", list_powerfullByfaction.Select<Characters, string>((Func<Characters, string>) (member => PoliticUtils.GetPoliticFullName(gameState1, member))))}");
        if (additionalMembers.Count > 0)
          textFormatter.AddText($"<b>{LanguageManager.inst["events", "events160Adds1"]}:</b>\n{string.Join(", ", additionalMembers.Select<Characters, string>((Func<Characters, string>) (member => PoliticUtils.GetPoliticFullName(gameState1, member))))}");
        if (list_powerfullByfaction.Count <= 0 && additionalMembers.Count <= 0)
          return;
        textFormatter.AddText(LanguageManager.inst["events", "events160Adds2"] + ": +10", "#C71585");
      }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
      {
        gameState2.politBuro.Clear();
        gameState2.politBuro.UnionWith((IEnumerable<Characters>) newPolitburoMembers);
        foreach (Characters key in gameState2.politBuro)
        {
          gameState2.characters[key].Power += 10f;
          gameState2.characters[key].RelationsToPlayer += 10f;
        }
      }));
      Factions fac0 = Factions.Conservative;
      foreach (Factions key in (Factions[]) Enum.GetValues(typeof (Factions)))
      {
        if (gameState1.partyStates[key].playersAlly)
          fac0 = key;
      }
      unitOfWorkArray[index1].AddFactionPowerNum(gameState1, fac, 10);
      if (!gameState1.partyStates[fac].playersAlly)
        unitOfWorkArray[index1].AddFactionLoyalNum(gameState1, fac0, -15f);
      ++index1;
    }
    for (int index2 = 0; index2 < eventDrawInfo.optionsCount - 2; ++index2)
    {
      conditionsFormatterArray[index2].HasFactionPoliticCondition(gameState1, this.legalFactionKeys[index2], 5, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsConditions[index2] += conditionsFormatterArray[index2].Finalize().Item2;
      if (!conditionsFormatterArray[index2].Finalize().Item1)
        eventDrawInfo.optionsEnabled[index2] = false;
      ref string local = ref eventDrawInfo.optionsNamesAlt[index2];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index2].Finalize()}";
    }
    int count = gameState1.politBuro.Count - 1;
    IEnumerable<KeyValuePair<Characters, CharacterInfo>> source1 = gameState1.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState1.gameCharacter));
    List<Characters> additionalMembers2 = source1.OrderByDescending<KeyValuePair<Characters, CharacterInfo>, float>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Value.Power)).Take<KeyValuePair<Characters, CharacterInfo>>(count).Select<KeyValuePair<Characters, CharacterInfo>, Characters>((Func<KeyValuePair<Characters, CharacterInfo>, Characters>) (pol => pol.Key)).ToList<Characters>();
    additionalMembers2.Add(gameState1.gameCharacter);
    unitOfWorkArray[eventDrawInfo.optionsCount - 1].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      if (additionalMembers2.Count <= 0)
        return;
      textFormatter.AddText($"<b>{LanguageManager.inst["events", "events160Adds1"]}:</b>\n{string.Join(", ", additionalMembers2.Select<Characters, string>((Func<Characters, string>) (member => PoliticUtils.GetPoliticFullName(gameState1, member))))}");
      textFormatter.AddText(LanguageManager.inst["events", "events160Adds2"] + ": +10", "#C71585");
    }), (Action<GameState, GameRules, GameScenario>) ((gameState3, gameRules, gameScenario) =>
    {
      gameState3.politBuro.Clear();
      gameState3.politBuro.UnionWith((IEnumerable<Characters>) additionalMembers2);
      foreach (Characters key in gameState3.politBuro)
      {
        gameState3.characters[key].Power += 10f;
        gameState3.characters[key].RelationsToPlayer += 10f;
      }
    }));
    gameState1.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState1.gameCharacter));
    List<Characters> additionalMembers3 = source1.OrderByDescending<KeyValuePair<Characters, CharacterInfo>, int>((Func<KeyValuePair<Characters, CharacterInfo>, int>) (pol => PoliticUtils.CalculateBotToPlayerRelations(pol.Key, gameState1, GameStateManager.inst.GameRules))).Take<KeyValuePair<Characters, CharacterInfo>>(count).Select<KeyValuePair<Characters, CharacterInfo>, Characters>((Func<KeyValuePair<Characters, CharacterInfo>, Characters>) (pol => pol.Key)).ToList<Characters>();
    additionalMembers3.Add(gameState1.gameCharacter);
    unitOfWorkArray[eventDrawInfo.optionsCount - 2].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter =>
    {
      if (additionalMembers3.Count <= 0)
        return;
      textFormatter.AddText($"<b>{LanguageManager.inst["events", "events160Adds3"]}:</b>\n{string.Join(", ", additionalMembers3.Select<Characters, string>((Func<Characters, string>) (member => PoliticUtils.GetPoliticFullName(gameState1, member))))}");
      textFormatter.AddText(LanguageManager.inst["events", "events160Adds2"] + ": +10", "#C71585");
    }), (Action<GameState, GameRules, GameScenario>) ((gameState4, gameRules, gameScenario) =>
    {
      gameState4.politBuro.Clear();
      gameState4.politBuro.UnionWith((IEnumerable<Characters>) additionalMembers3);
      foreach (Characters key in gameState4.politBuro)
      {
        gameState4.characters[key].Power += 10f;
        gameState4.characters[key].RelationsToPlayer += 10f;
      }
    }));
    this.characterGroups[eventDrawInfo.optionsCount - 1].AddRange((IEnumerable<Characters>) additionalMembers2);
    this.characterGroups[eventDrawInfo.optionsCount - 2].AddRange((IEnumerable<Characters>) additionalMembers3);
    eventDrawInfo.optionsEnabled[eventDrawInfo.optionsCount - 1] = true;
    eventDrawInfo.optionsNames[eventDrawInfo.optionsCount - 1] = $"{LanguageManager.inst["events", $"events{this.Id}Answer1"]} {HighCouncilUtils.GetOfficialParliamentName(gameState1)}";
    ref string local1 = ref eventDrawInfo.optionsNamesAlt[eventDrawInfo.optionsCount - 1];
    local1 = $"{local1}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[eventDrawInfo.optionsCount - 1].Finalize()}";
    conditionsFormatterArray[eventDrawInfo.optionsCount - 2].AddPoliticalPowerCondition(gameState1, 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[eventDrawInfo.optionsCount - 2].AddPoliticalPower(-150f);
    // ISSUE: explicit reference operation
    ^ref eventDrawInfo.optionsConditions[eventDrawInfo.optionsCount - 2] += conditionsFormatterArray[eventDrawInfo.optionsCount - 2].Finalize().Item2;
    if (!conditionsFormatterArray[eventDrawInfo.optionsCount - 2].Finalize().Item1)
      eventDrawInfo.optionsEnabled[eventDrawInfo.optionsCount - 2] = false;
    eventDrawInfo.optionsEnabled[eventDrawInfo.optionsCount - 2] = true;
    eventDrawInfo.optionsNames[eventDrawInfo.optionsCount - 2] = LanguageManager.inst["events", $"events{this.Id}Answer2"] ?? "";
    ref string local2 = ref eventDrawInfo.optionsNamesAlt[eventDrawInfo.optionsCount - 2];
    local2 = $"{local2}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[eventDrawInfo.optionsCount - 2].Finalize()}";
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    int num1 = this.legalFactionKeys.Count + 2;
    Factions faction = Factions.Conservative;
    string str1 = "";
    string str2 = "";
    foreach (Factions key in (Factions[]) Enum.GetValues(typeof (Factions)))
    {
      if (gameState.partyStates[key].playersAlly)
        faction = key;
    }
    int num2;
    if (choice == num1 - 2)
      num2 = 2;
    else if (choice == num1 - 1)
    {
      num2 = 1;
    }
    else
    {
      num2 = 0;
      str1 = HighCouncilUtils.GetCurrentFactionName(gameState, this.legalFactionKeys[choice], short_name: true);
      if (this.legalFactionKeys[choice] != faction)
        str2 = string.Format(LanguageManager.inst["events", $"events{this.Id}Adds4"], (object) PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter), (object) HighCouncilUtils.GetCurrentFactionName(gameState, faction, short_name: true));
    }
    string str3 = string.Join(", ", this.characterGroups[choice].Select<Characters, string>((Func<Characters, string>) (member => PoliticUtils.GetPoliticFullName(gameState, member, true))));
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{num2}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) str1, (object) HighCouncilUtils.GetOfficialParliamentName(gameState), (object) str3, (object) str2);
  }
}
