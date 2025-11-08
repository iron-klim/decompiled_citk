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

[Event(164)]
public class Event164 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = new DateTime(1989, 6, 1),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private string parliament;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (gameState.activeModificators.ContainsKey(97) || gameState.countries[Countries.Ukraine].rulingPartyName == Country.PartyName.LiberalConservativeParty || gameState.countries[Countries.Ukraine].puppetType == Country.PuppetType.Autonomy || !PoliticUtils.CheckAllMinisters(gameState) || this.IfThisEventWasEverDone(gameState) || !gameState.countries[Countries.Ukraine].activeInGame || gameState.countries[Countries.Ukraine].puppetType >= Country.PuppetType.PuppetOtherState || gameState.countries[Countries.Ukraine].leaderType == Country.LeaderType.Separatist)
      return false;
    if ((double) gameState.countries[Countries.Ukraine].ForeignPolicyVector < 50.0)
      return true;
    return (double) gameState.RadicalsPower > 50.0 && (double) gameState.countries[Countries.Ukraine].RelationshipWithPlayer < 60.0;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    this.parliament = HighCouncilUtils.GetOfficialParliamentName(gameState1, includeCountryName: true, country: Countries.Ukraine, Add: !gameState1.acceptedDecisions.Contains(112 /*0x70*/) ? "SS" : "PR");
    eventDrawInfo.optionsCount = 3;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true), (object) this.parliament);
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[] conditionsFormatterArray = new Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      conditionsFormatterArray[index] = Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.StartCreation(Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.MainConditionOperator.AND);
      eventDrawInfo.optionsEnabled[index] = true;
      eventDrawInfo.optionsNames[index] = LanguageManager.inst["events", $"events{this.Id}Answer{index}"];
    }
    unitOfWorkArray[0].AddRadicalsPower(-10f).AddCountryRelations(gameState1, 20f, Countries.Ukraine, change_name: true).AddDiplomacyVector(gameState1, Countries.Ukraine, 15f, change_name: true).AddSubjectRels(gameState1, Countries.USSR, 5f).AddIntelligentsiaLoyalty(-15f).AddUnityLevel(-5f).AddLiberalizationLevel(-5f).AddSubjectPoliticPower(gameState1, -5f, Countries.Ukraine).AddSubjectPoliticLoyality(gameState1, -10f, Countries.Ukraine);
    if (gameState1.countries.Any<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO)))
      unitOfWorkArray[0].AddCountryMilitaryAllianceRels(gameState1, -5f, Country.MilitaryAllianceType.NATO);
    unitOfWorkArray[1].AddText(LanguageManager.inst["events", "events138Adds0"]);
    unitOfWorkArray[2].AddChangeLeaderType(gameState1, Countries.Ukraine, Country.LeaderType.Separatist);
    unitOfWorkArray[2].AddRadicalsPower(20f).AddCountryRelations(gameState1, -20f, Countries.Ukraine, change_name: true).AddDiplomacyVector(gameState1, Countries.Ukraine, -15f, change_name: true).AddSubjectRels(gameState1, Countries.USSR, -5f).AddUnityLevel(-20f).AddOrderLevel(-30f).AddSubjectDipVector(gameState1, Countries.USSR, -5f).AddLiberalizationLevel(5f).AddSubjectPoliticPower(gameState1, 5f, Countries.Ukraine);
    conditionsFormatterArray[1].HasFactionsDominateByList(gameState1, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
    conditionsFormatterArray[2].HasFactionsDominateByList(gameState1, new HashSet<Factions>()
    {
      Factions.SocialPatriot,
      Factions.NeoStalinist,
      Factions.NationalLiberal
    }, 200, Backend.Gamedesign.Utils.ConditionsFormatter.ConditionsFormatter.СomparisonOperator.Less);
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      if (index > 0)
      {
        // ISSUE: explicit reference operation
        ^ref eventDrawInfo.optionsConditions[index] += conditionsFormatterArray[index].Finalize().Item2;
        if (!conditionsFormatterArray[index].Finalize().Item1)
          eventDrawInfo.optionsEnabled[index] = false;
      }
      ref string local = ref eventDrawInfo.optionsNamesAlt[index];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{(index != 1 ? unitOfWorkArray[index].FinalizeInColor() : unitOfWorkArray[index].Finalize())}";
    }
    unitOfWorkArray[1].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => { }), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) =>
    {
      Country country = gameState2.countries[Countries.Ukraine];
      CountryUtils.TickSubjectsLeader(gameState2, Countries.Ukraine, -3);
      switch (gameState2.countries[Countries.Ukraine].leaderType)
      {
        case Country.LeaderType.Loyal:
          if (gameState2.doctrines[DoctrineType.StateStructure].branch == AbstractDoctrine.DoctrineBranchType.Bottom)
            country.puppetType = Country.PuppetType.InnerState;
          country.RelationshipWithPlayer += 50f;
          country.ForeignPolicyVector += 50f;
          country.governmentType = new Country.GovernmentType?(gameState2.countries[Countries.USSR].governmentType.Value);
          country.rulingPartyName = gameState2.countries[Countries.USSR].rulingPartyName;
          gameState2.UnityLevel -= 10f;
          gameState2.RadicalsPower += 5f;
          gameState2.OrderLevel += 5f;
          foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
          {
            if (c.Value.activeInGame)
            {
              Countries? puppetOf = c.Value.puppetOf;
              Countries playerCountry = gameState2.playerCountry;
              if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue)
                return c.Value.puppetType < Country.PuppetType.PuppetOtherState;
            }
            return false;
          })))
            keyValuePair.Value.RelationshipWithPlayer += 5f;
          using (IEnumerator<KeyValuePair<Countries, Country>> enumerator = gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
          {
            if (c.Value.activeInGame)
            {
              Countries? puppetOf = c.Value.puppetOf;
              Countries playerCountry = gameState2.playerCountry;
              if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue)
                return c.Value.puppetType < Country.PuppetType.PuppetOtherState;
            }
            return false;
          })).GetEnumerator())
          {
            while (enumerator.MoveNext())
              enumerator.Current.Value.ForeignPolicyVector += 5f;
            break;
          }
        case Country.LeaderType.Moderate:
          country.RelationshipWithPlayer += 25f;
          country.ForeignPolicyVector += 25f;
          CountryUtils.UpdateThirdWorldGovernmentType(country, gameState2.countries[Countries.Ukraine].governmentType.Value);
          country.rulingPartyName = CountryUtils.GetPartyNameFromGovernmentType(country.governmentType.Value);
          break;
        case Country.LeaderType.Separatist:
          country.puppetType = Country.PuppetType.EqualState;
          country.RelationshipWithPlayer -= 50f;
          country.ForeignPolicyVector -= 50f;
          country.governmentType = new Country.GovernmentType?(Country.GovernmentType.LiberalConservative);
          country.rulingPartyName = Country.PartyName.LiberalConservativeParty;
          gameState2.UnityLevel -= 15f;
          gameState2.RadicalsPower += 15f;
          gameState2.OrderLevel -= 15f;
          foreach (KeyValuePair<Countries, Country> keyValuePair in gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
          {
            if (c.Value.activeInGame)
            {
              Countries? puppetOf = c.Value.puppetOf;
              Countries playerCountry = gameState2.playerCountry;
              if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue)
                return c.Value.puppetType < Country.PuppetType.PuppetOtherState;
            }
            return false;
          })))
            keyValuePair.Value.RelationshipWithPlayer -= 15f;
          using (IEnumerator<KeyValuePair<Countries, Country>> enumerator = gameState2.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
          {
            if (c.Value.activeInGame)
            {
              Countries? puppetOf = c.Value.puppetOf;
              Countries playerCountry = gameState2.playerCountry;
              if (puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue)
                return c.Value.puppetType < Country.PuppetType.PuppetOtherState;
            }
            return false;
          })).GetEnumerator())
          {
            while (enumerator.MoveNext())
              enumerator.Current.Value.ForeignPolicyVector -= 15f;
            break;
          }
      }
    }));
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    string officialParliamentName = HighCouncilUtils.GetOfficialParliamentName(gameState, includeCountryName: true);
    (string, string) partyName = CountryUtils.GetPartyName(gameState, Countries.Ukraine, gameState.countries[Countries.Ukraine].rulingPartyName);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", choice == 1 ? $"events{this.Id}Result{choice}var{(int) gameState.countries[Countries.Ukraine].leaderType}" : $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) this.parliament, (object) partyName, (object) officialParliamentName);
  }
}
