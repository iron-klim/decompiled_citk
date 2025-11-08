using Backend.Gamedesign.DoctrinesSystem.Doctrines;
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

[Event(167)]
public class Event167 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = DateTime.MinValue,
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private string countryName = string.Empty;
  private string parliamentName = string.Empty;
  private string leaderName = string.Empty;
  private string postName = string.Empty;
  private int[] result_number;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    Country country = gameState.countries[Countries.Moldavia];
    if (gameState.activeModificators.ContainsKey(97) || !PoliticUtils.CheckAllMinisters(gameState) || this.IfThisEventWasEverDone(gameState) || country.leaderType != Country.LeaderType.Separatist)
      return false;
    if (country.puppetType == Country.PuppetType.EqualState && (double) gameState.RadicalsPower > 50.0)
      return true;
    return !country.puppetOf.HasValue && (double) country.ForeignPolicyVector < 45.0;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState1, 4, true);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState1, gameState1.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState1, PoliticPosition.President, true);
    Country country1 = gameState1.countries[Countries.Moldavia];
    Country country2 = gameState1.countries[Countries.Ukraine];
    eventDrawInfo.optionsCount = !country2.activeInGame || gameState1.regionsStorage[Regions.Novorussia] != Countries.Ukraine ? 4 : 5;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) this.countryName, (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName);
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    this.result_number = new int[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      GameRules gameRules1 = GameStateManager.inst.GameRules;
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", index == 4 ? $"events{this.Id}Answer{index}var{(gameState1.regionsStorage[Regions.Crimea] == Countries.Ukraine ? 0 : 1)}" : $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName);
      if (index != 2)
      {
        if (country1.puppetType > Country.PuppetType.EqualState)
        {
          conditionsFormatter1.GetDoctrineType(gameState1, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false);
          conditionsFormatter1.GetDoctrineType(gameState1, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, false);
        }
        else
          conditionsFormatter1.GetDoctrineType(gameState1, DoctrineType.ArmyDoctrine, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
        conditionsFormatter2.AddGeneralsLoyalCondition(gameState1, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.MinisterOfDefense].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        conditionsFormatter1.AddCombatabilityCondition(gameState1, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
        unitOfWorkArray1[index].AddCombatability(-10f);
        if (index < 2 && index > 3)
        {
          if (country2.puppetType > Country.PuppetType.EqualState)
            conditionsFormatter1.AddCountryHasRegionCondition(gameState1, Countries.Russia, Regions.Novorussia, true);
          else
            conditionsFormatter1.AddCountryIsInOurCountryCondition(gameState1, Countries.Ukraine, true);
        }
        if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
          unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState1, -20f, Country.MilitaryAllianceType.NATO);
        if (index < 1 || index == 4)
        {
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -100f, Countries.Moldavia);
          if (!CountryUtils.ShouldLibVectorBeDisplayed(gameState1, Countries.Moldavia))
            unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Moldavia, -100f);
          else
            unitOfWorkArray1[index].AddCountryLiberalization(gameState1, 100f, Countries.Ukraine);
        }
      }
      switch (index)
      {
        case 0:
          unitOfWorkArray1[index].AddCountryOnMap(gameState1, Countries.Pridnestrovje, true);
          unitOfWorkArray1[index].AddCountryOnMap(gameState1, Countries.Gagauzia, true);
          unitOfWorkArray1[index].AddCountryInCountry(gameState1, Countries.Gagauzia, Countries.USSR, true);
          unitOfWorkArray1[index].AddCountryInCountry(gameState1, Countries.Pridnestrovje, Countries.USSR, true);
          unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState1, Regions.Pridnestrovje, Countries.Pridnestrovje);
          unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState1, Regions.Gagauzia, Countries.Gagauzia);
          if (country1.puppetType < Country.PuppetType.PuppetOtherState)
            unitOfWorkArray1[index].AddCountryInCountry(gameState1, Countries.Moldavia, Countries.USSR, false);
          unitOfWorkArray1[index].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => this.ClearDiplomacyButtonsForCountry(gameState2, Countries.Moldavia)));
          break;
        case 1:
          if (country1.puppetType > Country.PuppetType.EqualState)
          {
            unitOfWorkArray1[index].AddCountryInCountry(gameState1, Countries.Moldavia, Countries.USSR, true);
          }
          else
          {
            unitOfWorkArray1[index].AddChangeLeaderType(gameState1, Countries.Moldavia, Country.LeaderType.Loyal);
            if (gameState1.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
              unitOfWorkArray1[index].AddChangePuppetType(gameState1, Countries.Moldavia, Countries.USSR, Country.PuppetType.EqualState);
            else if (gameState1.doctrines[DoctrineType.StateStructure].number == 2)
              unitOfWorkArray1[index].AddChangePuppetType(gameState1, Countries.Moldavia, Countries.USSR, Country.PuppetType.Autonomy);
            else
              unitOfWorkArray1[index].AddChangePuppetType(gameState1, Countries.Moldavia, Countries.USSR, Country.PuppetType.InnerState);
            unitOfWorkArray1[index].AddCountryRelations(gameState1, 70f, Countries.Moldavia, change_name: true);
            unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Moldavia, 50f, change_name: true);
          }
          unitOfWorkArray1[index].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState3, gameRules, gameScenario) => this.ClearDiplomacyButtonsForCountry(gameState3, Countries.Moldavia)));
          break;
        case 2:
          unitOfWorkArray1[index].AddUnityLevel(-5f).AddRadicalsPower(10f).AddLiberalizationLevel(10f).AddSubjectRels(gameState1, Countries.USSR, -15f).AddSubjectDipVector(gameState1, Countries.USSR, -5f);
          if (country1.puppetType < Country.PuppetType.PuppetOtherState)
          {
            unitOfWorkArray1[index].AddCountryInCountry(gameState1, Countries.Moldavia, Countries.USSR, false);
            break;
          }
          break;
        case 3:
          conditionsFormatter1.AddCheckCountry(gameState1, Countries.Romania, true);
          if (country2.puppetType >= Country.PuppetType.PuppetOtherState && gameState1.regionsStorage[Regions.Novorussia] != Countries.Russia && gameState1.countries[Countries.USSR].militaryAlliance != Country.MilitaryAllianceType.None)
            conditionsFormatter1.AddMilitaryAllianceCondition(gameState1, Countries.Romania, true, gameState1.countries[Countries.USSR].militaryAlliance);
          conditionsFormatter1.AddCondition(LanguageManager.inst["events", $"events{this.Id}Condition0"], gameRules1.authoritarian_left.Contains(gameState1.countries[Countries.Romania].governmentType.Value) || gameRules1.authoritarian_right.Contains(gameState1.countries[Countries.Romania].governmentType.Value));
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 25f, Countries.Romania);
          if (!CountryUtils.ShouldLibVectorBeDisplayed(gameState1, Countries.Romania))
            unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Romania, 15f);
          else
            unitOfWorkArray1[index].AddCountryLiberalization(gameState1, -25f, Countries.Romania);
          unitOfWorkArray1[index].AddCountryOnMap(gameState1, Countries.Moldavia, false);
          unitOfWorkArray1[index].AddCountryOnMap(gameState1, Countries.Pridnestrovje, true);
          unitOfWorkArray1[index].AddCountryOnMap(gameState1, Countries.Gagauzia, true);
          unitOfWorkArray1[index].AddCountryInCountry(gameState1, Countries.Gagauzia, Countries.USSR, true);
          unitOfWorkArray1[index].AddCountryInCountry(gameState1, Countries.Pridnestrovje, Countries.USSR, true);
          unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState1, Regions.MainMoldavia, Countries.Romania);
          unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState1, Regions.Pridnestrovje, Countries.Pridnestrovje);
          unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState1, Regions.Gagauzia, Countries.Gagauzia);
          if (country1.puppetType < Country.PuppetType.PuppetOtherState)
          {
            unitOfWorkArray1[index].AddCountryInCountry(gameState1, Countries.Moldavia, Countries.USSR, false);
            break;
          }
          break;
        case 4:
          unitOfWorkArray1[index].AddCountryInCountry(gameState1, Countries.Gagauzia, Countries.USSR, true);
          unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState1, Regions.Pridnestrovje, Countries.Ukraine);
          if (gameState1.regionsStorage[Regions.Crimea] == Countries.Ukraine)
            unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState1, Regions.Crimea, Countries.Russia);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 25f, Countries.Ukraine);
          if (!CountryUtils.ShouldLibVectorBeDisplayed(gameState1, Countries.Ukraine))
            unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Ukraine, 15f);
          else
            unitOfWorkArray1[index].AddCountryLiberalization(gameState1, -25f, Countries.Ukraine);
          unitOfWorkArray1[index].AddCountryOnMap(gameState1, Countries.Gagauzia, true);
          unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState1, Regions.Gagauzia, Countries.Gagauzia);
          if (country1.puppetType < Country.PuppetType.PuppetOtherState)
          {
            unitOfWorkArray1[index].AddCountryInCountry(gameState1, Countries.Moldavia, Countries.USSR, false);
            break;
          }
          break;
      }
      eventDrawInfo.optionsConditions[index] = this.GenerateConditions(conditionsFormatter1, conditionsFormatter2);
      eventDrawInfo.optionsEnabled[index] = this.CheckConditions(conditionsFormatter1, conditionsFormatter2);
      eventDrawInfo.optionsNamesAlt[index] = this.GenerateOptionsNamesAlt(unitOfWorkArray1[index], unitOfWorkArray2[index]);
      unitOfWorkArray1[index] = this.ConvertDescriptionResult(this.result_number[index], unitOfWorkArray1[index], unitOfWorkArray2[index]);
    }
    this.result_number[4] = gameState1.regionsStorage[Regions.Crimea] == Countries.Ukraine ? 1 : 2;
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice]}" : $"events{this.Id}Result{choice}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName);
  }

  private UnitOfWork ConvertDescriptionResult(int number, UnitOfWork desc, UnitOfWork desc2)
  {
    return number <= 0 || number == 1 ? desc : desc2;
  }

  private string GenerateConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    string conditions = (string) null;
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2 + secondCondition.Finalize().Item2;
    else if (firstCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2;
    else if (secondCondition.HasConditions)
      conditions = secondCondition.Finalize().Item2;
    return conditions;
  }

  private bool CheckConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition)
  {
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      return firstCondition.Finalize().Item1 && secondCondition.Finalize().Item1;
    if (firstCondition.HasConditions)
      return firstCondition.Finalize().Item1;
    return !secondCondition.HasConditions || secondCondition.Finalize().Item1;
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

  private void ClearDiplomacyButtonsForCountry(GameState gameState, Countries country)
  {
    List<int> intList = new List<int>();
    foreach (int key in gameState.activeDiplomacyButtons.Keys)
    {
      if (gameState.activeDiplomacyButtons[key].ContainsKey(country))
        intList.Add(key);
    }
    foreach (int key in intList)
    {
      gameState.activeDiplomacyButtons[key].Remove(country);
      if (gameState.activeDiplomacyButtons[key].Count == 0)
        gameState.activeDiplomacyButtons.Remove(key);
    }
  }
}
