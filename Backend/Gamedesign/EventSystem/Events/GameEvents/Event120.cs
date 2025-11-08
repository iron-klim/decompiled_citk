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

[Event(120)]
public class Event120 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1990, 10, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (this.IfThisEventWasEverDone(gameState) || gameState.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (pol => pol.Key != gameState.gameCharacter && pol.Value.status == CharacterInfo.PoliticStatus.Alive && pol.Value.traits.Contains(Traits.Partocrat))).Count<KeyValuePair<Characters, CharacterInfo>>() <= 1 || gameState.doctrines[DoctrineType.TradeUnions].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft && (gameState.doctrines[DoctrineType.TypeOfEconomy].branch != AbstractDoctrine.DoctrineBranchType.BottomRight || gameState.doctrines[DoctrineType.TypeOfEconomy].number != 1) && gameState.doctrines[DoctrineType.ChambersOfParliament].branch != AbstractDoctrine.DoctrineBranchType.BottomRight && (!gameState.activeModificators.ContainsKey(86) || gameState.activeModificators[86].level <= 6) || gameState.doctrines[DoctrineType.TypeOfGovernment].branch == AbstractDoctrine.DoctrineBranchType.TopRight || gameState.doctrines[DoctrineType.TypeOfEconomy].branch == AbstractDoctrine.DoctrineBranchType.Top)
      return false;
    return gameState.doctrines[DoctrineType.ChambersOfParliament].branch != AbstractDoctrine.DoctrineBranchType.BottomLeft || gameState.doctrines[DoctrineType.ChambersOfParliament].number != 2;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 3;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true));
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
    List<Characters> charactersList = new List<Characters>();
    foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState1.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (p => p.Key != gameState1.gameCharacter && p.Value.status == CharacterInfo.PoliticStatus.Alive && p.Value.traits.Contains(Traits.Radical))))
      charactersList.Add(keyValuePair.Key);
    string str = (string) null;
    foreach (Characters character in charactersList)
      str = $"{str} {PoliticUtils.GetPoliticFullName(gameState1, character)}{","}";
    if (charactersList.Count > 0)
      str = str.Remove(str.Length - 1);
    conditionsFormatterArray[0].AddPoliticalPowerCondition(gameState1, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).HasThreeFactionDominate(gameState1, Factions.NeoTrotskyist, Factions.LiberalDemocracy, Factions.NeoStalinist, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[0].AddRadicalsPower(10f).AddOrderLevel(-25f).AddCharacter(gameState1, Characters.Isaev).AddPoliticalPower(-20f);
    unitOfWorkArray[0].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", $"events{this.Id}Adds0"] + ": -50", "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState2.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (p => p.Key != gameState2.gameCharacter && p.Value.status == CharacterInfo.PoliticStatus.Alive && p.Value.traits.Contains(Traits.Partocrat))))
        keyValuePair.Value.RelationsToPlayer -= 50f;
    }));
    unitOfWorkArray[0].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", $"events{this.Id}Adds1"] + ": -75%", "#C71585")), (Action<GameState, GameRules, GameScenario>) ((gameState3, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState3.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (p => p.Key != gameState3.gameCharacter && p.Value.status == CharacterInfo.PoliticStatus.Alive && p.Value.traits.Contains(Traits.Partocrat))))
        keyValuePair.Value.Power *= 0.25f;
    }));
    if (charactersList.Count > 0)
      unitOfWorkArray[0].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", $"events{this.Id}Adds2"] ?? "", "#C71585")), (Action<GameState, GameRules, GameScenario>) ((gameState4, gameRules, gameScenario) =>
      {
        foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState4.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (p => p.Key != gameState4.gameCharacter && p.Value.status == CharacterInfo.PoliticStatus.Alive && p.Value.traits.Contains(Traits.Radical) && !p.Value.traits.Contains(Traits.Maoist))))
        {
          keyValuePair.Value.traits.Remove(Traits.Radical);
          keyValuePair.Value.traits.Add(Traits.Maoist);
        }
      }));
    conditionsFormatterArray[2].GetDoctrineType(gameState1, DoctrineType.JudicialPower, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
    conditionsFormatterArray[2].AddKGBLoyalCondition(gameState1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray[2].AddKGBPowerCondition(gameState1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray[2].AddSpecialServices(-25f).AddPoliticalPower(-50f).AddFreedomLevel(-5f).AddRadicalsPower(-15f);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index != 1)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
        if (!conditionsFormatterArray[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
        ref string local1 = ref eventDrawInfo.optionsNamesAlt[index];
        local1 = $"{local1}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
        if (charactersList.Count > 0 && index == 0)
        {
          ref string local2 = ref eventDrawInfo.optionsNamesAlt[index];
          local2 = $"{local2}\n{LanguageManager.inst["events", "events120Adds3"]}:{str}";
        }
      }
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1);
  }
}
