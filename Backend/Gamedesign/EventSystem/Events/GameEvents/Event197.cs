using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(197)]
public class Event197 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 116,
    startDate = DateTime.MinValue,
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Message
  };
  private string countryName = string.Empty;
  private string parliamentName = string.Empty;
  private string leaderName = string.Empty;
  private string postName = string.Empty;
  private string rulingPartyName = string.Empty;
  private string postCall = string.Empty;
  private int[] result_number = Array.Empty<int>();

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState) => false;

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 1;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    int num1 = 0;
    int num2 = 0;
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
    {
      if (!c.Value.activeInGame)
        return false;
      return c.Value.zoneType == Country.ZoneType.Africa || c.Value.zoneType == Country.ZoneType.SouthAmerica || c.Value.zoneType == Country.ZoneType.SouthEastAsia;
    })))
    {
      Countries? puppetOf = keyValuePair.Value.puppetOf;
      Countries countries1 = Countries.USSR;
      if (puppetOf.GetValueOrDefault() == countries1 & puppetOf.HasValue)
      {
        ++num1;
      }
      else
      {
        puppetOf = keyValuePair.Value.puppetOf;
        Countries countries2 = Countries.USA;
        if (puppetOf.GetValueOrDefault() == countries2 & puppetOf.HasValue)
          ++num2;
      }
    }
    if (gameState.countries[Countries.USA].militaryAlliance != Country.MilitaryAllianceType.None)
      num2 += gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.NATO));
    if (gameState.countries[Countries.USSR].militaryAlliance == Country.MilitaryAllianceType.WarsawPact)
      num1 += gameState.countries.Count<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c => c.Value.activeInGame && c.Value.militaryAlliance == Country.MilitaryAllianceType.WarsawPact));
    if ((double) StatisticUtils.GetIPI(gameState) > (double) gameState.AmericanEconomyLevel / 10.0)
      num1 += 3;
    else
      num2 += 3;
    int choice = num1 <= num2 ? 2 : 1;
    if (gameState.countries[Countries.USA].militaryAlliance != Country.MilitaryAllianceType.NATO)
      choice = 1;
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter[] textFormatterArray = new Backend.Gamedesign.Utils.TextFormatter.TextFormatter[1];
    UnitOfWork[] unitOfWorkArray1 = new UnitOfWork[1];
    UnitOfWork[] unitOfWorkArray2 = new UnitOfWork[1];
    Backend.Gamedesign.Utils.TextFormatter.TextFormatter textFormatter = Backend.Gamedesign.Utils.TextFormatter.TextFormatter.StartCreation();
    textFormatterArray[0] = textFormatter;
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray1[index] = UnitOfWork.StartCreation();
      unitOfWorkArray2[index] = UnitOfWork.StartCreation();
      eventDrawInfo.optionsEnabled[index] = true;
    }
    Country country = gameState.countries[Countries.Nicaragua];
    switch (choice)
    {
      case 1:
        country.governmentType = new Country.GovernmentType?(Country.GovernmentType.SocialistReformism);
        country.rulingPartyName = Country.PartyName.SocialistParty;
        country.ForeignPolicyVector = 80f;
        country.RelationshipWithPlayer = 75f;
        if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
          country.militaryAlliance = Country.MilitaryAllianceType.OfficialNeutrality;
        country.puppetOf = new Countries?(Countries.USSR);
        country.puppetType = Country.PuppetType.UnderInfluence;
        break;
      case 2:
        country.governmentType = new Country.GovernmentType?(Country.GovernmentType.LiberalConservative);
        country.rulingPartyName = Country.PartyName.LiberalConservativeParty;
        country.ForeignPolicyVector = 30f;
        country.RelationshipWithPlayer = 50f;
        if (gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO)
          country.militaryAlliance = Country.MilitaryAllianceType.OfficialNeutrality;
        country.puppetOf = new Countries?(Countries.USA);
        country.puppetType = Country.PuppetType.UnderInfluence;
        break;
    }
    if (gameState.countries[Countries.USA].activeInGame)
      gameState.countries[Countries.USA].RelationshipWithPlayer += 35f;
    gameState.currentWars.Remove(Wars.NicaraguanWar);
    gameState.endedWars.Add(Wars.NicaraguanWar, new WarEndingInfo()
    {
      endingNum = choice,
      warResultStatus = WarInfo.WarResultStatus.StatusQuo
    });
    this.MarkEventAsDone(gameState, choice);
    eventDrawInfo.eventDesc = eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
    eventDrawInfo.eventNextButtonAltText = string.Empty;
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", this.result_number[choice] > 0 ? $"events{this.Id}Result{choice}var{this.result_number[choice]}" : $"events{this.Id}Result{choice}"], (object) this.countryName, (object) this.parliamentName, (object) this.postName, (object) this.leaderName, (object) this.rulingPartyName, (object) this.postCall);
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
