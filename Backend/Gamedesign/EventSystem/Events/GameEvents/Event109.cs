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

[Event(109)]
public class Event109 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 180,
    startDate = new DateTime(1985, 10, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return PoliticUtils.CheckAllMinisters(gameState) && !this.IfThisEventWasEverDone(gameState);
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    int num = 0;
    List<Factions> fac1 = new List<Factions>();
    if (!DoctrineUtils.IsOneParty(gameState))
    {
      foreach (KeyValuePair<Factions, FactionState> factionsState in gameState.factionsStates)
      {
        if (gameState.partyStates[factionsState.Key].playersAlly)
          fac1.Add(factionsState.Key);
      }
    }
    eventDrawInfo.optionsCount = DoctrineUtils.IsOneParty(gameState) ? gameState.factionsStates.Where<KeyValuePair<Factions, FactionState>>((Func<KeyValuePair<Factions, FactionState>, bool>) (fac => PoliticUtils.IsFactionHasAlivePolicitian(gameState, fac.Key))).Count<KeyValuePair<Factions, FactionState>>() + 1 : 5;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = string.Format(LanguageManager.inst["events", $"events{this.Id}Title"], (object) HighCouncilUtils.IntToRoman(num), DoctrineUtils.IsOneParty(gameState) ? (object) CountryUtils.GetPartyName(gameState, Countries.USSR, gameState.countries[Countries.USSR].rulingPartyName).Item1 : (object) HighCouncilUtils.GetCurrentFactionName(gameState, fac1[0]));
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc{(DoctrineUtils.IsOneParty(gameState) ? 0 : 1)}"], DoctrineUtils.IsOneParty(gameState) ? (object) CountryUtils.GetPartyName(gameState, Countries.USSR, gameState.countries[Countries.USSR].rulingPartyName).Item1 : (object) HighCouncilUtils.GetCurrentFactionName(gameState, fac1[0]));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatterArray = new Backend.Gamedesign.Utils.TextFormatter.TextFormatter[eventDrawInfo.optionsCount];
    List<Characters> source = new List<Characters>();
    float[] numArray = new float[eventDrawInfo.optionsCount - 1];
    if (DoctrineUtils.IsOneParty(gameState))
    {
      foreach (KeyValuePair<Factions, FactionState> keyValuePair in gameState.factionsStates.Where<KeyValuePair<Factions, FactionState>>((Func<KeyValuePair<Factions, FactionState>, bool>) (fac => PoliticUtils.IsFactionHasAlivePolicitian(gameState, fac.Key))))
        fac1.Add(keyValuePair.Key);
      for (int i = 0; i < eventDrawInfo.optionsCount - 1; i++)
      {
        unitOfWorkArray[i] = UnitOfWork.StartCreation();
        textFormatterArray[i] = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
        conditionsFormatterArray[i] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
        if (i > 0)
        {
          foreach (Characters character in source.ToList<Characters>())
          {
            if (PoliticUtils.GetFactionFromPolitician(gameState, character) == fac[i - 1])
              source.Remove(character);
          }
        }
        foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (p => p.Key != gameState.gameCharacter && p.Value.status == CharacterInfo.PoliticStatus.Alive && PoliticUtils.GetFactionFromPolitician(gameState, p.Key) == fac[i])))
          source.Add(keyValuePair.Key);
        string str1 = (string) null;
        foreach (Characters character in source)
          str1 = $"{str1} {PoliticUtils.GetPoliticFullName(gameState, character)}{","}";
        string str2 = str1.Remove(str1.Length - 1);
        numArray[i] = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Key != gameState.gameCharacter && pol.Value.status == CharacterInfo.PoliticStatus.Alive && PoliticUtils.GetFactionFromPolitician(gameState, pol.Key) == fac[i])).Average<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (c => c.Value.Power));
        eventDrawInfo.optionsEnabled[i] = true;
        conditionsFormatterArray[i].HasFactionPoliticCondition(gameState, fac[i], 0, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
        unitOfWorkArray[i].AddPoliticalPower((float) ((int) -(double) numArray[i] * 2)).AddDecisionAvailable(119).AddFactionLoyalNum(gameState, fac[i], -15f).AddPowerOfPoliticByFaction(gameState, fac[i], -15f);
        textFormatterArray[i].AddText($"{LanguageManager.inst["events", "events109Adds0"]}:{str2}");
        eventDrawInfo.optionsNames[i] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer0"], (object) HighCouncilUtils.GetCurrentFactionName(gameState, fac[i]));
      }
      fac1.Remove(PoliticUtils.GetFactionFromPolitician(gameState, gameState.gameCharacter));
      unitOfWorkArray[eventDrawInfo.optionsCount - 1] = UnitOfWork.StartCreation().AddFactionLoyalNumByList(gameState, 5f, fac1).AddPowerOfPoliticByFactionByList(gameState, 5, fac1).AddPowerOfPoliticByFaction(gameState, PoliticUtils.GetFactionFromPolitician(gameState, gameState.gameCharacter), -5f).AddFactionLoyalNum(gameState, PoliticUtils.GetFactionFromPolitician(gameState, gameState.gameCharacter), -5f).AddPoliticalPower(50f);
      eventDrawInfo.optionsNames[eventDrawInfo.optionsCount - 1] = LanguageManager.inst["events", $"events{this.Id}Answer2"];
      eventDrawInfo.optionsEnabled[eventDrawInfo.optionsCount - 1] = true;
      for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
      {
        if (index != eventDrawInfo.optionsCount - 1)
        {
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
          if (!conditionsFormatterArray[index].Finalize().Item1)
            eventDrawInfo.optionsEnabled[index] = false;
          ref string local = ref eventDrawInfo.optionsNamesAlt[index];
          local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}\n{textFormatterArray[index].Finalize()}";
        }
        else
        {
          ref string local = ref eventDrawInfo.optionsNamesAlt[index];
          local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
        }
      }
    }
    else
    {
      Factions leadingFaction = HighCouncilUtils.GetLeadingFaction(gameState);
      for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
      {
        eventDrawInfo.optionsEnabled[index] = true;
        unitOfWorkArray[index] = UnitOfWork.StartCreation();
        conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
        eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}var0"], (object) HighCouncilUtils.GetCurrentFactionName(gameState, leadingFaction));
      }
      List<Factions> factions = new List<Factions>();
      foreach (KeyValuePair<Factions, FactionState> factionsState in gameState.factionsStates)
      {
        if (!gameState.partyStates[factionsState.Key].playersAlly)
          factions.Add(factionsState.Key);
      }
      eventDrawInfo.optionsEnabled[eventDrawInfo.optionsCount - 1] = true;
      conditionsFormatterArray[0].AddPoliticalPowerCondition(gameState, 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      unitOfWorkArray[0].AddFactionPowerNum(gameState, fac1[0], 30).AddCorruptionLevel(15f).AddReserveAction(-50).AddPoliticalPower(-150f).AddFactionLoyalNumByList(gameState, -10f, factions).AddFactionLoyalNum(gameState, fac1[0], 5f);
      if (gameState.characters.Any<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (p => p.Value.status == CharacterInfo.PoliticStatus.Alive && p.Value.traits.Contains((Traits) (30 + fac1[0])))))
        conditionsFormatterArray[1].AverageLoyaltyByFactionCondition(gameState, fac1[0], 65, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      unitOfWorkArray[1].AddPoliticalPower(250f).AddPowerOfPoliticByFaction(gameState, fac1[0], -5f).AddFactionLoyalNum(gameState, fac1[0], -5f);
      conditionsFormatterArray[2].AddPoliticalPowerCondition(gameState, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
      unitOfWorkArray[2].AddPowerOfPoliticByFaction(gameState, fac1[0], 10f).AddFactionLoyalNum(gameState, fac1[0], 5f).AddPoliticalPower(-200f).AddFactionLoyalNumByList(gameState, -10f, factions);
      conditionsFormatterArray[3].HasFactionsDominate(gameState, fac1[0], false);
      unitOfWorkArray[3].AddFactionLoyalNum(gameState, leadingFaction, -10f).AddFactionPowerNum(gameState, leadingFaction, -30).AddPowerOfPoliticByFaction(gameState, leadingFaction, -15f);
      for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
      {
        if (index != eventDrawInfo.optionsCount - 1)
        {
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
          if (!conditionsFormatterArray[index].Finalize().Item1)
            eventDrawInfo.optionsEnabled[index] = false;
          ref string local = ref eventDrawInfo.optionsNamesAlt[index];
          local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
        }
      }
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    HashSet<Factions> source1 = new HashSet<Factions>();
    List<Factions> factionsList = new List<Factions>();
    Factions leadingFaction = HighCouncilUtils.GetLeadingFaction(gameState);
    foreach (KeyValuePair<Factions, FactionState> factionsState in gameState.factionsStates)
    {
      if (gameState.partyStates[factionsState.Key].playersAlly)
        factionsList.Add(factionsState.Key);
      if (DoctrineUtils.IsOneParty(gameState))
      {
        foreach (KeyValuePair<Factions, FactionState> keyValuePair in gameState.factionsStates.Where<KeyValuePair<Factions, FactionState>>((Func<KeyValuePair<Factions, FactionState>, bool>) (fac => PoliticUtils.IsFactionHasAlivePolicitian(gameState, fac.Key))))
          source1.Add(keyValuePair.Key);
      }
    }
    this.MarkEventAsDone(gameState, choice, gameState.date.AddMonths(60));
    string str1 = PoliticUtils.GetPoliticFullName(gameState, gameState.politicPositions[PoliticPosition.President].Value, true) ?? "";
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    string str2 = "";
    List<Characters> charactersList = new List<Characters>();
    if (gameState.membersOfPolitBuro - gameState.politBuro.Count > 0)
    {
      Factions leading_faction = HighCouncilUtils.GetLeadingFaction(gameState);
      int count1 = gameState.membersOfPolitBuro - gameState.politBuro.Count;
      IEnumerable<KeyValuePair<Characters, CharacterInfo>> source2 = gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Key != gameState.gameCharacter && !gameState.politBuro.Contains(pol.Key)));
      List<Characters> list_powerfullByfaction = source2.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Value.traits.Contains((Traits) (30 + leading_faction)))).OrderByDescending<KeyValuePair<Characters, CharacterInfo>, float>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Value.Power)).Take<KeyValuePair<Characters, CharacterInfo>>(count1).Select<KeyValuePair<Characters, CharacterInfo>, Characters>((Func<KeyValuePair<Characters, CharacterInfo>, Characters>) (pol => pol.Key)).ToList<Characters>();
      if (list_powerfullByfaction.Count < count1)
      {
        int count2 = count1 - list_powerfullByfaction.Count;
        List<Characters> list = source2.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => !list_powerfullByfaction.Contains(pol.Key))).OrderByDescending<KeyValuePair<Characters, CharacterInfo>, float>((Func<KeyValuePair<Characters, CharacterInfo>, float>) (pol => pol.Value.Power)).Take<KeyValuePair<Characters, CharacterInfo>>(count2).Select<KeyValuePair<Characters, CharacterInfo>, Characters>((Func<KeyValuePair<Characters, CharacterInfo>, Characters>) (pol => pol.Key)).ToList<Characters>();
        charactersList.AddRange((IEnumerable<Characters>) list);
      }
      charactersList.AddRange((IEnumerable<Characters>) list_powerfullByfaction);
      if (charactersList.Count > 0)
      {
        string str3 = string.Join(", ", charactersList.Select<Characters, string>((Func<Characters, string>) (member => PoliticUtils.GetPoliticFullName(gameState, member, true))));
        str2 = $"{LanguageManager.inst["events", $"events31Politburo{(DoctrineUtils.IsOneParty(gameState) ? 0 : 1)}"]} {str3}.";
        gameState.politBuro.UnionWith((IEnumerable<Characters>) charactersList);
      }
    }
    return charactersList.Count > 0 ? string.Format(LanguageManager.inst["events", DoctrineUtils.IsOneParty(gameState) ? $"events{this.Id}Result{(choice >= source1.Count ? 1 : 0)}" : $"events{this.Id}Result{choice}var0"], (object) str1, (object) HighCouncilUtils.GetCurrentFactionName(gameState, choice >= source1.Count ? factionsList[0] : source1.ToList<Factions>()[choice]), (object) HighCouncilUtils.GetCurrentFactionName(gameState, leadingFaction), (object) PoliticUtils.GetPoliticFullName(gameState, gameState.politicPositions[PoliticPosition.President].Value, true)) + str2 : string.Format(LanguageManager.inst["events", DoctrineUtils.IsOneParty(gameState) ? $"events{this.Id}Result{(choice >= source1.Count ? 1 : 0)}" : $"events{this.Id}Result{choice}var0"], (object) str1, (object) HighCouncilUtils.GetCurrentFactionName(gameState, choice >= source1.Count ? factionsList[0] : source1.ToList<Factions>()[choice]), (object) HighCouncilUtils.GetCurrentFactionName(gameState, leadingFaction), (object) PoliticUtils.GetPoliticFullName(gameState, gameState.politicPositions[PoliticPosition.President].Value, true));
  }
}
