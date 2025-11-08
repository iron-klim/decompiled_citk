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

[Event(171)]
public class Event171 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = new DateTime(1991, 1, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private string countryName = string.Empty;
  private string parliamentName = string.Empty;
  private string leaderName = string.Empty;
  private string postName = string.Empty;
  private string rulingPartyName = string.Empty;
  private int[] result_number;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    Factions key = gameState.factionsStates.FirstOrDefault<KeyValuePair<Factions, FactionState>>((Func<KeyValuePair<Factions, FactionState>, bool>) (faction => gameState.partyStates[faction.Key].playersAlly)).Key;
    Country country = gameState.countries[Countries.Latvia];
    if (!gameState.activeModificators.ContainsKey(97) && PoliticUtils.CheckAllMinisters(gameState) && !this.IfThisEventWasEverDone(gameState) && country.puppetType < Country.PuppetType.PuppetOtherState && country.activeInGame && country.leaderType == Country.LeaderType.Separatist)
    {
      if (gameState.countries[Countries.Estonia].leaderType != Country.LeaderType.Separatist && gameState.countries[Countries.Litva].leaderType != Country.LeaderType.Separatist)
      {
        if ((double) ((IEnumerable<float>) new float[5]
        {
          100f - country.ForeignPolicyVector,
          100f - country.RelationshipWithPlayer,
          gameState.RadicalsPower,
          gameState.LiberalizationLevel,
          100f - gameState.SpecialServices
        }).Average() <= 50.0)
          goto label_7;
      }
      if (gameState.characters[Characters.Rubiks].status != CharacterInfo.PoliticStatus.Dead)
        return gameState.partyStates.Any<KeyValuePair<Factions, MultiPartyClass>>((Func<KeyValuePair<Factions, MultiPartyClass>, bool>) (p => p.Value.nameType == 3)) || key < Factions.LiberalDemocracy;
    }
label_7:
    return false;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState, gameState.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President, true);
    this.rulingPartyName = CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1;
    eventDrawInfo.optionsCount = 4;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) PoliticUtils.GetPoliticFullName(gameState, Characters.Rubiks, true));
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
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName);
      Characters? politicPosition;
      switch (index)
      {
        case 0:
          if (gameState.characters[Characters.Rubiks].status != CharacterInfo.PoliticStatus.Alive)
            unitOfWorkArray1[index].AddCharacter(gameState, Characters.Rubiks);
          unitOfWorkArray1[index].AddPoliticPower(10, Characters.Rubiks);
          if (gameState.politBuro.Count < gameState.membersOfPolitBuro)
            unitOfWorkArray1[index].AddPolitburoCharacter(gameState, Characters.Rubiks, true);
          conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.ArmyDoctrine, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
          Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter3 = conditionsFormatter2.AddGeneralsLoyalCondition(gameState, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          GameState gameState1 = gameState;
          politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfDefense];
          int character1 = (int) politicPosition.Value;
          conditionsFormatter3.AddCharacterLoyalCondition(gameState1, (Characters) character1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.AddCombatabilityCondition(gameState, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          if (gameState.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
            unitOfWorkArray1[index].AddChangePuppetType(gameState, Countries.Latvia, Countries.USSR, Country.PuppetType.EqualState);
          else if (gameState.doctrines[DoctrineType.StateStructure].number == 2)
            unitOfWorkArray1[index].AddChangePuppetType(gameState, Countries.Latvia, Countries.USSR, Country.PuppetType.Autonomy);
          else
            unitOfWorkArray1[index].AddChangePuppetType(gameState, Countries.Latvia, Countries.USSR, Country.PuppetType.InnerState);
          unitOfWorkArray1[index].AddCombatability(-10f);
          unitOfWorkArray1[index].AddCountryRelations(gameState, 50f, Countries.Latvia, change_name: true).AddDiplomacyVector(gameState, Countries.Latvia, 25f, change_name: true);
          if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState, -10f, Country.MilitaryAllianceType.NATO);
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
          unitOfWorkArray1[index].AddSubjectRels(gameState, Countries.USSR, 5f, cou2: Countries.Latvia).AddSubjectDipVector(gameState, Countries.USSR, 5f, cou2: Countries.Latvia);
          unitOfWorkArray1[index].AddChangeLeaderType(gameState, Countries.Latvia, Country.LeaderType.Loyal);
          unitOfWorkArray1[index].AddOrderLevel(10f).AddRadicalsPower(-5f).AddLiberalizationLevel(-5f).AddFreedomLevel(-5f);
          break;
        case 1:
          Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter4 = conditionsFormatter1;
          GameState gameState2 = gameState;
          politicPosition = gameState.politicPositions[PoliticPosition.MinisterOfInternalAffairs];
          int character2 = (int) politicPosition.Value;
          conditionsFormatter4.AddCharacterLoyalCondition(gameState2, (Characters) character2, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddPoliticalPowerCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Latvia, -5f, change_name: true).AddCountryRelations(gameState, -5f, Countries.Latvia, change_name: true).AddSubjectPoliticLoyality(gameState, -5f, Countries.Latvia);
          unitOfWorkArray1[index].AddPoliticalPower(-50f);
          unitOfWorkArray1[index].AddOrderLevel(5f).AddRadicalsPower(-5f).AddLiberalizationLevel(-5f);
          break;
        case 2:
          conditionsFormatter1.HasFactionsDominateByList(gameState, new HashSet<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.Conservative
          }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
          unitOfWorkArray1[index].AddRadicalsPower(10f).AddUnityLevel(-10f).AddLiberalizationLevel(10f);
          unitOfWorkArray1[index].AddSubjectRels(gameState, Countries.USSR, -10f, cou2: Countries.Latvia).AddSubjectDipVector(gameState, Countries.USSR, -10f, cou2: Countries.Latvia);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Latvia, -5f, change_name: true).AddSubjectPoliticLoyality(gameState, 5f, Countries.Latvia);
          if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState, -5f, Country.MilitaryAllianceType.NATO);
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, -5f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.Conservative
          });
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
          {
            Factions.Reformist,
            Factions.NeoTrotskyist,
            Factions.NationalLiberal
          });
          break;
        case 3:
          unitOfWorkArray1[index].AddRadicalsPower(10f).AddUnityLevel(-10f).AddLiberalizationLevel(10f).AddOrderLevel(-15f);
          if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState, -5f, Country.MilitaryAllianceType.NATO);
          unitOfWorkArray1[index].AddSubjectRels(gameState, Countries.USSR, -10f, cou2: Countries.Latvia).AddSubjectDipVector(gameState, Countries.USSR, -10f, cou2: Countries.Latvia);
          unitOfWorkArray1[index].AddDiplomacyVector(gameState, Countries.Latvia, -25f, change_name: true).AddSubjectPoliticLoyality(gameState, -25f, Countries.Latvia);
          if (gameState.countries[Countries.Litva].puppetType < Country.PuppetType.PuppetOtherState)
            unitOfWorkArray1[index].AddCountryRelations(gameState, -25f, Countries.Litva, change_name: true).AddDiplomacyVector(gameState, Countries.Litva, -25f, change_name: true);
          if (gameState.countries[Countries.Estonia].puppetType < Country.PuppetType.PuppetOtherState)
          {
            unitOfWorkArray1[index].AddCountryRelations(gameState, -25f, Countries.Latvia, change_name: true).AddDiplomacyVector(gameState, Countries.Latvia, -25f, change_name: true);
            break;
          }
          break;
      }
      eventDrawInfo.optionsConditions[index] = this.GenerateConditions(conditionsFormatter1, conditionsFormatter2);
      eventDrawInfo.optionsEnabled[index] = this.CheckConditions(conditionsFormatter1, conditionsFormatter2);
      eventDrawInfo.optionsNamesAlt[index] = this.GenerateOptionsNamesAlt(unitOfWorkArray1[index], unitOfWorkArray2[index]);
      unitOfWorkArray1[index] = this.ConvertDesctiptinonResult(gameState, this.result_number[index], unitOfWorkArray1[index], unitOfWorkArray2[index]);
    }
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    string str = string.Format(LanguageManager.inst["events", $"events{this.Id}Rubiks{(DoctrineUtils.IsOneParty(gameState) ? 0 : 1)}"], (object) PoliticUtils.GetPoliticFullName(gameState, Characters.Rubiks, true));
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice]}" : $"events{this.Id}Result{choice}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, gameState.politBuro.Count < gameState.membersOfPolitBuro ? (object) str : (object) (string) null, (object) PoliticUtils.GetSurname(Characters.Rubiks, addHyperText: true));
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
