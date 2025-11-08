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

[Event(111)]
public class Event111 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 180,
    startDate = new DateTime(1987, 10, 20),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private Characters character;
  private bool uslovie;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState) && DoctrineUtils.IsOneParty(gameState) && PoliticUtils.CheckAllMinisters(gameState) && (PoliticUtils.CountPoliticiansFromFaction(gameState, Factions.LiberalDemocracy) > 0 || PoliticUtils.CountPoliticiansFromFaction(gameState, Factions.NationalLiberal) > 0 || gameState.characters[Characters.Yeltsin].status == CharacterInfo.PoliticStatus.Alive && (gameState.characters[Characters.Yeltsin].traits.Contains(Traits.ProReformist) || gameState.characters[Characters.Yeltsin].traits.Contains(Traits.ProNationalDemocrat) || gameState.characters[Characters.Yeltsin].traits.Contains(Traits.ProLiberalDemocrat))) && gameState.parliamentState[6] + gameState.parliamentState[7] <= 150;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.character = gameState.characters[Characters.Yeltsin].status != CharacterInfo.PoliticStatus.Alive || !gameState.characters[Characters.Yeltsin].traits.Contains(Traits.ProReformist) && !gameState.characters[Characters.Yeltsin].traits.Contains(Traits.ProNationalDemocrat) && !gameState.characters[Characters.Yeltsin].traits.Contains(Traits.ProLiberalDemocrat) ? (PoliticUtils.CountPoliticiansFromFaction(gameState, Factions.LiberalDemocracy) <= 0 ? PoliticUtils.GetPowerfulPoliticiansFromFaction(gameState, Factions.NationalLiberal, 1).FirstOrDefault<Characters>() : PoliticUtils.GetPowerfulPoliticiansFromFaction(gameState, Factions.LiberalDemocracy, 1).FirstOrDefault<Characters>()) : Characters.Yeltsin;
    string str1 = "<sprite=108>" + $"<b>{$"<link=pol.{this.character}>{PoliticUtils.GetPoliticFullName(gameState, this.character)}</link=>"}</b>";
    eventDrawInfo.optionsCount = 5;
    string str2 = "<sprite=108>" + $"<b>{$"<link=pol.{gameState.politicPositions[PoliticPosition.SecondSecretary].Value}>{PoliticUtils.GetPoliticFullName(gameState, gameState.politicPositions[PoliticPosition.SecondSecretary].Value)}</link=>"}</b>";
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc{(this.character == Characters.Yeltsin ? 0 : 1)}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) str1, (object) str2);
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray3 = new UnitOfWork[eventDrawInfo.optionsCount];
    CharacterInfo character1 = gameState.characters[this.character];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      unitOfWorkArray3[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}var{(this.character == Characters.Yeltsin ? 0 : 1)}"], (object) PoliticUtils.GetSurname(this.character));
    }
    eventDrawInfo.optionsNamesAlt[0] = $"<color=blue>{LanguageManager.inst["events", "AnswerResult"]}\n</color>";
    unitOfWorkArray1[0].AddThreeFactionLoyalNum(gameState, -5f, Factions.NeoTrotskyist, Factions.LiberalDemocracy, Factions.NationalLiberal, true).AddThreeFactionLoyalNum(gameState, 5f, Factions.Conservative, Factions.Moderate, Factions.NeoStalinist, true).AddPowerOfPoliticByThreeFaction(gameState, 5, Factions.Conservative, Factions.Moderate, Factions.NeoStalinist, true).AddUnityLevel(-15f, true).AddLiberalizationLevel(5f, true).AddPoliticLoyalty(-50, this.character, true).AddPoliticPower((int) -((double) character1.Power / 2.0), this.character);
    unitOfWorkArray2[0].AddTwoFactionPowerNum(gameState, 5, Factions.LiberalDemocracy, Factions.NationalLiberal, true).AddTwoFactionLoyalNum(gameState, -15f, Factions.LiberalDemocracy, Factions.NationalLiberal, true).AddThreeFactionLoyalNum(gameState, -5f, Factions.Conservative, Factions.Moderate, Factions.NeoStalinist, true).AddPoliticLoyalty(-50, this.character, true).AddPoliticPower(10, this.character);
    conditionsFormatterArray[1].AddPoliticalPowerCondition(gameState, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray1[1].AddPoliticLoyalty(-50, this.character, true).AddPoliticLoyalty(-50, this.character, true).AddPoliticPower((int) -((double) character1.Power / 2.0), this.character).AddDeleteCharacter(gameState, this.character, false).AddPoliticalPower(-50f);
    conditionsFormatterArray[2].AddPoliticalPowerCondition(gameState, 100, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBLoyalCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
    unitOfWorkArray1[2].AddPoliticalPower(-100f).AddThreeFactionLoyalNum(gameState, -20f, Factions.NeoTrotskyist, Factions.LiberalDemocracy, Factions.NationalLiberal).AddThreeFactionPowerNum(gameState, -10, Factions.NeoTrotskyist, Factions.LiberalDemocracy, Factions.NationalLiberal).AddPowerOfPoliticByThreeFaction(gameState, -15, Factions.NeoTrotskyist, Factions.LiberalDemocracy, Factions.NationalLiberal).AddPowerOfPoliticByThreeFaction(gameState, 5, Factions.Conservative, Factions.Moderate, Factions.NeoStalinist).AddThreeFactionLoyalNum(gameState, 5f, Factions.Conservative, Factions.Moderate, Factions.NeoStalinist).AddRadicalsPower(-5f).AddFreedomLevel(-10f).AddSpecialServices(-25f).AddSpecialServicesLoyalty(-25f).AddDeleteCharacter(gameState, this.character, false).AddIntelligentsiaLoyalty(-5f);
    unitOfWorkArray1[3].AddPoliticalPower(-100f).AddThreeFactionLoyalNum(gameState, 15f, Factions.NeoTrotskyist, Factions.LiberalDemocracy, Factions.NationalLiberal).AddThreeFactionPowerNum(gameState, 10, Factions.NeoTrotskyist, Factions.LiberalDemocracy, Factions.NationalLiberal).AddPowerOfPoliticByThreeFaction(gameState, 5, Factions.NeoTrotskyist, Factions.LiberalDemocracy, Factions.NationalLiberal).AddPowerOfPoliticByThreeFaction(gameState, -5, Factions.Conservative, Factions.Moderate, Factions.NeoStalinist).AddThreeFactionLoyalNum(gameState, -25f, Factions.Conservative, Factions.Moderate, Factions.NeoStalinist).AddPoliticPower(10, this.character).AddPoliticLoyalty(10, this.character).AddPoliticLoyalty(-10, gameState.politicPositions[PoliticPosition.SecondSecretary].Value).AddPoliticPower(-10, gameState.politicPositions[PoliticPosition.SecondSecretary].Value);
    unitOfWorkArray1[4].AddPoliticalPower(-50f).AddRadicalsPower(10f).AddLiberalizationLevel(5f).AddIntelligentsiaLoyalty(-5f).AddFreedomLevel(-3f).AddPoliticPower(10, this.character).AddPoliticLoyalty(-10, this.character);
    if (this.character == Characters.Yeltsin && (character1.traits.Contains(Traits.ProReformist) || character1.traits.Contains(Traits.ProMarket)))
    {
      if (character1.traits.Contains(Traits.ProReformist))
      {
        unitOfWorkArray1[0].AddCharacterTrait(this.character, Traits.ProReformist, false);
        unitOfWorkArray1[0].AddCharacterTrait(this.character, Traits.ProLiberalDemocrat, true);
      }
      if (character1.traits.Contains(Traits.ProMarket))
      {
        unitOfWorkArray1[0].AddCharacterTrait(this.character, Traits.ProMarket, false);
        unitOfWorkArray1[0].AddCharacterTrait(this.character, Traits.Peoplefavorite, true);
        unitOfWorkArray1[3].AddCharacterTrait(this.character, Traits.ProMarket, false);
        unitOfWorkArray1[3].AddCharacterTrait(this.character, Traits.Peoplefavorite, true);
      }
    }
    for (int index = 0; index < 3; ++index)
    {
      PoliticPosition? politicPosition = gameState.politicPositions[this.character];
      if (politicPosition.HasValue)
      {
        UnitOfWork unitOfWork = unitOfWorkArray1[index];
        GameState gameState1 = gameState;
        int character2 = (int) this.character;
        politicPosition = gameState.politicPositions[this.character];
        int position = (int) politicPosition.Value;
        unitOfWork.AddCharacterTakesPost(gameState1, (Characters) character2, (PoliticPosition) position, false);
      }
      unitOfWorkArray1[index].AddPolitburoCharacter(gameState, this.character, false);
    }
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index == 0)
      {
        ref string local1 = ref eventDrawInfo.optionsNamesAlt[index];
        local1 = $"{local1}<color=blue>{LanguageManager.inst["events", "events77Adds0"]}\n";
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsNamesAlt[index] += unitOfWorkArray1[index].FinalizeInColor();
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsNamesAlt[index] += "\n";
        ref string local2 = ref eventDrawInfo.optionsNamesAlt[index];
        local2 = $"{local2}<color=blue>{LanguageManager.inst["events", "events77Adds1"]}\n";
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsNamesAlt[index] += unitOfWorkArray2[index].FinalizeInColor();
      }
      else
      {
        ref string local = ref eventDrawInfo.optionsNamesAlt[index];
        local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray1[index].FinalizeInColor()}";
      }
      if (index > 0 && index < 3)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
        if (!conditionsFormatterArray[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
    }
    List<Characters> powerfulPoliticians = PoliticUtils.GetPowerfulPoliticians(gameState, 20);
    float num1 = 0.0f;
    float num2 = 0.0f;
    foreach (Characters characters in powerfulPoliticians)
    {
      switch (PoliticUtils.GetFactionFromPolitician(gameState, characters))
      {
        case Factions.SocialPatriot:
        case Factions.NeoStalinist:
        case Factions.Conservative:
        case Factions.Moderate:
          num1 += gameState.characters[characters].Power;
          continue;
        default:
          num2 += gameState.characters[characters].Power;
          continue;
      }
    }
    this.uslovie = (double) num1 > (double) num2;
    unitOfWorkArray1[0] = this.uslovie ? unitOfWorkArray2[0] : unitOfWorkArray1[0];
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    string str1 = "<sprite=108>" + $"<b>{$"<link=pol.{this.character}>{PoliticUtils.GetSurname(this.character)}</link=>"}</b>";
    Characters? politicPosition = gameState.politicPositions[PoliticPosition.SecondSecretary];
    // ISSUE: variable of a boxed type
    __Boxed<Characters> local = (Enum) politicPosition.Value;
    politicPosition = gameState.politicPositions[PoliticPosition.SecondSecretary];
    string surname = PoliticUtils.GetSurname(politicPosition.Value);
    string str2 = "<sprite=108>" + $"<b>{$"<link=pol.{local}>{surname}</link=>"}</b>";
    List<Countries> countriesList = new List<Countries>()
    {
      Countries.Nicaragua,
      Countries.CostaRica,
      Countries.Haiti,
      Countries.Paraguay,
      Countries.Uruguay,
      Countries.Surinam,
      Countries.Chad,
      Countries.Mali,
      Countries.Marocco,
      Countries.Tunisia,
      Countries.Djibouti
    };
    int index = new Random().Next(countriesList.Count);
    Countries countries = countriesList[index];
    if (choice == 1 && this.character == Characters.Yeltsin)
      gameState.countries[countries].ForeignPolicyVector -= 35f;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    string str3 = $"{PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President)} {LanguageManager.inst["events", "events1CentralCommittee"]} {CountryUtils.GetPartyName(gameState, Countries.USSR, gameState.countries[Countries.USSR].rulingPartyName).Item1} {PoliticUtils.GetPoliticFullName(gameState, gameState.politicPositions[PoliticPosition.President].Value, true)}";
    return string.Format(LanguageManager.inst["events", choice == 0 ? $"events{this.Id}Result{choice}var{(this.uslovie ? 0 : 1)}" : $"events{this.Id}Result{choice}"], (object) str1, (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) CountryUtils.GetCountryName(gameState, countries), (object) str2, (object) PoliticUtils.GetSurname(gameState.gameCharacter), (object) str3);
  }
}
