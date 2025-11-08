using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EndingsSystem.Utils;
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

[Event(155)]
public class Event155 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 10,
    startDate = DateTime.MinValue,
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    HashSet<Countries> source = new HashSet<Countries>()
    {
      Countries.Russia,
      Countries.Ukraine,
      Countries.Belorussia,
      Countries.Kazakhstan
    };
    return gameState.politicPositions[PoliticPosition.MinisterOfDefense].HasValue && gameState.politicPositions[PoliticPosition.ChairmanOfTheKGB].HasValue && !this.IfThisEventWasEverDone(gameState) && source.Count<Countries>((Func<Countries, bool>) (c => gameState.countries[c].leaderType == Country.LeaderType.Separatist && gameState.countries[c].activeInGame && gameState.countries[c].puppetType > Country.PuppetType.Autonomy && gameState.countries[c].puppetType < Country.PuppetType.PuppetOtherState)) > 2;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    List<Countries> republicsOfPlayerKeys = CountryUtils.GetRepublicsOfPlayerKeys(gameState1);
    List<Countries> cous = new List<Countries>()
    {
      Countries.Russia,
      Countries.Ukraine,
      Countries.Belorussia,
      Countries.Kazakhstan
    };
    foreach (Countries key in cous.ToList<Countries>())
    {
      Country country = gameState1.countries[key];
      if (!republicsOfPlayerKeys.Contains(key) || country.leaderType != Country.LeaderType.Separatist || !country.activeInGame || country.puppetType <= Country.PuppetType.Autonomy || country.puppetType >= Country.PuppetType.PuppetOtherState)
        cous.Remove(key);
    }
    if (cous.Count == 4)
      cous.Remove(Countries.Kazakhstan);
    eventDrawInfo.optionsCount = 3;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title{(republicsOfPlayerKeys.Contains(Countries.Belorussia) ? 0 : 1)}"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc{(republicsOfPlayerKeys.Contains(Countries.Belorussia) ? 0 : 1)}"], (object) CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true), (object) CountryUtils.GetCountryName(gameState1, cous[0], true), (object) CountryUtils.GetCountryName(gameState1, cous[1], true), (object) CountryUtils.GetCountryName(gameState1, cous[2], true));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray1 = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray2 = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray1[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      conditionsFormatterArray2[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    conditionsFormatterArray1[0].AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBLoyalCondition(gameState1, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState1, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray2[0].AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddGeneralsLoyalCondition(gameState1, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddSoldiersLoyalCondition(gameState1, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray1[1].AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBLoyalCondition(gameState1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).GetDoctrineType(gameState1, DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
    conditionsFormatterArray2[1].AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddGeneralsLoyalCondition(gameState1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddSoldiersLoyalCondition(gameState1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).GetDoctrineType(gameState1, DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
    unitOfWorkArray[0].AddSpecialServices(-25f).AddSpecialServicesLoyalty(-25f).AddMilitaryStaffLoyalty(-25f).AddArmyLoyalty(-25f).AddLiberalizationLevel(20f).AddIntelligentsiaLoyalty(-15f).AddRadicalsPower(30f).AddOrderLevel(10f).AddPoliticalPower(-150f).AddSubjectDipVector(gameState1, Countries.USSR, 25f).AddSubjectRels(gameState1, Countries.USSR, 25f);
    unitOfWorkArray[1].AddSpecialServices(-10f).AddSpecialServicesLoyalty(-10f).AddMilitaryStaffLoyalty(-10f).AddArmyLoyalty(-10f).AddLiberalizationLevel(10f).AddIntelligentsiaLoyalty(-15f).AddRadicalsPower(15f).AddOrderLevel(5f).AddPoliticalPower(-100f).AddSubjectDipVector(gameState1, Countries.USSR, 5f).AddSubjectRels(gameState1, Countries.USSR, 5f);
    if (gameState1.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Bottom)
      unitOfWorkArray[1].ChangeDoctrineToOnePoint(gameState1, DoctrineType.StateStructure, false);
    unitOfWorkArray[2].AddText(LanguageManager.inst["events", "events15Adds8"], PoliticUtils.GetPoliticFullName(gameState1, gameState1.gameCharacter, true));
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index != 2)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray1[index].Finalize().Item2;
        ref string local1 = ref eventDrawInfo.optionsConditions[index];
        local1 = $"{local1}<color=blue>{LanguageManager.inst["conditions", "OR"]}</color>\n";
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray2[index].Finalize().Item2;
        if (!conditionsFormatterArray1[index].Finalize().Item1 && !conditionsFormatterArray2[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
        ref string local2 = ref eventDrawInfo.optionsNamesAlt[index];
        local2 = $"{local2}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
      }
    }
    unitOfWorkArray[0].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (Countries key in cous)
      {
        Country country = gameState2.countries[key];
        country.leaderType = Country.LeaderType.Loyal;
        if (gameState2.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Bottom)
          country.puppetType = Country.PuppetType.InnerState;
      }
    }));
    unitOfWorkArray[1].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState3, gameRules, gameScenario) =>
    {
      foreach (Countries key in cous)
      {
        Country country = gameState3.countries[key];
        country.leaderType = Country.LeaderType.Loyal;
        if (gameState3.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Bottom)
          country.puppetType = Country.PuppetType.InnerState;
      }
    }));
    unitOfWorkArray[2].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState4, gameRules, gameScenario) => EndingsManager.inst.ExecuteEnding(14, gameState4)));
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
  }
}
