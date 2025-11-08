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

[Event(181)]
public class Event181 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = new DateTime(1988, 6, 18),
    endDate = DateTime.MaxValue,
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
    Country country1 = gameState.countries[Countries.Azerbaijan];
    Country country2 = gameState.countries[Countries.Armenia];
    if (!gameState.activeModificators.ContainsKey(97) && gameState.eventsDone.ContainsKey(182) && PoliticUtils.CheckAllMinisters(gameState) && !this.IfThisEventWasEverDone(gameState) && country2.activeInGame && country1.activeInGame && country2.puppetType < Country.PuppetType.PuppetOtherState && country1.puppetType < Country.PuppetType.PuppetOtherState)
    {
      if (country2.leaderType != Country.LeaderType.Separatist && country1.leaderType != Country.LeaderType.Separatist)
      {
        if ((double) ((IEnumerable<float>) new float[5]
        {
          100f - country1.ForeignPolicyVector,
          100f - country1.RelationshipWithPlayer,
          gameState.RadicalsPower,
          gameState.LiberalizationLevel,
          100f - gameState.SpecialServices
        }).Average() <= 50.0)
          goto label_5;
      }
      Dictionary<Countries, DiplomacyButtonState> dictionary1;
      Dictionary<Countries, DiplomacyButtonState> dictionary2;
      if (gameState.countries[Countries.USA].activeInGame && (!gameState.activeDiplomacyButtons.TryGetValue(6, out dictionary1) || !dictionary1.ContainsKey(Countries.Azerbaijan)) && (!gameState.activeDiplomacyButtons.TryGetValue(25, out dictionary2) || !dictionary2.ContainsKey(Countries.Azerbaijan)))
        return gameState.regionsStorage[Regions.NagornoKarabakh] == Countries.Azerbaijan;
    }
label_5:
    return false;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    string officialParliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState1, 4, Add: !gameState1.acceptedDecisions.Contains(112 /*0x70*/) ? "SS" : "PR");
    this.countryName = CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState1, 4, true);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState1, gameState1.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState1, PoliticPosition.President, true);
    this.rulingPartyName = CountryUtils.GetPartyName(gameState1, gameState1.playerCountry, gameState1.countries[gameState1.playerCountry].rulingPartyName).Item1;
    this.postCall = MinisterUtils.GetLeaderCallName(gameState1, true);
    eventDrawInfo.optionsCount = 5;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall, (object) officialParliamentName);
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    this.result_number = new int[eventDrawInfo.optionsCount];
    this.result_number[0] = (double) gameState1.Combatability > 50.0 ? 1 : 2;
    this.result_number[1] = (double) StatisticUtils.GetIPI(gameState1) > 5.0 ? 1 : 2;
    Country country1 = gameState1.countries[Countries.Azerbaijan];
    Country country2 = gameState1.countries[Countries.Armenia];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
      switch (index)
      {
        case 0:
          conditionsFormatter1.GetDoctrineType(gameState1, DoctrineType.ArmyDoctrine, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
          conditionsFormatter1.GetDoctrineType(gameState1, DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
          conditionsFormatter2.AddGeneralsLoyalCondition(gameState1, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.MinisterOfInternalAffairs].Value, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddCombatability(-10f, true);
          unitOfWorkArray1[index].AddSubjectRels(gameState1, Countries.USSR, 10f, true);
          unitOfWorkArray1[index].AddSubjectDipVector(gameState1, Countries.USSR, 10f, true);
          unitOfWorkArray1[index].AddRadicalsPower(2f, true).AddUnityLevel(5f, true).AddIntelligentsiaLoyalty(-5f, true).AddArmyLoyalty(-5f);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Azerbaijan, 25f, needParagraph: true, change_name: true);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Armenia, 25f, needParagraph: true, change_name: true);
          unitOfWorkArray2[index].AddDiplomacyVector(gameState1, Countries.Azerbaijan, -25f, needParagraph: true, change_name: true);
          unitOfWorkArray2[index].AddDiplomacyVector(gameState1, Countries.Armenia, -25f, needParagraph: true, change_name: true);
          unitOfWorkArray2[index].AddCountryRelations(gameState1, -75f, Countries.Azerbaijan, change_name: true);
          unitOfWorkArray2[index].AddCountryRelations(gameState1, -75f, Countries.Armenia, change_name: true);
          unitOfWorkArray2[index].AddRadicalsPower(5f, true).AddUnityLevel(-5f, true).AddIntelligentsiaLoyalty(-10f, true).AddArmyLoyalty(-10f, true);
          unitOfWorkArray2[index].AddSubjectRels(gameState1, Countries.USSR, -10f, true);
          unitOfWorkArray2[index].AddSubjectDipVector(gameState1, Countries.USSR, -510f, true);
          break;
        case 1:
          conditionsFormatter1.AddPoliticalPowerCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index] = unitOfWorkArray1[0];
          unitOfWorkArray2[index] = unitOfWorkArray2[0];
          break;
        case 2:
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 25f, Countries.Azerbaijan, change_name: true);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -75f, Countries.Armenia, change_name: true);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Armenia, -35f, change_name: true);
          unitOfWorkArray1[index].AddRadicalsPower(5f).AddUnityLevel(-5f).AddIntelligentsiaLoyalty(-10f).AddArmyLoyalty(-10f);
          unitOfWorkArray1[index].AddSubjectRels(gameState1, Countries.USSR, -5f);
          unitOfWorkArray1[index].AddSubjectDipVector(gameState1, Countries.USSR, -5f);
          if (country2.leaderType != Country.LeaderType.Separatist)
          {
            unitOfWorkArray1[index].AddChangeLeaderType(gameState1, Countries.Armenia, Country.LeaderType.Separatist);
            break;
          }
          break;
        case 3:
          conditionsFormatter1.GetDoctrineType(gameState1, DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
          conditionsFormatter1.AddPoliticalPowerCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 25f, Countries.Armenia, change_name: true);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -75f, Countries.Azerbaijan, change_name: true);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Azerbaijan, -35f, change_name: true);
          unitOfWorkArray1[index].AddRadicalsPower(5f).AddUnityLevel(-5f).AddIntelligentsiaLoyalty(-10f).AddArmyLoyalty(-10f);
          unitOfWorkArray1[index].AddSubjectRels(gameState1, Countries.USSR, -5f);
          unitOfWorkArray1[index].AddSubjectDipVector(gameState1, Countries.USSR, -5f);
          if (country1.leaderType != Country.LeaderType.Separatist)
            unitOfWorkArray1[index].AddChangeLeaderType(gameState1, Countries.Azerbaijan, Country.LeaderType.Separatist);
          unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState1, Regions.NagornoKarabakh, Countries.Armenia, change_name: true, change_name2: true);
          unitOfWorkArray1[index].AddPoliticalPower(-50f);
          break;
        case 4:
          conditionsFormatter1.GetDoctrineType(gameState1, DoctrineType.StateStructure, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
          conditionsFormatter1.AddPoliticalPowerCondition(gameState1, 75, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddReserveCondition(gameState1, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddReserveAction(-25);
          unitOfWorkArray1[index].AddPoliticalPower(-75f);
          unitOfWorkArray1[index].AddCountryOnMap(gameState1, Countries.NagornoKarabakh, true);
          unitOfWorkArray1[index].AddCountryInCountry(gameState1, Countries.NagornoKarabakh, Countries.USSR, true);
          unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState1, Regions.NagornoKarabakh, Countries.NagornoKarabakh, change_name2: true);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Armenia, -5f, change_name: true);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState1, Countries.Azerbaijan, -5f, change_name: true);
          if (country1.leaderType == Country.LeaderType.Loyal)
            unitOfWorkArray1[index].AddChangeLeaderType(gameState1, Countries.Azerbaijan, Country.LeaderType.Moderate);
          if (country2.leaderType == Country.LeaderType.Loyal)
            unitOfWorkArray1[index].AddChangeLeaderType(gameState1, Countries.Armenia, Country.LeaderType.Moderate);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -10f, Countries.Armenia, change_name: true);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -10f, Countries.Azerbaijan, change_name: true);
          break;
      }
      eventDrawInfo.optionsConditions[index] = this.GenerateConditions(conditionsFormatter1, conditionsFormatter2);
      eventDrawInfo.optionsEnabled[index] = this.CheckConditions(conditionsFormatter1, conditionsFormatter2);
      eventDrawInfo.optionsNamesAlt[index] = this.GenerateOptionsNamesAlt(unitOfWorkArray1[index], unitOfWorkArray2[index]);
      unitOfWorkArray1[index] = this.ConvertDesctiptinonResult(gameState1, this.result_number[index], unitOfWorkArray1[index], unitOfWorkArray2[index]);
    }
    unitOfWorkArray1[0].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", $"events{this.Id}Adds0"] ?? "", "#006400", true)), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      if (!gameState2.activeDiplomacyButtons.ContainsKey(6))
        gameState2.activeDiplomacyButtons.Add(6, new Dictionary<Countries, DiplomacyButtonState>());
      gameState2.activeDiplomacyButtons[6].Add(Countries.Azerbaijan, new DiplomacyButtonState());
    }));
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    string officialParliamentName1 = HighCouncilUtils.GetOfficialParliamentName(gameState, includeCountryName: true, Add: !gameState.acceptedDecisions.Contains(112 /*0x70*/) ? "SS" : "PR");
    string officialParliamentName2 = HighCouncilUtils.GetOfficialParliamentName(gameState, 5, true, Add: !gameState.acceptedDecisions.Contains(112 /*0x70*/) ? "SS" : "PR");
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice]}" : $"events{this.Id}Result{choice}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall, (object) officialParliamentName1, (object) officialParliamentName2);
  }

  private UnitOfWork ConvertDesctiptinonResult(
    GameState gameState,
    int number,
    UnitOfWork desc,
    UnitOfWork desc2)
  {
    if (number > 0)
      desc = number == 1 ? desc : desc2;
    return desc;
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
}
