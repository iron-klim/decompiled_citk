using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EndingsSystem.Utils;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(18)]
public class Event18 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 200,
    startDate = new DateTime(1985, 4, 1),
    endDate = DateTime.MaxValue,
    isCrisis = true,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Dialog
  };
  private Countries evil_country;
  private int alliance;
  private string countryName = string.Empty;
  private string parliamentName = string.Empty;
  private string leaderName = string.Empty;
  private string postName = string.Empty;
  private string rulingPartyName = string.Empty;
  private string postCall = string.Empty;
  private int[] result_number = Array.Empty<int>();
  private int france;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    Country country1 = gameState.countries[Countries.USA];
    Country country2 = gameState.countries[Countries.France];
    Country country3 = gameState.countries[Countries.China];
    if (!country1.activeInGame || (double) country1.RelationshipWithPlayer >= 15.0 || country1.militaryAlliance != Country.MilitaryAllianceType.NATO && gameState.countries[Countries.USA].militaryAlliance != Country.MilitaryAllianceType.AACS)
    {
      if (country2.activeInGame && (double) country2.RelationshipWithPlayer < 15.0 && !gameState.activeModificators.ContainsKey(64 /*0x40*/) && (country2.militaryAlliance == Country.MilitaryAllianceType.NATO || gameState.countries[Countries.France].militaryAlliance == Country.MilitaryAllianceType.AACS))
      {
        Countries? puppetOf = country2.puppetOf;
        Countries countries = Countries.USSR;
        if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue))
          goto label_4;
      }
      Dictionary<Countries, DiplomacyButtonState> dictionary;
      if (!country3.activeInGame || gameState.currentWars.ContainsKey(Wars.ChineseWar) || gameState.endedWars.ContainsKey(Wars.ChineseWar) || (double) country3.RelationshipWithPlayer >= 15.0 || gameState.activeDiplomacyButtons.TryGetValue(60, out dictionary) && dictionary.ContainsKey(Countries.China))
        return false;
    }
label_4:
    return gameState.politicPositions[PoliticPosition.ForeignSecretary].HasValue;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    if ((double) gameState1.countries[Countries.USA].RelationshipWithPlayer < 15.0 && gameState1.countries[Countries.USA].activeInGame && (gameState1.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO || gameState1.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.AACS))
    {
      this.evil_country = Countries.USA;
      this.alliance = 0;
      eventDrawInfo.optionsCount = 4;
    }
    else
    {
      if ((double) gameState1.countries[Countries.France].RelationshipWithPlayer < 15.0)
      {
        Countries? puppetOf = gameState1.countries[Countries.France].puppetOf;
        Countries countries = Countries.USSR;
        if (!(puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue) && !gameState1.activeModificators.ContainsKey(64 /*0x40*/) && (gameState1.countries[Countries.France].militaryAlliance == Country.MilitaryAllianceType.NATO || gameState1.countries[Countries.France].militaryAlliance == Country.MilitaryAllianceType.AACS))
        {
          this.evil_country = Countries.France;
          this.alliance = 1;
          eventDrawInfo.optionsCount = 3;
          goto label_6;
        }
      }
      this.evil_country = Countries.China;
      this.alliance = 2;
      eventDrawInfo.optionsCount = 3;
    }
label_6:
    gameState1.characters[gameState1.politicPositions[PoliticPosition.ForeignSecretary].Value].monthsOfIllness += 6;
    eventDrawInfo.character = gameState1.politicPositions[PoliticPosition.ForeignSecretary];
    eventDrawInfo.eventTitle = string.Format(LanguageManager.inst["events", "events18Title"], (object) CountryUtils.GetCountryName(gameState1, this.evil_country));
    EventDrawInfo eventDrawInfo1 = eventDrawInfo;
    string format1 = LanguageManager.inst["events", $"events18Desc{this.alliance}"];
    object[] objArray1 = new object[5]
    {
      (object) CountryUtils.GetCountryName(gameState1, Countries.USA, true),
      (object) CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true),
      (object) LanguageManager.inst["events", $"events18Defcon{gameState1.Defcon - 1}"],
      null,
      null
    };
    LanguageManager inst1 = LanguageManager.inst;
    GameState gameState4 = gameState1;
    Characters? politicPosition = gameState1.politicPositions[PoliticPosition.ForeignSecretary];
    int character1 = (int) politicPosition.Value;
    string str1 = $"events18faction{(int) PoliticUtils.GetFactionFromPolitician(gameState4, (Characters) character1)}";
    objArray1[3] = (object) inst1["events", str1];
    objArray1[4] = gameState1.countries[Countries.France].trade ? (object) LanguageManager.inst["events", "events18FraTrade"] : (object) (string) null;
    string str2 = string.Format(format1, objArray1);
    eventDrawInfo1.eventDesc = str2;
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    this.result_number = new int[eventDrawInfo.optionsCount];
    if (this.alliance == 1 && gameState1.countries[Countries.USA].militaryAlliance != Country.MilitaryAllianceType.NATO)
    {
      EventDrawInfo eventDrawInfo2 = eventDrawInfo;
      string format2 = LanguageManager.inst["events", "events18Desc1var1"];
      object[] objArray2 = new object[5]
      {
        (object) CountryUtils.GetCountryName(gameState1, Countries.USA, true),
        (object) CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true),
        (object) LanguageManager.inst["events", $"events18Defcon{gameState1.Defcon - 1}"],
        null,
        null
      };
      LanguageManager inst2 = LanguageManager.inst;
      GameState gameState5 = gameState1;
      politicPosition = gameState1.politicPositions[PoliticPosition.ForeignSecretary];
      int character2 = (int) politicPosition.Value;
      string str3 = $"events18faction{(int) PoliticUtils.GetFactionFromPolitician(gameState5, (Characters) character2)}";
      objArray2[3] = (object) inst2["events", str3];
      objArray2[4] = gameState1.countries[Countries.France].trade ? (object) LanguageManager.inst["events", "events18FraTrade"] : (object) (string) null;
      string str4 = string.Format(format2, objArray2);
      eventDrawInfo2.eventDesc = str4;
    }
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter thirdCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events18Answer{index}var{this.alliance}"];
      switch (this.evil_country)
      {
        case Countries.USA:
          int[] numArray1 = new int[8]
          {
            25,
            -25,
            25,
            -25,
            -25,
            -50,
            -70,
            10
          };
          int[] numArray2 = new int[8]
          {
            -100,
            -90,
            -80,
            -50,
            -30,
            25,
            50,
            -20
          };
          int[] numArray3 = new int[8]
          {
            -150,
            -100,
            -100,
            -70,
            -80,
            45,
            70,
            -50
          };
          switch (index)
          {
            case 0:
              conditionsFormatter.AddDefconCondition(gameState1, 2, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Greater);
              this.AddRelationsWithCountry(gameState1, this.evil_country, 40, unitOfWorkArray1[index]);
              unitOfWorkArray1[index].AddPoliticalPower((float) numArray1[(int) HighCouncilUtils.GetLeadingFaction(gameState1)]);
              unitOfWorkArray1[index].AddDefcon(-1);
              break;
            case 1:
              this.AddRelationsWithCountry(gameState1, this.evil_country, 70, unitOfWorkArray1[index]);
              unitOfWorkArray1[index].AddAmericanArmyLevel(gameState1, -3f);
              unitOfWorkArray1[index].AddReserveAction(-50);
              unitOfWorkArray1[index].AddPoliticalPower((float) numArray2[(int) HighCouncilUtils.GetLeadingFaction(gameState1)]);
              unitOfWorkArray1[index].AddWarheadsQuantity(-10f);
              unitOfWorkArray1[index].AddCombatability(-10f);
              break;
            case 2:
              this.AddRelationsWithCountry(gameState1, this.evil_country, 70, unitOfWorkArray1[index]);
              unitOfWorkArray1[index].AddPoliticalPower((float) numArray3[(int) HighCouncilUtils.GetLeadingFaction(gameState1)]);
              if (gameState1.doctrines[DoctrineType.DiplomacyLine].branch != AbstractDoctrine.DoctrineBranchType.Bottom || gameState1.doctrines[DoctrineType.DiplomacyLine].number != 1)
              {
                conditionsFormatter.HasTwoFactionDominate(gameState1, Factions.Reformist, Factions.LiberalDemocracy, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
                conditionsFormatter.CheckDoctrine(gameState1, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Central, 0, true);
                unitOfWorkArray1[index].AddChangeDoctrine(gameState1, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Bottom, 0);
                break;
              }
              conditionsFormatter.CheckDoctrine(gameState1, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Bottom, 0, true);
              unitOfWorkArray1[index].AddPoliticalPower((float) numArray3[(int) HighCouncilUtils.GetLeadingFaction(gameState1)]);
              unitOfWorkArray1[index].AddChangeDoctrine(gameState1, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Bottom, 1);
              break;
            case 3:
              conditionsFormatter.GetDoctrineType(gameState1, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 2, true);
              unitOfWorkArray1[index].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(string.Format(LanguageManager.inst["events", "events18Adds1"], (object) CountryUtils.GetCountryName(gameState1, this.evil_country, true)), "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => EndingsManager.inst.ExecuteEnding(3, gameState2)));
              break;
          }
          break;
        case Countries.China:
          int[] numArray4 = new int[8]
          {
            -50,
            -50,
            -40,
            -20,
            -15,
            -50,
            -50,
            -40
          };
          int[] numArray5 = new int[8]
          {
            50,
            25,
            50,
            -25,
            -25,
            -50,
            30,
            30
          };
          int[] numArray6 = new int[8]
          {
            -100,
            -100,
            -100,
            -70,
            -80,
            45,
            70,
            -100
          };
          this.AddRelationsWithCountry(gameState1, this.evil_country, 50, unitOfWorkArray1[index]);
          switch (index)
          {
            case 0:
              conditionsFormatter.AddReserveCondition(gameState1, 50, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
              unitOfWorkArray1[index].AddPoliticalPower((float) numArray4[(int) HighCouncilUtils.GetLeadingFaction(gameState1)]);
              unitOfWorkArray1[index].AddReserveAction(-50);
              break;
            case 1:
              unitOfWorkArray1[index].AddPoliticalPower((float) numArray5[(int) HighCouncilUtils.GetLeadingFaction(gameState1)]);
              unitOfWorkArray1[index].AddCombatability(-25f);
              break;
            case 2:
              conditionsFormatter.CheckDoctrine(gameState1, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Bottom, 0, false);
              conditionsFormatter.AddDefconCondition(gameState1, 5, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Equal);
              conditionsFormatter.AddMilitaryAllianceCondition(gameState1, Countries.USSR, true, Country.MilitaryAllianceType.PartnershipNATO);
              unitOfWorkArray1[index].AddPoliticalPower((float) numArray6[(int) HighCouncilUtils.GetLeadingFaction(gameState1)]);
              unitOfWorkArray1[index].AddCountryRelations(gameState1, -50f, Countries.USA);
              break;
          }
          break;
        case Countries.France:
          int[] numArray7 = new int[8]
          {
            25,
            10,
            -25,
            -15,
            -5,
            -10,
            -50,
            10
          };
          int[] numArray8 = new int[8]
          {
            -50,
            -10,
            -30,
            -20,
            -10,
            15,
            50,
            -35
          };
          int[] numArray9 = new int[8]
          {
            50,
            25,
            35,
            -25,
            -30,
            -45,
            -70,
            50
          };
          this.france = gameState1.countries[Countries.Britain].militaryAlliance != Country.MilitaryAllianceType.NATO ? (gameState1.countries[Countries.France].militaryAlliance != Country.MilitaryAllianceType.AACS ? 2 : 1) : 0;
          switch (index)
          {
            case 0:
              conditionsFormatter.AddCountryTradeCondition(gameState1, Countries.France, true);
              this.AddRelationsWithCountry(gameState1, this.evil_country, 40, unitOfWorkArray1[index]);
              // ISSUE: explicit reference operation
              ^ref eventDrawInfo.optionsNamesAlt[index] += this.AddModifesFrance(gameState1);
              unitOfWorkArray1[index].AddPoliticalPower((float) numArray7[(int) HighCouncilUtils.GetLeadingFaction(gameState1)]);
              if (gameState1.countries[Countries.France].trade)
                unitOfWorkArray1[index].AddCountryTrade(gameState1, Countries.France, false);
              unitOfWorkArray1[index].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState3, gameRules, gameScenario) =>
              {
                foreach (KeyValuePair<Countries, Country> keyValuePair in gameState3.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
                {
                  if (c.Value.activeInGame)
                  {
                    Countries? puppetOf = c.Value.puppetOf;
                    Countries countries = Countries.France;
                    if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue && c.Value.trade)
                      return c.Key != Countries.France;
                  }
                  return false;
                })))
                {
                  Dictionary<Countries, DiplomacyButtonState> dictionary;
                  if (gameState3.activeDiplomacyButtons.TryGetValue(2, out dictionary) && dictionary.ContainsKey(keyValuePair.Key))
                    gameState3.activeDiplomacyButtons[2].Remove(keyValuePair.Key);
                  keyValuePair.Value.trade = false;
                }
              }));
              break;
            case 1:
              this.AddRelationsWithCountry(gameState1, this.evil_country, 50, unitOfWorkArray1[index]);
              unitOfWorkArray1[index].AddPoliticalPower((float) numArray8[(int) HighCouncilUtils.GetLeadingFaction(gameState1)]);
              unitOfWorkArray1[index].AddReserveAction(-50);
              break;
            case 2:
              eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events18Answer{index}var{this.alliance}France{this.france}"];
              unitOfWorkArray1[index].AddPoliticalPower((float) numArray9[(int) HighCouncilUtils.GetLeadingFaction(gameState1)]);
              this.AddRelationsWithCountry(gameState1, this.evil_country, 50, unitOfWorkArray1[index]);
              if (this.france == 0)
              {
                conditionsFormatter.AddMilitaryAllianceCondition(gameState1, Countries.France, true, Country.MilitaryAllianceType.NATO);
                conditionsFormatter.AddKGBLoyalCondition(gameState1, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
                conditionsFormatter.AddKGBPowerCondition(gameState1, 60f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
                unitOfWorkArray1[index].AddSpecialServices(-25f);
                unitOfWorkArray1[index].AddSpecialServicesLoyalty(-25f);
                break;
              }
              if (this.france == 1)
              {
                conditionsFormatter.AddKGBLoyalCondition(gameState1, 80f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
                conditionsFormatter.AddKGBPowerCondition(gameState1, 80f, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
                unitOfWorkArray1[index].AddSpecialServices(-30f);
                unitOfWorkArray1[index].AddSpecialServicesLoyalty(-30f);
                break;
              }
              conditionsFormatter.AddProductionPotentialCondition(gameState1, 8, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
              unitOfWorkArray1[index].AddLightIndustryEffectiveness(-10f);
              unitOfWorkArray1[index].AddHeavyIndustryEffectiveness(-10f);
              unitOfWorkArray1[index].AddAgroEffectiveness(-10f);
              break;
          }
          break;
      }
      eventDrawInfo.optionsConditions[index] = this.GenerateConditions(conditionsFormatter, secondCondition, thirdCondition);
      eventDrawInfo.optionsEnabled[index] = this.CheckConditions(conditionsFormatter, secondCondition, thirdCondition);
      // ISSUE: explicit reference operation
      ^ref eventDrawInfo.optionsNamesAlt[index] += this.GenerateOptionsNamesAlt(unitOfWorkArray1[index], unitOfWorkArray2[index]);
      if (index == 0 && this.evil_country == Countries.France)
        unitOfWorkArray1[index].AddActiveModifies(gameState1, 64 /*0x40*/, true, true, 6);
      unitOfWorkArray1[index] = this.ConvertDesctiptinonResult(gameState1, this.result_number[index], unitOfWorkArray1[index], unitOfWorkArray2[index]);
    }
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    string str = "";
    if (gameState.countries[Countries.Vietnam].economyAlliance == Country.EconomyAllianceType.COMECON)
      str += LanguageManager.inst["events", "events18ChinaWarVietnam"];
    if (gameState.countries[Countries.Japan].economyAlliance == Country.EconomyAllianceType.COMECON)
      str += LanguageManager.inst["events", "events18ChinaWarJapan"];
    if (gameState.countries[Countries.India].economyAlliance == Country.EconomyAllianceType.COMECON)
      str += LanguageManager.inst["events", "events18ChinaWarIndia"];
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return choice == 2 && this.alliance == 1 ? string.Format(LanguageManager.inst["events", $"events18Result{this.alliance}_{choice}var{this.france}"], gameState.countries[Countries.France].trade ? (object) LanguageManager.inst["events", "events18FraNoTrade"] : (object) (string) null, (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) str) : string.Format(LanguageManager.inst["events", $"events18Result{this.alliance}_{choice}"], gameState.countries[Countries.France].trade ? (object) LanguageManager.inst["events", "events18FraNoTrade"] : (object) (string) null, (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) str);
  }

  private string AddModifesFrance(GameState gameState)
  {
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    textFormatter.AddActiveModifies(gameState, 64 /*0x40*/, true, true, 6);
    textFormatter.AddText(LanguageManager.inst["modif_desc", "modifInfluence"], "blue");
    textFormatter.AddExport(-0.7f);
    textFormatter.AddHeavyIndustryEffectiveness(-0.5f);
    return textFormatter.Finalize();
  }

  private string FormatEndingText(
    GameState gamestate,
    int choice,
    params string[] additionalStrings)
  {
    StringBuilder stringBuilder = new StringBuilder();
    if (this.result_number[choice] > 0)
      stringBuilder.AppendLine($"<align=center><b>{LanguageManager.inst["events", $"outcome{this.result_number[choice]}"]}</b></align>");
    object[] array = ((IEnumerable<object>) new object[6]
    {
      (object) this.countryName,
      (object) this.parliamentName,
      (object) this.postName,
      (object) this.leaderName,
      (object) this.rulingPartyName,
      (object) this.postCall
    }).Concat<object>((IEnumerable<object>) additionalStrings).ToArray<object>();
    stringBuilder.AppendLine(string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice]}" : $"events{this.Id}Result{choice}"], array));
    return stringBuilder.ToString();
  }

  private void AddRelationsWithCountry(
    GameState gameState1,
    Countries country,
    int value,
    UnitOfWork desc)
  {
    desc.AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(string.Format(LanguageManager.inst["events", "events18Adds0"], (object) CountryUtils.GetCountryName(gameState1, country, true), (object) value), value > 0 ? "#006400" : "#FF0000")), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => gameState2.countries[country].RelationshipWithPlayer = (float) value));
  }

  private UnitOfWork ConvertDesctiptinonResult(
    GameState gameState,
    int number,
    UnitOfWork desc,
    UnitOfWork desc2,
    bool yes = true)
  {
    if (number > 0 & yes)
      desc = number == 1 ? desc : desc2;
    return desc;
  }

  private string GenerateConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter thirdCondition)
  {
    string conditions = (string) null;
    if (firstCondition.HasConditions && secondCondition.HasConditions && thirdCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2 + secondCondition.Finalize().Item2 + thirdCondition.Finalize().Item2;
    else if (firstCondition.HasConditions && secondCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2 + secondCondition.Finalize().Item2;
    else if (firstCondition.HasConditions)
      conditions = firstCondition.Finalize().Item2;
    else if (secondCondition.HasConditions)
      conditions = secondCondition.Finalize().Item2;
    return conditions;
  }

  private bool CheckConditions(
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter firstCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter secondCondition,
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter thirdCondition)
  {
    if (firstCondition.HasConditions && secondCondition.HasConditions && thirdCondition.HasConditions)
      return firstCondition.Finalize().Item1 && secondCondition.Finalize().Item1 && thirdCondition.Finalize().Item1;
    if (firstCondition.HasConditions && secondCondition.HasConditions)
      return firstCondition.Finalize().Item1 && secondCondition.Finalize().Item1;
    if (firstCondition.HasConditions)
      return firstCondition.Finalize().Item1;
    return !secondCondition.HasConditions || secondCondition.Finalize().Item1;
  }

  private void DoEvent(GameState gameState, int choice)
  {
    if (!this.IfThisEventWasEverDone(gameState))
      this.MarkEventAsDone(gameState, choice);
    else
      gameState.eventsDone[this.Id].choice = choice;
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
