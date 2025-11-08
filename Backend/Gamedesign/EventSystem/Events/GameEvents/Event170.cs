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

[Event(170)]
public class Event170 : AbstractEvent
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
    Country country = gameState.countries[Countries.Litva];
    if (!gameState.activeModificators.ContainsKey(97) && PoliticUtils.CheckAllMinisters(gameState) && !this.IfThisEventWasEverDone(gameState) && gameState.regionsStorage[Regions.Vilnus] == Countries.Litva && country.puppetType < Country.PuppetType.PuppetOtherState && country.activeInGame && country.leaderType == Country.LeaderType.Separatist)
    {
      if (gameState.countries[Countries.Estonia].leaderType != Country.LeaderType.Separatist && gameState.countries[Countries.Latvia].leaderType != Country.LeaderType.Separatist)
      {
        if ((double) ((IEnumerable<float>) new float[5]
        {
          100f - country.ForeignPolicyVector,
          100f - country.RelationshipWithPlayer,
          gameState.RadicalsPower,
          gameState.LiberalizationLevel,
          100f - gameState.SpecialServices
        }).Average() <= 50.0)
          goto label_6;
      }
      Dictionary<Countries, DiplomacyButtonState> dictionary;
      return !gameState.activeDiplomacyButtons.TryGetValue(6, out dictionary) || !dictionary.ContainsKey(Countries.Litva);
    }
label_6:
    return false;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState1, 4);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState1, gameState1.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState1, PoliticPosition.President, true);
    eventDrawInfo.optionsCount = 4;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName);
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    this.result_number = new int[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName);
      Characters? politicPosition;
      switch (index)
      {
        case 0:
          conditionsFormatter2.AddKGBLoyalCondition(gameState1, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.AddKGBPowerCondition(gameState1, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter3 = conditionsFormatter2;
          GameState gameState3 = gameState1;
          politicPosition = gameState1.politicPositions[PoliticPosition.ChairmanOfTheKGB];
          int character1 = (int) politicPosition.Value;
          conditionsFormatter3.AddCharacterLoyalCondition(gameState3, (Characters) character1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddSpecialServices(-10f);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 25f, Countries.Litva, change_name: true).AddDiplomacyVector(gameState1, Countries.Litva, 15f, change_name: true);
          if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState1, -10f, Country.MilitaryAllianceType.NATO);
          unitOfWorkArray1[index].AddTraitPoliticPowerByList(5f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.StrongArm,
            Traits.Uncompromising,
            Traits.Voluntarist
          }).AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
          {
            Traits.Compromise,
            Traits.Atlantophile,
            Traits.Dissident,
            Traits.Idealist
          });
          unitOfWorkArray1[index].AddSubjectRels(gameState1, Countries.USSR, 5f, cou2: Countries.Litva).AddSubjectDipVector(gameState1, Countries.USSR, 5f, cou2: Countries.Litva);
          unitOfWorkArray1[index].AddChangeLeaderType(gameState1, Countries.Litva, Country.LeaderType.Loyal);
          unitOfWorkArray1[index].AddOrderLevel(5f).AddRadicalsPower(-5f).AddLiberalizationLevel(-5f);
          unitOfWorkArray1[index].AddSubjectRels(gameState1, Countries.USSR, 5f, cou2: Countries.Litva).AddSubjectDipVector(gameState1, Countries.USSR, 5f, cou2: Countries.Litva);
          if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
          {
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState1, -15f, Country.MilitaryAllianceType.NATO);
            break;
          }
          break;
        case 1:
          conditionsFormatter1.GetDoctrineType(gameState1, DoctrineType.ArmyDoctrine, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
          Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter4 = conditionsFormatter2.AddGeneralsLoyalCondition(gameState1, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          GameState gameState4 = gameState1;
          politicPosition = gameState1.politicPositions[PoliticPosition.MinisterOfDefense];
          int character2 = (int) politicPosition.Value;
          conditionsFormatter4.AddCharacterLoyalCondition(gameState4, (Characters) character2, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.AddCombatabilityCondition(gameState1, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          if (gameState1.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
            unitOfWorkArray1[index].AddChangePuppetType(gameState1, Countries.Litva, Countries.USSR, Country.PuppetType.EqualState);
          else if (gameState1.doctrines[DoctrineType.StateStructure].number == 2)
            unitOfWorkArray1[index].AddChangePuppetType(gameState1, Countries.Litva, Countries.USSR, Country.PuppetType.Autonomy);
          else
            unitOfWorkArray1[index].AddChangePuppetType(gameState1, Countries.Litva, Countries.USSR, Country.PuppetType.InnerState);
          unitOfWorkArray1[index].AddCombatability(-10f);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 50f, Countries.Litva, change_name: true).AddDiplomacyVector(gameState1, Countries.Litva, 25f, change_name: true);
          if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState1, -10f, Country.MilitaryAllianceType.NATO);
          unitOfWorkArray1[index].AddTraitPoliticPowerByList(10f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.StrongArm,
            Traits.Uncompromising,
            Traits.Voluntarist
          }).AddTraitPoliticLoyalityByList(-10f, new List<Traits>()
          {
            Traits.Compromise,
            Traits.Atlantophile,
            Traits.Dissident,
            Traits.Idealist
          });
          unitOfWorkArray1[index].AddSubjectRels(gameState1, Countries.USSR, 5f, cou2: Countries.Litva).AddSubjectDipVector(gameState1, Countries.USSR, 5f, cou2: Countries.Litva);
          unitOfWorkArray1[index].AddChangeLeaderType(gameState1, Countries.Litva, Country.LeaderType.Loyal);
          unitOfWorkArray1[index].AddOrderLevel(10f).AddRadicalsPower(-5f).AddLiberalizationLevel(-5f).AddFreedomLevel(-5f);
          unitOfWorkArray1[index].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", $"events{this.Id}Adds0"] ?? "", "#006400")), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
          {
            if (!gameState2.activeDiplomacyButtons.ContainsKey(6))
              gameState2.activeDiplomacyButtons.Add(6, new Dictionary<Countries, DiplomacyButtonState>());
            gameState2.activeDiplomacyButtons[6].Add(Countries.Litva, new DiplomacyButtonState());
          }));
          break;
        case 2:
          Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter5 = conditionsFormatter1;
          GameState gameState5 = gameState1;
          politicPosition = gameState1.politicPositions[PoliticPosition.MinisterOfInternalAffairs];
          int character3 = (int) politicPosition.Value;
          conditionsFormatter5.AddCharacterLoyalCondition(gameState5, (Characters) character3, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddPoliticalPower(-50f);
          unitOfWorkArray1[index].AddOrderLevel(5f).AddRadicalsPower(-5f).AddLiberalizationLevel(-5f);
          break;
        case 3:
          unitOfWorkArray1[index].AddOrderLevel(-10f).AddRadicalsPower(5f).AddLiberalizationLevel(10f);
          unitOfWorkArray1[index].AddCombatability(-5f);
          unitOfWorkArray1[index].AddCountryInCountry(gameState1, Countries.Latvia, Countries.USSR, false);
          if (gameState1.countries[Countries.Latvia].puppetType < Country.PuppetType.PuppetOtherState)
            unitOfWorkArray1[index].AddCountryRelations(gameState1, -25f, Countries.Latvia, change_name: true).AddDiplomacyVector(gameState1, Countries.Latvia, -25f, change_name: true);
          if (gameState1.countries[Countries.Estonia].puppetType < Country.PuppetType.PuppetOtherState)
            unitOfWorkArray1[index].AddCountryRelations(gameState1, -25f, Countries.Latvia, change_name: true).AddDiplomacyVector(gameState1, Countries.Latvia, -25f, change_name: true);
          unitOfWorkArray1[index].AddSubjectRels(gameState1, Countries.USSR, -5f).AddSubjectDipVector(gameState1, Countries.USSR, -5f);
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(-15f, new List<Traits>()
          {
            Traits.Compromise,
            Traits.Atlantophile,
            Traits.Dissident,
            Traits.Idealist
          });
          break;
      }
      eventDrawInfo.optionsConditions[index] = this.GenerateConditions(conditionsFormatter1, conditionsFormatter2);
      eventDrawInfo.optionsEnabled[index] = this.CheckConditions(conditionsFormatter1, conditionsFormatter2);
      eventDrawInfo.optionsNamesAlt[index] = this.GenerateOptionsNamesAlt(unitOfWorkArray1[index], unitOfWorkArray2[index]);
      unitOfWorkArray1[index] = this.ConvertDesctiptinonResult(gameState1, this.result_number[index], unitOfWorkArray1[index], unitOfWorkArray2[index]);
    }
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice]}" : $"events{this.Id}Result{choice}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName);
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
