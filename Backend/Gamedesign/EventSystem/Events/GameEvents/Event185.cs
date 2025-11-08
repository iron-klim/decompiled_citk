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

[Event(185)]
public class Event185 : AbstractEvent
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
  private string rulingPartyName = string.Empty;
  private string postCall = string.Empty;
  private int[] result_number = Array.Empty<int>();
  private string ArmenianResult1 = string.Empty;
  private bool HasArmeniaUSPuppet;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    Country country1 = gameState.countries[Countries.Azerbaijan];
    Country country2 = gameState.countries[Countries.Armenia];
    if (!gameState.activeModificators.ContainsKey(97) && PoliticUtils.CheckAllMinisters(gameState) && !this.IfThisEventWasEverDone(gameState) && gameState.countries[Countries.USA].activeInGame && country2.activeInGame && country1.activeInGame && country2.puppetType > Country.PuppetType.PuppetOtherState && country1.puppetType > Country.PuppetType.EqualState)
    {
      Countries? puppetOf = country2.puppetOf;
      Countries countries1 = Countries.USSR;
      if (!(puppetOf.GetValueOrDefault() == countries1 & puppetOf.HasValue))
      {
        puppetOf = country1.puppetOf;
        Countries countries2 = Countries.USSR;
        if (!(puppetOf.GetValueOrDefault() == countries2 & puppetOf.HasValue) && !gameState.countries[Countries.NagornoKarabakh].activeInGame)
          return country1.rulingPartyName != Country.PartyName.LiberalConservativeParty;
      }
    }
    return false;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState1, 4, true);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState1, gameState1.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState1, PoliticPosition.President, true);
    this.rulingPartyName = CountryUtils.GetPartyName(gameState1, gameState1.playerCountry, gameState1.countries[gameState1.playerCountry].rulingPartyName).Item1;
    this.postCall = MinisterUtils.GetLeaderCallName(gameState1, true);
    eventDrawInfo.optionsCount = 6;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    string str1 = LanguageManager.inst["events", $"events{this.Id}Armenian{(gameState1.characters[Characters.TerPetrosyan].status == CharacterInfo.PoliticStatus.Dead ? 1 : 0)}"];
    string str2 = LanguageManager.inst["events", $"events{this.Id}Azerb{(gameState1.characters[Characters.Mutalibov].status == CharacterInfo.PoliticStatus.Dead ? 1 : 0)}"];
    string str3 = LanguageManager.inst["events", $"events{this.Id}Azerb{(gameState1.characters[Characters.Elchibey].status == CharacterInfo.PoliticStatus.Dead ? 3 : 2)}"];
    Country country1 = gameState1.countries[Countries.Armenia];
    Country country2 = gameState1.countries[Countries.Azerbaijan];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall, (object) str1, (object) str2, (object) str3);
    EventDrawInfo eventDrawInfo1 = eventDrawInfo;
    string eventDesc = eventDrawInfo1.eventDesc;
    LanguageManager inst = LanguageManager.inst;
    // ISSUE: variable of a boxed type
    __Boxed<int> id = (ValueType) this.Id;
    Countries? puppetOf = gameState1.countries[Countries.Turkey].puppetOf;
    Countries countries1 = Countries.USSR;
    // ISSUE: variable of a boxed type
    __Boxed<int> local = (ValueType) (!(puppetOf.GetValueOrDefault() == countries1 & puppetOf.HasValue) ? 0 : 1);
    string str4 = $"events{id}Adds{local}";
    string str5 = inst["events", str4];
    eventDrawInfo1.eventDesc = eventDesc + str5;
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    this.result_number = new int[eventDrawInfo.optionsCount];
    if (country1.hasBase != Country.BasesType.Soviet && !country1.trade)
      this.ArmenianResult1 += string.Format(LanguageManager.inst["events", "events185Result1var0"], (object) str1);
    else if (country1.hasBase != Country.BasesType.Soviet && country1.trade)
      this.ArmenianResult1 += string.Format(LanguageManager.inst["events", "events185Result1var1"], (object) str1);
    else if (country1.hasBase == Country.BasesType.Soviet && !country1.trade)
      this.ArmenianResult1 += string.Format(LanguageManager.inst["events", "events185Result1var2"], (object) str1);
    puppetOf = gameState1.countries[Countries.Armenia].puppetOf;
    Countries countries2 = Countries.USA;
    this.HasArmeniaUSPuppet = puppetOf.GetValueOrDefault() == countries2 & puppetOf.HasValue;
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall, (object) str2);
      switch (index)
      {
        case 0:
          if (country2.leaderType != Country.LeaderType.Separatist)
            ++country2.leaderType;
          if (country1.leaderType != Country.LeaderType.Separatist)
            ++country1.leaderType;
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -25f, Countries.Armenia).AddDiplomacyVector(gameState1, Countries.Armenia, -25f).AddCountryRelations(gameState1, -25f, Countries.Azerbaijan).AddDiplomacyVector(gameState1, Countries.Azerbaijan, -25f);
          unitOfWorkArray1[index].AddAmericanArmyLevel(gameState1, 3f);
          unitOfWorkArray1[index].AddAmericanPopularHappiness(gameState1, 3f);
          if (country2.trade)
            unitOfWorkArray1[index].AddCountryTrade(gameState1, Countries.Azerbaijan, false);
          if (country1.trade)
            unitOfWorkArray1[index].AddCountryTrade(gameState1, Countries.Armenia, false);
          if (country2.hasBase == Country.BasesType.Soviet)
            unitOfWorkArray1[index].AddCountryBase(gameState1, Countries.Azerbaijan, Countries.USSR);
          if (country1.hasBase == Country.BasesType.Soviet)
          {
            unitOfWorkArray1[index].AddCountryBase(gameState1, Countries.Armenia, Countries.USSR);
            break;
          }
          break;
        case 1:
          conditionsFormatter1.AddReserveCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState1, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCombatabilityCondition(gameState1, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter2.AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.MinisterOfDefense].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter2.AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.GRU].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter2.AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddReserveAction(-50).AddSpecialServices(-10f).AddCombatability(-10f);
          if (country1.hasBase != Country.BasesType.Soviet && !country1.trade)
            unitOfWorkArray1[index].AddCountryBase(gameState1, Countries.Armenia, Countries.USSR, true).AddCountryTrade(gameState1, Countries.Armenia, true);
          else if (country1.hasBase != Country.BasesType.Soviet && country1.trade)
            unitOfWorkArray1[index].AddCountryBase(gameState1, Countries.Armenia, Countries.USSR, true);
          else if (country1.hasBase == Country.BasesType.Soviet && !country1.trade)
            unitOfWorkArray1[index].AddCountryTrade(gameState1, Countries.Armenia, true);
          if (country2.trade)
            unitOfWorkArray1[index].AddCountryTrade(gameState1, Countries.Azerbaijan, false);
          if (country2.hasBase == Country.BasesType.Soviet)
            unitOfWorkArray1[index].AddCountryBase(gameState1, Countries.Azerbaijan, Countries.USSR);
          puppetOf = country1.puppetOf;
          Countries countries3 = Countries.USSR;
          if (!(puppetOf.GetValueOrDefault() == countries3 & puppetOf.HasValue))
            unitOfWorkArray1[index].AddChangePuppetType(gameState1, Countries.Armenia, Countries.USSR, Country.PuppetType.UnderInfluence, change_name2: true);
          if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
          {
            puppetOf = country2.puppetOf;
            Countries countries4 = Countries.USA;
            if (!(puppetOf.GetValueOrDefault() == countries4 & puppetOf.HasValue))
              unitOfWorkArray1[index].AddChangePuppetType(gameState1, Countries.Azerbaijan, Countries.USA, Country.PuppetType.UnderInfluence, change_name2: true);
          }
          unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState1, Regions.NagornoKarabakh, Countries.Armenia, change_name: true, change_name2: true);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 35f, Countries.Armenia).AddDiplomacyVector(gameState1, Countries.Armenia, 35f).AddCountryRelations(gameState1, -35f, Countries.Azerbaijan).AddDiplomacyVector(gameState1, Countries.Azerbaijan, -35f);
          if (country2.leaderType != Country.LeaderType.Separatist)
            ++country2.leaderType;
          if (country1.leaderType != Country.LeaderType.Loyal)
          {
            --country1.leaderType;
            break;
          }
          break;
        case 2:
          conditionsFormatter1.AddReserveCondition(gameState1, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState1, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCombatabilityCondition(gameState1, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter2.AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.MinisterOfDefense].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter2.AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.GRU].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter2.AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddReserveAction(-25).AddSpecialServices(-5f).AddCombatability(-5f);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, 25f, Countries.Armenia).AddDiplomacyVector(gameState1, Countries.Armenia, 25f).AddCountryRelations(gameState1, -35f, Countries.Azerbaijan).AddDiplomacyVector(gameState1, Countries.Azerbaijan, -35f);
          if (country2.leaderType != Country.LeaderType.Separatist)
            ++country2.leaderType;
          if (country1.leaderType != Country.LeaderType.Loyal)
            --country1.leaderType;
          if (country2.trade)
            unitOfWorkArray1[index].AddCountryTrade(gameState1, Countries.Azerbaijan, false);
          if (country2.hasBase == Country.BasesType.Soviet)
            unitOfWorkArray1[index].AddCountryBase(gameState1, Countries.Azerbaijan, Countries.USSR);
          puppetOf = country2.puppetOf;
          Countries countries5 = Countries.USSR;
          if (puppetOf.GetValueOrDefault() == countries5 & puppetOf.HasValue)
            unitOfWorkArray1[index].AddChangePuppetType(gameState1, Countries.Azerbaijan, Countries.USSR, country2.puppetType, false, change_name2: true);
          puppetOf = country1.puppetOf;
          Countries countries6 = Countries.USA;
          if (puppetOf.GetValueOrDefault() == countries6 & puppetOf.HasValue)
            unitOfWorkArray1[index].AddChangePuppetType(gameState1, Countries.Armenia, Countries.USA, country1.puppetType, false, change_name2: true);
          unitOfWorkArray1[index].AddCountryOnMap(gameState1, Countries.NagornoKarabakh, true);
          unitOfWorkArray1[index].AddChangePuppetType(gameState1, Countries.NagornoKarabakh, Countries.Armenia, Country.PuppetType.PuppetOtherState);
          unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState1, Regions.NagornoKarabakh, Countries.NagornoKarabakh);
          break;
        case 3:
          conditionsFormatter1.AddReserveCondition(gameState1, 25, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState1, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCombatabilityCondition(gameState1, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter2.AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.MinisterOfDefense].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter2.AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.GRU].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter2.AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddReserveAction(-25).AddSpecialServices(-5f).AddCombatability(-5f);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -35f, Countries.Armenia).AddDiplomacyVector(gameState1, Countries.Armenia, -35f).AddCountryRelations(gameState1, 25f, Countries.Azerbaijan).AddDiplomacyVector(gameState1, Countries.Azerbaijan, 25f);
          if (country2.leaderType != Country.LeaderType.Loyal)
            --country2.leaderType;
          if (country1.leaderType != Country.LeaderType.Separatist)
            ++country1.leaderType;
          if (country1.trade)
            unitOfWorkArray1[index].AddCountryTrade(gameState1, Countries.Armenia, false);
          if (country1.hasBase == Country.BasesType.Soviet)
            unitOfWorkArray1[index].AddCountryBase(gameState1, Countries.Armenia, Countries.USSR);
          puppetOf = country1.puppetOf;
          Countries countries7 = Countries.USSR;
          if (puppetOf.GetValueOrDefault() == countries7 & puppetOf.HasValue)
            unitOfWorkArray1[index].AddChangePuppetType(gameState1, Countries.Argentina, Countries.USSR, country1.puppetType, false, change_name2: true);
          if (!country2.trade)
          {
            unitOfWorkArray1[index].AddCountryTrade(gameState1, Countries.Azerbaijan, true);
            break;
          }
          break;
        case 4:
          conditionsFormatter1.AddReserveCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddKGBPowerCondition(gameState1, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCombatabilityCondition(gameState1, 50f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter2.AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.MinisterOfDefense].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter2.AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.GRU].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter2.AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.ChairmanOfTheKGB].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddReserveAction(-50).AddSpecialServices(-10f).AddCombatability(-10f);
          unitOfWorkArray1[index].AddCountryRelations(gameState1, -40f, Countries.Armenia).AddDiplomacyVector(gameState1, Countries.Armenia, -40f).AddCountryRelations(gameState1, 35f, Countries.Azerbaijan).AddDiplomacyVector(gameState1, Countries.Azerbaijan, 35f);
          if (country2.leaderType != Country.LeaderType.Loyal)
            --country2.leaderType;
          if (country1.leaderType != Country.LeaderType.Separatist)
            ++country1.leaderType;
          if (country1.trade)
            unitOfWorkArray1[index].AddCountryTrade(gameState1, Countries.Armenia, false);
          if (country1.hasBase == Country.BasesType.Soviet)
            unitOfWorkArray1[index].AddCountryBase(gameState1, Countries.Armenia, Countries.USSR);
          puppetOf = country1.puppetOf;
          Countries countries8 = Countries.USSR;
          if (puppetOf.GetValueOrDefault() == countries8 & puppetOf.HasValue)
            unitOfWorkArray1[index].AddChangePuppetType(gameState1, Countries.Argentina, Countries.USSR, country1.puppetType, false, change_name2: true);
          if (!country2.trade)
            unitOfWorkArray1[index].AddCountryTrade(gameState1, Countries.Azerbaijan, true);
          if (country2.hasBase != Country.BasesType.Soviet)
            unitOfWorkArray1[index].AddCountryBase(gameState1, Countries.Azerbaijan, Countries.USSR, true);
          puppetOf = country2.puppetOf;
          Countries countries9 = Countries.USSR;
          if (puppetOf.GetValueOrDefault() == countries9 & puppetOf.HasValue)
            unitOfWorkArray1[index].AddChangePuppetType(gameState1, Countries.Azerbaijan, Countries.USSR, Country.PuppetType.UnderInfluence, change_name2: true);
          if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
          {
            puppetOf = country1.puppetOf;
            Countries countries10 = Countries.USA;
            if (!(puppetOf.GetValueOrDefault() == countries10 & puppetOf.HasValue))
            {
              unitOfWorkArray1[index].AddChangePuppetType(gameState1, Countries.Armenia, Countries.USA, Country.PuppetType.UnderInfluence, change_name2: true);
              unitOfWorkArray1[index].AddAmericanArmyLevel(gameState1, 5f);
              break;
            }
            break;
          }
          break;
        case 5:
          conditionsFormatter1.GetDoctrineType(gameState1, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 0, false);
          conditionsFormatter1.GetDoctrineType(gameState1, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.BottomRight, 1, false);
          unitOfWorkArray1[index].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
          {
            this.ClearDiplomacyButtonsForCountry(gameState2, Countries.Armenia);
            this.ClearDiplomacyButtonsForCountry(gameState2, Countries.Azerbaijan);
          }));
          conditionsFormatter2.AddGeneralsLoyalCondition(gameState1, 75f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).AddCharacterLoyalCondition(gameState1, gameState1.politicPositions[PoliticPosition.MinisterOfDefense].Value, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          conditionsFormatter1.AddCombatabilityCondition(gameState1, 70f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          unitOfWorkArray1[index].AddCombatability(-25f);
          unitOfWorkArray1[index].AddCountryInCountry(gameState1, Countries.Azerbaijan, Countries.USSR, true);
          unitOfWorkArray1[index].AddCountryInCountry(gameState1, Countries.Armenia, Countries.USSR, true);
          if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
            unitOfWorkArray1[index].AddCountryMilitaryAllianceRels(gameState1, -15f, Country.MilitaryAllianceType.NATO);
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(5f, new List<Traits>()
          {
            Traits.Atlantophobe,
            Traits.StrongArm,
            Traits.ConspiracyTheorist,
            Traits.Voluntarist,
            Traits.Uncompromising
          });
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState1, 5f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.Conservative,
            Factions.NationalLiberal
          });
          unitOfWorkArray1[index].AddFactionLoyalNumByList(gameState1, -5f, new List<Factions>()
          {
            Factions.Reformist,
            Factions.LiberalDemocracy
          });
          unitOfWorkArray1[index].AddTraitPoliticLoyalityByList(-5f, new List<Traits>()
          {
            Traits.Atlantophile,
            Traits.Compromise,
            Traits.Peaceful,
            Traits.Dissident,
            Traits.Intelligent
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
    string str1 = LanguageManager.inst["events", $"events{this.Id}Armenian{(gameState.characters[Characters.TerPetrosyan].status == CharacterInfo.PoliticStatus.Dead ? 1 : 0)}"];
    string str2 = LanguageManager.inst["events", $"events{this.Id}Azerb{(gameState.characters[Characters.Mutalibov].status == CharacterInfo.PoliticStatus.Dead ? 1 : 0)}"];
    string str3 = LanguageManager.inst["events", $"events{this.Id}Azerb{(gameState.characters[Characters.Elchibey].status == CharacterInfo.PoliticStatus.Dead ? 3 : 2)}"];
    string str4 = LanguageManager.inst["events", $"events{this.Id}Azerb{(gameState.characters[Characters.Aliyev].status == CharacterInfo.PoliticStatus.Dead ? 5 : 4)}"];
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    string str5 = string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice]}" : $"events{this.Id}Result{choice}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall, (object) str1, (object) str2, (object) str3, (object) str4);
    switch (choice)
    {
      case 1:
        if (!string.IsNullOrEmpty(this.ArmenianResult1))
          str5 += this.ArmenianResult1;
        if (gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
        {
          str5 += string.Format(LanguageManager.inst["events", "events185Result1var3"], (object) this.countryName);
          break;
        }
        break;
      case 2:
        if (this.HasArmeniaUSPuppet)
        {
          str5 += string.Format(LanguageManager.inst["events", "events185Result2var0"], (object) this.countryName);
          break;
        }
        break;
      case 3:
        string str6 = LanguageManager.inst["events", $"events{this.Id}Azrtb{(gameState.characters[Characters.Mutalibov].status == CharacterInfo.PoliticStatus.Dead ? 7 : 6)}"];
        string str7 = LanguageManager.inst["events", $"events{this.Id}Azrtb{(gameState.characters[Characters.Elchibey].status == CharacterInfo.PoliticStatus.Dead ? 9 : 8)}"];
        str5 = string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) str6, (object) str7);
        break;
      case 4:
        str5 += LanguageManager.inst["events", $"events185Result4var{(gameState.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)) ? 0 : 1)}"];
        break;
    }
    return str5;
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
