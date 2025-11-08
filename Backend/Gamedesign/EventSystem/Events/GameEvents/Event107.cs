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

[Event(107)]
public class Event107 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 183,
    startDate = new DateTime(1986, 3, 26),
    endDate = new DateTime(1987, 1, 1),
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (!this.IfThisEventWasEverDone(gameState) && gameState.countries[Countries.Uzbekistan].activeInGame)
    {
      Countries? puppetOf = gameState.countries[Countries.Uzbekistan].puppetOf;
      Countries countries = Countries.USSR;
      if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue)
        return gameState.countries[Countries.Uzbekistan].puppetType < Country.PuppetType.PuppetOtherState;
    }
    return false;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 4;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true), (object) PoliticUtils.GetPoliticFullName(gameState1, Characters.Ligachyov, true), (object) PoliticUtils.GetPoliticFullName(gameState1, Characters.Usmonxojayev, true));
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
      conditionsFormatterArray2[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    float[] numArray1 = new float[4]{ 5f, 0.0f, 0.0f, 5f };
    float[] numArray2 = new float[4]
    {
      -15f,
      0.0f,
      0.0f,
      -5f
    };
    List<List<Traits>> traitsListList1 = new List<List<Traits>>()
    {
      new List<Traits>()
      {
        Traits.Ascetic,
        Traits.StrongArm,
        Traits.EffectiveManager
      },
      new List<Traits>(),
      new List<Traits>(),
      new List<Traits>()
      {
        Traits.Hedonist,
        Traits.Partocrat,
        Traits.InefficientManager
      }
    };
    List<List<Traits>> traitsListList2 = new List<List<Traits>>()
    {
      new List<Traits>()
      {
        Traits.Hedonist,
        Traits.Partocrat,
        Traits.InefficientManager
      },
      new List<Traits>(),
      new List<Traits>(),
      new List<Traits>()
      {
        Traits.Ascetic,
        Traits.StrongArm,
        Traits.EffectiveManager
      }
    };
    List<List<Factions>> factionsListList1 = new List<List<Factions>>()
    {
      new List<Factions>()
      {
        Factions.Reformist,
        Factions.LiberalDemocracy,
        Factions.NeoStalinist
      },
      new List<Factions>(),
      new List<Factions>(),
      new List<Factions>() { Factions.Conservative }
    };
    List<List<Factions>> factionsListList2 = new List<List<Factions>>()
    {
      new List<Factions>(),
      new List<Factions>(),
      new List<Factions>(),
      new List<Factions>()
      {
        Factions.Reformist,
        Factions.LiberalDemocracy,
        Factions.NeoStalinist
      }
    };
    conditionsFormatterArray1[0].AddPoliticalPowerCondition(gameState1, 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray1[1].AddPoliticalPowerCondition(gameState1, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray1[0].HasFactionsDominate(gameState1, Factions.Conservative, false);
    conditionsFormatterArray1[1].HasFactionsDominate(gameState1, Factions.Conservative, false);
    conditionsFormatterArray2[0].AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.MinisterOfInternalAffairs].Value, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray2[0].AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray2[1].AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.MinisterOfInternalAffairs].Value, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray2[1].AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray2[0].AddKGBLoyalCondition(gameState1, 90f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray2[1].AddKGBLoyalCondition(gameState1, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    List<Countries> cous = new List<Countries>()
    {
      Countries.Uzbekistan,
      Countries.Armenia,
      Countries.Azerbaijan,
      Countries.Georgia,
      Countries.Kazakhstan,
      Countries.Kyrgizia,
      Countries.Turkmenia,
      Countries.Tajikistan
    };
    unitOfWorkArray[0].AddUnityLevel(15f).AddRadicalsPower(5f).AddLiberalizationLevel(-5f).AddCorruptionLevel(-7f).AddForgeryLevel(-7f).AddOrderLevel(10f).AddPoliticalPower(-150f).AddFactionPowerNum(gameState1, Factions.Conservative, -20);
    unitOfWorkArray[1].AddUnityLevel(5f).AddPoliticalPower(-100f).AddCorruptionLevel(-5f).AddForgeryLevel(-5f).AddOrderLevel(10f).AddLiberalizationLevel(-5f);
    unitOfWorkArray[1].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", "events107Adds0"] + ": -25", "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (Countries key in cous)
      {
        if (gameState2.countries[key].activeInGame && gameState2.countries[key].puppetType < Country.PuppetType.PuppetOtherState)
        {
          gameState2.countries[key].RelationshipWithPlayer -= 25f;
          gameState2.countries[key].ForeignPolicyVector -= 25f;
        }
      }
    }));
    unitOfWorkArray[1].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", "events107Adds1"] + ": -25", "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState3, gameRules, gameScenario) =>
    {
      foreach (Countries countries in cous)
      {
        Countries cou = countries;
        if (gameState3.countries[cou].activeInGame && gameState3.countries[cou].puppetType < Country.PuppetType.PuppetOtherState)
        {
          foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState3.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (p => p.Value.homeLand == cou)))
          {
            gameState3.characters[keyValuePair.Key].RelationsToPlayer -= 25f;
            gameState3.characters[keyValuePair.Key].Power -= 25f;
          }
        }
      }
    }));
    unitOfWorkArray[2].AddSubjectDipVector(gameState1, Countries.Uzbekistan, -30f).AddCountryRelations(gameState1, -40f, Countries.Uzbekistan, change_name: true).AddSubjectPoliticLoyality(gameState1, -30f, Countries.Uzbekistan).AddSubjectPoliticPower(gameState1, -30f, Countries.Uzbekistan).AddPoliticalPower(-25f).AddCorruptionLevel(-5f).AddForgeryLevel(-5f).AddAgroEffectiveness(-5f);
    unitOfWorkArray[3].AddSubjectDipVector(gameState1, Countries.Uzbekistan, 10f).AddCountryRelations(gameState1, 10f, Countries.Uzbekistan, change_name: true).AddSubjectPoliticLoyality(gameState1, 10f, Countries.Uzbekistan).AddPoliticalPower(100f).AddCorruptionLevel(5f).AddForgeryLevel(5f).AddFactionPowerNum(gameState1, Factions.Conservative, 20);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (traitsListList1[index].Count > 0)
        unitOfWorkArray[index].AddTraitPoliticLoyalityByList(numArray1[index], traitsListList1[index]);
      if (traitsListList2[index].Count > 0)
        unitOfWorkArray[index].AddTraitPoliticLoyalityByList(numArray2[index], traitsListList2[index]);
      if (traitsListList2[index].Count > 0)
        unitOfWorkArray[index].AddTraitPoliticPowerByList(-15f, traitsListList2[index]);
      if (factionsListList1[index].Count > 0)
        unitOfWorkArray[index].AddFactionLoyalNumByList(gameState1, 5f, factionsListList1[index]);
      if (factionsListList2[index].Count > 0)
        unitOfWorkArray[index].AddFactionLoyalNumByList(gameState1, -15f, factionsListList2[index]);
    }
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index < 2)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray2[index].Finalize().Item2;
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray1[index].Finalize().Item2;
        if (index == 1)
        {
          ref string local = ref eventDrawInfo.optionsConditions[index];
          local = $"{local}<color={(cous.Count<Countries>() > 1 ? "#006400" : "#EA6144")}>{LanguageManager.inst["events", "events107Adds2"]}</color>";
          if (cous.Count <= 1)
            eventDrawInfo.optionsEnabled[index] = false;
        }
        if (!conditionsFormatterArray1[index].Finalize().Item1 || !conditionsFormatterArray2[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
      ref string local1 = ref eventDrawInfo.optionsNamesAlt[index];
      local1 = $"{local1}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].FinalizeInColor()}";
    }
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
