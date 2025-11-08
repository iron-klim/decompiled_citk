using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.TextFormatter;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(139)]
public class Event139 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 1,
    startDate = new DateTime(1996, 11, 7),
    endDate = new DateTime(1996, 11, 30),
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private int number_text;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return gameState.eventsDone.ContainsKey(141) && gameState.americanPresident != AmericanPresident.Trump && gameState.americanPresident != AmericanPresident.Paul && !this.IfThisEventWasEverDone(gameState) && gameState.countries[Countries.USA].activeInGame && gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 1;
    this.number_text = !gameState1.eventsDone.ContainsKey(141) ? 3 : gameState1.eventsDone[141].choice;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc{this.number_text}"], (object) CountryUtils.GetCountryName(gameState1, gameState1.playerCountry, true));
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
    unitOfWorkArray[0].AddAction((Action<Backend.Gamedesign.Utils.TextFormatter.TextFormatter>) (textFormatter => textFormatter.AddText(LanguageManager.inst["events", "events138Adds0"])), (Action<GameState, GameRules, GameScenario>) ((gameState2, gameRules, gameScenario) => { }));
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      ref string local = ref eventDrawInfo.optionsNamesAlt[index];
      local = $"{local}<color=blue>{LanguageManager.inst["events", "AnswerResult"]}</color>\n{unitOfWorkArray[index].Finalize()}";
    }
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    bool flag = gameState.americanPresident == AmericanPresident.Perro;
    if (this.number_text == 0)
      gameState.americanPresident = CountryUtils.GetUSleader(gameState, AmericanPresident.Gore, AmericanPresident.Buchanan, AmericanPresident.Perro);
    else if (this.number_text == 1)
      gameState.americanPresident = CountryUtils.GetUSleader(gameState, AmericanPresident.Gore, AmericanPresident.Dole, AmericanPresident.Perro);
    else if (this.number_text == 2)
      gameState.americanPresident = CountryUtils.GetUSleader(gameState, AmericanPresident.Sanders, AmericanPresident.Buchanan, AmericanPresident.Perro);
    else if (this.number_text == 3)
      gameState.americanPresident = CountryUtils.GetUSleader(gameState, AmericanPresident.Clinton, AmericanPresident.Dole, AmericanPresident.Perro);
    switch (gameState.americanPresident)
    {
      case AmericanPresident.Clinton:
      case AmericanPresident.Gore:
        gameState.countries[Countries.USA].governmentType = new Country.GovernmentType?(Country.GovernmentType.LiberalProgressive);
        gameState.countries[Countries.USA].rulingPartyName = Country.PartyName.LiberalProgressiveParty;
        break;
      case AmericanPresident.Perro:
        gameState.countries[Countries.USA].governmentType = new Country.GovernmentType?(Country.GovernmentType.Centrism);
        gameState.countries[Countries.USA].rulingPartyName = Country.PartyName.CentristParty;
        break;
      case AmericanPresident.Sanders:
        gameState.countries[Countries.USA].governmentType = new Country.GovernmentType?(Country.GovernmentType.SocialDemocracy);
        gameState.countries[Countries.USA].rulingPartyName = Country.PartyName.LiberalProgressiveParty;
        break;
      case AmericanPresident.Dole:
        gameState.countries[Countries.USA].governmentType = new Country.GovernmentType?(Country.GovernmentType.LiberalConservative);
        gameState.countries[Countries.USA].rulingPartyName = Country.PartyName.LiberalConservativeParty;
        break;
      case AmericanPresident.Buchanan:
        gameState.countries[Countries.USA].governmentType = new Country.GovernmentType?(Country.GovernmentType.RightPopulism);
        gameState.countries[Countries.USA].rulingPartyName = Country.PartyName.LiberalConservativeParty;
        break;
    }
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return flag && gameState.americanPresident == AmericanPresident.Perro ? string.Format(LanguageManager.inst["events", $"events{this.Id}Result0"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true)) : string.Format(LanguageManager.inst["events", $"events{this.Id}Result{(int) gameState.americanPresident}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
  }
}
