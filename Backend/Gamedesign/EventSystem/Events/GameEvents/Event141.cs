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

[Event(141)]
public class Event141 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 1,
    startDate = new DateTime(1992, 11, 7),
    endDate = new DateTime(1992, 11, 30),
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Default
  };
  private int number_text;

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return gameState.eventsDone.ContainsKey(138) && gameState.americanPresident != AmericanPresident.Trump && gameState.americanPresident != AmericanPresident.Paul && !this.IfThisEventWasEverDone(gameState) && gameState.countries[Countries.USA].activeInGame && gameState.countries[Countries.USA].militaryAlliance == Country.MilitaryAllianceType.NATO;
  }

  public override UnitOfWork[] StartEvent(GameState gameState1, EventDrawInfo eventDrawInfo)
  {
    this.number_text = !gameState1.eventsDone.ContainsKey(138) ? 1 : gameState1.eventsDone[138].choice;
    eventDrawInfo.optionsCount = 1;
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
    if (this.number_text == 0)
      gameState.americanPresident = CountryUtils.GetUSleader(gameState, AmericanPresident.Dole, AmericanPresident.Ducacis, AmericanPresident.Perro);
    else
      gameState.americanPresident = CountryUtils.GetUSleader(gameState, AmericanPresident.Bush, AmericanPresident.Clinton, AmericanPresident.Perro);
    int num = 0;
    switch (gameState.americanPresident)
    {
      case AmericanPresident.Bush:
      case AmericanPresident.Dole:
        gameState.countries[Countries.USA].governmentType = new Country.GovernmentType?(Country.GovernmentType.LiberalConservative);
        gameState.countries[Countries.USA].rulingPartyName = Country.PartyName.LiberalConservativeParty;
        num = gameState.americanPresident == AmericanPresident.Bush ? 0 : 1;
        break;
      case AmericanPresident.Clinton:
      case AmericanPresident.Ducacis:
        gameState.countries[Countries.USA].governmentType = new Country.GovernmentType?(Country.GovernmentType.LiberalProgressive);
        gameState.countries[Countries.USA].rulingPartyName = Country.PartyName.LiberalProgressiveParty;
        num = gameState.americanPresident == AmericanPresident.Ducacis ? 2 : 3;
        break;
      case AmericanPresident.Perro:
        gameState.countries[Countries.USA].governmentType = new Country.GovernmentType?(Country.GovernmentType.Centrism);
        gameState.countries[Countries.USA].rulingPartyName = Country.PartyName.CentristParty;
        num = 4;
        break;
    }
    int choice1 = 3;
    AmericanPresident americanPresident = gameState.americanPresident;
    switch (americanPresident)
    {
      case AmericanPresident.Ducacis:
        choice1 = 0;
        break;
      case AmericanPresident.Dole:
        choice1 = 1;
        break;
      default:
        if (gameState.americanPresident != AmericanPresident.Bush)
        {
          switch (americanPresident)
          {
            case AmericanPresident.Clinton:
              choice1 = 3;
              break;
            case AmericanPresident.Perro:
              choice1 = 2;
              break;
          }
        }
        else
          goto case AmericanPresident.Dole;
        break;
    }
    this.MarkEventAsDone(gameState, choice1);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{num}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
  }
}
