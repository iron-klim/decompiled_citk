using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.ConditionsFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(128 /*0x80*/)]
public class Event128 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 110,
    startDate = new DateTime(1992, 1, 1),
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
  private bool uslovie;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (this.IfThisEventWasEverDone(gameState) || gameState.countries[Countries.Russia].puppetType == Country.PuppetType.EqualState || gameState.regionsStorage[Regions.SouthKuriles] != Countries.Russia || !gameState.countries[Countries.USA].activeInGame || !gameState.countries[Countries.Japan].activeInGame)
      return false;
    Countries? puppetOf = gameState.countries[Countries.Japan].puppetOf;
    Countries countries = Countries.USA;
    return puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue;
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.countryName = CountryUtils.GetCountryName(gameState, gameState.playerCountry, true);
    this.parliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState, 4, true);
    this.leaderName = PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true);
    this.postName = PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President, true);
    this.rulingPartyName = CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1;
    this.postCall = MinisterUtils.GetLeaderCallName(gameState, true);
    eventDrawInfo.optionsCount = 5;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[eventDrawInfo.optionsCount];
    this.result_number = new int[eventDrawInfo.optionsCount];
    int num1 = 0;
    if (gameState.doctrines[DoctrineType.DiplomacyLine].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
      ++num1;
    if (gameState.doctrines[DoctrineType.InternationalDepartment].branch != AbstractDoctrine.DoctrineBranchType.Top)
      ++num1;
    if (gameState.doctrines[DoctrineType.InternationalTreaties].branch != AbstractDoctrine.DoctrineBranchType.Top)
      ++num1;
    if ((double) StatisticUtils.GetIPI(gameState) > (double) gameState.AmericanEconomyLevel / 10.0)
      num1 += 2;
    if ((double) gameState.Combatability > (double) gameState.AmericanArmyLevel)
      num1 += 2;
    int num2;
    if (gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.EU)
      num2 = num1 + 3;
    else if (gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.COMECON && gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => ((c.Value.activeInGame ? 1 : 0) & (c.Value.economyAlliance == Country.EconomyAllianceType.COMECON ? 1 : (c.Value.economyAlliance == Country.EconomyAllianceType.AssociativeCOMECON ? 1 : 0))) != 0)).Count<KeyValuePair<Countries, Country>>() > gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => ((c.Value.activeInGame ? 1 : 0) & (c.Value.economyAlliance == Country.EconomyAllianceType.EU ? 1 : (c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO ? 1 : 0))) != 0)).Count<KeyValuePair<Countries, Country>>())
      num2 = num1 + 2;
    this.result_number[1] = !this.IfThisEventWasEverDone(gameState) ? 1 : 2;
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter1 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter conditionsFormatter2 = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter thirdCondition = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.OR);
      eventDrawInfo.optionsNames[index] = string.Format(LanguageManager.inst["events", $"events{this.Id}Answer{index}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
      switch (index)
      {
        case 0:
          conditionsFormatter1.HasFactionsDominateByList(gameState, new HashSet<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.NationalLiberal
          }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.LessOE).HasFactionsDominateByList(gameState, new HashSet<Factions>()
          {
            Factions.Reformist,
            Factions.LiberalDemocracy
          }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Central, 0, false);
          unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState, Regions.Kuriles, Countries.Japan).AddRegionsCountryToCountry(gameState, Regions.SouthKuriles, Countries.Japan);
          unitOfWorkArray1[index].AddCountryRelations(gameState, 75f, Countries.Japan).AddCountryRelations(gameState, -25f, Countries.Russia, change_name: true).AddUnityLevel(-20f).AddAmericanArmyLevel(gameState, 5f).AddCombatability(-20f).AddLiberalizationLevel(20f).AddMilitaryStaffLoyalty(-20f).AddSpecialServices(-20f).AddReserveAction(300).AddCountryZoneRelations(5f);
          if (gameState.Defcon < 5)
            unitOfWorkArray1[index].AddDefcon(1);
          unitOfWorkArray1[index].AddTraitPoliticPowerByList(-15f, new List<Traits>()
          {
            Traits.Peaceful,
            Traits.StrongArm,
            Traits.Uncompromising,
            Traits.Atlantophobe,
            Traits.Chauvinist
          }).AddTraitPoliticPowerByList(10f, new List<Traits>()
          {
            Traits.Orientalist,
            Traits.Atlantophile,
            Traits.Compromise,
            Traits.EffectiveManager,
            Traits.Economical
          }).AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
          {
            Factions.Reformist,
            Factions.LiberalDemocracy,
            Factions.NeoTrotskyist
          }).AddFactionLoyalNumByList(gameState, -25f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.NationalLiberal
          });
          break;
        case 1:
          if (!this.IfThisEventWasEverDone(gameState))
          {
            unitOfWorkArray1[index].AddCountryRelations(gameState, -10f, Countries.Japan).AddCountryRelations(gameState, 5f, Countries.Russia, change_name: true).AddUnityLevel(5f).AddMilitaryStaffLoyalty(5f).AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
            {
              Factions.SocialPatriot,
              Factions.NeoStalinist,
              Factions.NationalLiberal
            });
            break;
          }
          eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer1var1"];
          break;
        case 2:
          conditionsFormatter1.HasFactionsDominateByList(gameState, new HashSet<Factions>()
          {
            Factions.Reformist,
            Factions.LiberalDemocracy,
            Factions.NationalLiberal
          }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE).CheckDoctrine(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 0, false);
          unitOfWorkArray1[index].AddCountryRelations(gameState, 15f, Countries.Japan).AddUnityLevel(-15f).AddAmericanArmyLevel(gameState, 10f).AddCombatability(-25f).AddLiberalizationLevel(25f).AddSpecialServices(-15f).AddMilitaryStaffLoyalty(-15f).AddReserveAction(50);
          break;
        case 3:
          conditionsFormatter2.AddProductionPotentialCondition(gameState, 9, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE);
          if (gameState.countries[Countries.USSR].economyAlliance == Country.EconomyAllianceType.COMECON)
            conditionsFormatter2.AddEconomyAllianceCount(gameState, 20, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.GreaterOE, Country.EconomyAllianceType.COMECON);
          if (gameState.countries[Countries.China].activeInGame && gameState.countries[Countries.USSR].militaryAlliance == Country.MilitaryAllianceType.WarsawPact)
            conditionsFormatter2.AddMilitaryAllianceCondition(gameState, Countries.China, true, Country.MilitaryAllianceType.WarsawPact);
          conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.DiplomacyLine, AbstractDoctrine.DoctrineBranchType.Top, 2, false);
          conditionsFormatter1.GetDoctrineType(gameState, DoctrineType.InternationalDepartment, AbstractDoctrine.DoctrineBranchType.Top, 1, false);
          unitOfWorkArray1[index].AddRegionsCountryToCountry(gameState, Regions.SouthKuriles, Countries.Japan).AddCountryRelations(gameState, 20f, Countries.Japan, true).AddDiplomacyVector(gameState, Countries.Japan, 25f, needParagraph: true).AddCountryRelations(gameState, -10f, Countries.Russia, true, change_name: true).AddUnityLevel(-10f, true).AddAmericanArmyLevel(gameState, -10f, true).AddCombatability(-10f, true).AddLiberalizationLevel(10f, true).AddMilitaryStaffLoyalty(-10f, true).AddSpecialServices(-10f, true);
          Countries? puppetOf = gameState.countries[Countries.Japan].puppetOf;
          Countries countries = Countries.USA;
          if (puppetOf.GetValueOrDefault() == countries & puppetOf.HasValue && gameState.countries[Countries.Japan].puppetType != Country.PuppetType.None)
            unitOfWorkArray1[index].AddChangePuppetType(gameState, Countries.Japan, Countries.USA, gameState.countries[Countries.Japan].puppetType, false, change_name2: true);
          if (gameState.countries[Countries.Japan].hasBase == Country.BasesType.American)
            unitOfWorkArray1[index].AddCountryBase(gameState, Countries.Japan, Countries.USA);
          if (gameState.countries[Countries.Japan].militaryAlliance != Country.MilitaryAllianceType.OfficialNeutrality)
            unitOfWorkArray1[index].AddCountryMilitaryAlliance(true, gameState, Countries.Japan, Country.MilitaryAllianceType.OfficialNeutrality);
          unitOfWorkArray1[index].AddTraitPoliticPowerByList(-7f, new List<Traits>()
          {
            Traits.Peaceful,
            Traits.StrongArm,
            Traits.Uncompromising,
            Traits.Atlantophobe,
            Traits.Chauvinist
          }).AddTraitPoliticPowerByList(5f, new List<Traits>()
          {
            Traits.Orientalist,
            Traits.Atlantophile,
            Traits.Compromise,
            Traits.EffectiveManager,
            Traits.Economical
          }).AddFactionLoyalNumByList(gameState, 5f, new List<Factions>()
          {
            Factions.Reformist,
            Factions.LiberalDemocracy,
            Factions.NeoTrotskyist
          }).AddFactionLoyalNumByList(gameState, -15f, new List<Factions>()
          {
            Factions.SocialPatriot,
            Factions.NeoStalinist,
            Factions.NationalLiberal
          });
          break;
        case 4:
          conditionsFormatter1.AddCheckUnderOurInfl(gameState, Countries.Japan);
          unitOfWorkArray1[index].AddText(LanguageManager.inst["events", $"events{this.Id}Adds0"], "#006400");
          break;
      }
      eventDrawInfo.optionsConditions[index] = this.GenerateConditions(conditionsFormatter1, conditionsFormatter2, thirdCondition);
      eventDrawInfo.optionsEnabled[index] = this.CheckConditions(conditionsFormatter1, conditionsFormatter2, thirdCondition);
      eventDrawInfo.optionsNamesAlt[index] = this.GenerateOptionsNamesAlt(unitOfWorkArray1[index], unitOfWorkArray2[index]);
      unitOfWorkArray1[index] = this.ConvertDesctiptinonResult(gameState, this.result_number[index], unitOfWorkArray1[index], unitOfWorkArray2[index]);
    }
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.DoEvent(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return this.FormatEndingText(gameState, choice);
  }

  private string FormatEndingText(
    GameState gamestate,
    int choice,
    params string[] additionalStrings)
  {
    StringBuilder stringBuilder = new StringBuilder();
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
