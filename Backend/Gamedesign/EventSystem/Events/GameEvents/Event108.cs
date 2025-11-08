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

[Event(108)]
public class Event108 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 180,
    startDate = new DateTime(1986, 12, 15),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    List<Characters> powerfulPoliticians = PoliticUtils.GetPowerfulPoliticians(gameState, 20);
    if (gameState.countries[Countries.Kazakhstan].activeInGame && (!gameState.eventsDone.ContainsKey(146) || gameState.eventsDone[146].choice >= 2) && !this.IfThisEventWasEverDone(gameState))
    {
      Countries? puppetOf = gameState.countries[Countries.Kazakhstan].puppetOf;
      Countries countries = Countries.USSR;
      if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue && gameState.countries[Countries.Kazakhstan].puppetType < Country.PuppetType.PuppetOtherState)
      {
        PoliticPosition? politicPosition;
        if (powerfulPoliticians.Contains(Characters.Kunaev))
        {
          politicPosition = gameState.politicPositions[Characters.Kunaev];
          if (!politicPosition.HasValue)
            goto label_7;
        }
        if (gameState.characters[Characters.Nazarbaev].status != CharacterInfo.PoliticStatus.Dead && gameState.characters[Characters.Kolbin].status != CharacterInfo.PoliticStatus.Dead && (gameState.eventsDone.ContainsKey(107) && gameState.eventsDone[107].choice == 1 || (double) gameState.countries[Countries.Kazakhstan].ForeignPolicyVector < 50.0 || (double) gameState.countries[Countries.Kazakhstan].RelationshipWithPlayer < 51.0 || (double) gameState.RadicalsPower > 50.0) && gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Top && (double) gameState.characters[Characters.Kolbin].Power > (double) gameState.characters[Characters.Nazarbaev].Power && gameState.characters[gameState.gameCharacter].homeLand != Countries.Kazakhstan)
        {
          politicPosition = gameState.politicPositions[Characters.Nazarbaev];
          if (!politicPosition.HasValue)
          {
            politicPosition = gameState.politicPositions[Characters.Kolbin];
            return !politicPosition.HasValue;
          }
        }
      }
    }
label_7:
    return false;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 4;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true));
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray1 = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray2 = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray3 = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray4 = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray1[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      conditionsFormatterArray2[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      conditionsFormatterArray3[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      conditionsFormatterArray4[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    conditionsFormatterArray2[0].AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBLoyalCondition(gameState1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState1, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray3[0].AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.MinisterOfDefense].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddGeneralsLoyalCondition(gameState1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray4[0].AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.MinisterOfInternalAffairs].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray1[0].AddPoliticalPower(-50f).AddOrderLevel(5f).AddRadicalsPower(-10f).AddDiplomacyVector(gameState1, Countries.Kazakhstan, 5f, change_name: true).AddCountryRelations(gameState1, 5f, Countries.Kazakhstan, change_name: true).AddSubjectPoliticLoyality(gameState1, -10f, Countries.Kazakhstan);
    if (gameState1.characters[Characters.Kolbin].status == CharacterInfo.PoliticStatus.Alive)
      unitOfWorkArray1[0].AddPoliticPower(5, Characters.Kolbin).AddPoliticLoyalty(5, Characters.Kolbin);
    if (gameState1.characters[Characters.Nazarbaev].status != CharacterInfo.PoliticStatus.Alive)
    {
      unitOfWorkArray1[0].AddCharacter(gameState1, Characters.Nazarbaev);
      unitOfWorkArray1[0].AddPoliticPower(-10, Characters.Nazarbaev).AddPoliticLoyalty(-15, Characters.Nazarbaev);
    }
    else
      unitOfWorkArray1[0].AddPoliticPower(-10, Characters.Nazarbaev).AddPoliticLoyalty(-15, Characters.Nazarbaev);
    unitOfWorkArray1[1].AddSubjectRels(gameState1, Countries.USSR, 5f, cou2: Countries.Kazakhstan).AddSubjectDipVector(gameState1, Countries.USSR, -5f, cou2: Countries.Kazakhstan).AddDiplomacyVector(gameState1, Countries.Kazakhstan, 10f, change_name: true).AddCountryRelations(gameState1, 10f, Countries.Kazakhstan, change_name: true).AddSubjectPoliticLoyality(gameState1, 5f, Countries.Kazakhstan).AddLiberalizationLevel(5f).AddRadicalsPower(-5f).AddPoliticalPower(-25f);
    conditionsFormatterArray1[2].AddCountryHasRegionCondition(gameState1, Countries.Kazakhstan, Regions.NorthKazakhstan, true, true);
    conditionsFormatterArray1[2].AddCountryHasRegionCondition(gameState1, Countries.Russia, Regions.NorthKazakhstan, false, true).AddPoliticalPowerCondition(gameState1, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray1[3].AddCountryHasRegionCondition(gameState1, Countries.Kazakhstan, Regions.NorthKazakhstan, true, true);
    conditionsFormatterArray1[3].AddCountryHasRegionCondition(gameState1, Countries.Russia, Regions.NorthKazakhstan, false, true).AddPoliticalPowerCondition(gameState1, 150, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (gameState1.characters[Characters.Nazarbaev].status != CharacterInfo.PoliticStatus.Alive)
      unitOfWorkArray1[1].AddCharacter(gameState1, Characters.Nazarbaev);
    unitOfWorkArray1[1].AddPoliticPower(10, Characters.Nazarbaev).AddPoliticLoyalty(5, Characters.Nazarbaev);
    if (gameState1.characters[Characters.Kolbin].status == CharacterInfo.PoliticStatus.Alive)
      unitOfWorkArray1[1].AddPoliticPower(-5, Characters.Kolbin).AddPoliticLoyalty(-15, Characters.Kolbin);
    conditionsFormatterArray1[2].HasTwoFactionDominate(gameState1, Factions.SocialPatriot, Factions.NationalLiberal, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPowerfulPoliticCondition(gameState1, 65, 20, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    conditionsFormatterArray1[3].HasFactionsDominate(gameState1, Factions.SocialPatriot, false);
    conditionsFormatterArray1[3].HasFactionsDominate(gameState1, Factions.NationalLiberal, false).AddPowerfulPoliticCondition(gameState1, 65, 20, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    if (gameState1.regionsStorage[Regions.NorthKazakhstan] == Countries.Kazakhstan)
      unitOfWorkArray1[2].AddRegionsCountryToCountry(gameState1, Regions.NorthKazakhstan, Countries.Russia, change_name: true, change_name2: true);
    unitOfWorkArray1[2].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", "events108Adds0"] + ": -15", "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
      {
        if (gameState2.countries[c.Key].activeInGame && gameState2.countries[c.Key].puppetType < Country.PuppetType.PuppetOtherState)
        {
          Countries? puppetOf = c.Value.puppetOf;
          Countries countries = Countries.USSR;
          if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue && c.Key != Countries.Russia)
            return c.Key != Countries.Kazakhstan;
        }
        return false;
      })))
      {
        gameState2.countries[keyValuePair.Key].RelationshipWithPlayer -= 15f;
        gameState2.countries[keyValuePair.Key].ForeignPolicyVector -= 15f;
      }
    }));
    unitOfWorkArray1[2].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", "events108Adds1"] + ": +10", "#006400")), (Action<GameState, GameRules, GameScenario>) ((gameState3, gameRules, gameScenario) =>
    {
      foreach (KeyValuePair<Characters, CharacterInfo> keyValuePair in gameState3.characters.Where<KeyValuePair<Characters, CharacterInfo>>((Func<KeyValuePair<Characters, CharacterInfo>, bool>) (p => p.Value.homeLand == Countries.Russia && p.Value.traits.Contains(Traits.Chauvinist))))
      {
        gameState3.characters[keyValuePair.Key].RelationsToPlayer += 10f;
        gameState3.characters[keyValuePair.Key].Power += 10f;
      }
    }));
    unitOfWorkArray1[2].AddDiplomacyVector(gameState1, Countries.Kazakhstan, -25f, change_name: true).AddCountryRelations(gameState1, -50f, Countries.Kazakhstan, change_name: true).AddDiplomacyVector(gameState1, Countries.Russia, 10f, change_name: true).AddCountryRelations(gameState1, 10f, Countries.Russia, change_name: true).AddSubjectPoliticLoyality(gameState1, -25f, Countries.Kazakhstan).AddUnityLevel(-15f).AddRadicalsPower(15f).AddLiberalizationLevel(5f).AddCountryMilitaryAllianceRels(gameState1, -5f, Country.MilitaryAllianceType.NATO).AddCountryRelations(gameState1, -10f, Countries.China).AddTwoFactionLoyalNum(gameState1, 10f, Factions.SocialPatriot, Factions.NationalLiberal).AddFiveFactionLoyalNum(gameState1, -15f, Factions.NeoTrotskyist, Factions.Conservative, Factions.Moderate, Factions.Reformist, Factions.LiberalDemocracy).AddPoliticalPower(-200f);
    if (gameState1.regionsStorage[Regions.NorthKazakhstan] == Countries.Kazakhstan)
      unitOfWorkArray1[3].AddRegionsCountryToCountry(gameState1, Regions.NorthKazakhstan, Countries.Russia, change_name: true, change_name2: true);
    unitOfWorkArray1[3].AddDiplomacyVector(gameState1, Countries.Kazakhstan, -25f, change_name: true).AddCountryRelations(gameState1, -50f, Countries.Kazakhstan, change_name: true).AddDiplomacyVector(gameState1, Countries.Russia, 10f, change_name: true).AddCountryRelations(gameState1, 10f, Countries.Russia, change_name: true).AddSubjectPoliticLoyality(gameState1, -25f, Countries.Kazakhstan).AddCountryRelations(gameState1, -10f, Countries.China).AddPoliticalPower(-150f);
    if (gameState1.countries[Countries.FRG].activeInGame)
      unitOfWorkArray1[3].AddCountryRelations(gameState1, 10f, Countries.Kazakhstan, change_name: true);
    if (gameState1.countries[Countries.DDR].activeInGame)
      unitOfWorkArray1[3].AddCountryRelations(gameState1, 10f, Countries.Kazakhstan, change_name: true);
    if (gameState1.countries[Countries.Uzbekistan].activeInGame)
    {
      Countries? puppetOf = gameState1.countries[Countries.Uzbekistan].puppetOf;
      Countries countries = Countries.USSR;
      if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue && gameState1.countries[Countries.Uzbekistan].puppetType < Country.PuppetType.PuppetOtherState)
        unitOfWorkArray1[3].AddCountryRelations(gameState1, 20f, Countries.Uzbekistan, change_name: true).AddDiplomacyVector(gameState1, Countries.Uzbekistan, 10f, change_name: true);
    }
    unitOfWorkArray2[3].AddCountryRelations(gameState1, -10f, Countries.Kazakhstan, change_name: true).AddCountryRelations(gameState1, -10f, Countries.Russia, change_name: true).AddOrderLevel(-15f).AddUnityLevel(-10f).AddRadicalsPower(10f).AddPoliticalPower(-150f).AddSubjectPoliticLoyality(gameState1, 5f, Countries.Kazakhstan);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index != 1)
      {
        if (index == 0)
        {
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray2[index].Finalize().Item2;
          ref string local1 = ref eventDrawInfo.optionsConditions[index];
          local1 = $"{local1}<color=blue>{LanguageManager.inst["conditions", "OR"]}</color>\n";
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray3[index].Finalize().Item2;
          ref string local2 = ref eventDrawInfo.optionsConditions[index];
          local2 = $"{local2}<color=blue>{LanguageManager.inst["conditions", "OR"]}</color>\n";
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray4[index].Finalize().Item2;
          if (!conditionsFormatterArray2[index].Finalize().Item1 && !conditionsFormatterArray3[index].Finalize().Item1 && !conditionsFormatterArray3[index].Finalize().Item1)
            eventDrawInfo.optionsEnabled[index] = false;
        }
        if (index != 0)
        {
          // ISSUE: explicit reference operation
          ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray1[index].Finalize().Item2;
        }
        if (!conditionsFormatterArray1[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
      if (index == 3)
      {
        eventDrawInfo.optionsNamesAlt[index] = $"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}\n</color>";
        ref string local3 = ref eventDrawInfo.optionsNamesAlt[index];
        local3 = $"{local3}<color=blue>{LanguageManager.inst["events", "events77Adds0"]}\n";
        ref string local4 = ref eventDrawInfo.optionsNamesAlt[index];
        local4 = $"{local4}{unitOfWorkArray1[index].FinalizeInColor()}\n";
        ref string local5 = ref eventDrawInfo.optionsNamesAlt[index];
        local5 = $"{local5}<color=blue>{LanguageManager.inst["events", "events77Adds1"]}\n";
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsNamesAlt[index] += unitOfWorkArray2[index].FinalizeInColor();
      }
      else
      {
        ref string local = ref eventDrawInfo.optionsNamesAlt[index];
        local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray1[index].FinalizeInColor()}";
      }
    }
    bool flag = (double) gameState1.RadicalsPower + (double) gameState1.LiberalizationLevel < 50.0;
    unitOfWorkArray1[3] = flag ? unitOfWorkArray1[3] : unitOfWorkArray2[3];
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    bool flag = (double) gameState.RadicalsPower + (double) gameState.LiberalizationLevel < 50.0;
    this.MarkEventAsDone(gameState, choice);
    int num1 = gameState.doctrines[DoctrineType.StateStructure].branch != AbstractDoctrine.DoctrineBranchType.Bottom ? 4 : 3;
    int num2 = !flag || !gameState.countries[Countries.Uzbekistan].activeInGame || gameState.countries[Countries.Uzbekistan].puppetType >= Country.PuppetType.PuppetOtherState ? (!flag ? 2 : 1) : 0;
    switch (num2)
    {
      case 0:
      case 1:
        gameState.eventsDone[this.Id].choice = 5;
        break;
    }
    string str = num1 == 3 ? $"{HighCouncilUtils.GetOfficialParliamentName(gameState, 1)} + {CountryUtils.GetCountryName(gameState, Countries.Kazakhstan, true)}" : HighCouncilUtils.GetOfficialParliamentName(gameState, 1);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", choice != 3 ? $"events{this.Id}Result{choice}" : $"events{this.Id}Result{choice}var{num2}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) str, (object) PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true));
  }
}
