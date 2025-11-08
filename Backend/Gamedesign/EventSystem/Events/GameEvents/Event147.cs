using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(147)]
public class Event147 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 121,
    startDate = new DateTime(1989, 8, 23),
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Message
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (this.IfThisEventWasEverDone(gameState) || !gameState.countries[Countries.Senegambia].activeInGame)
      return false;
    Countries? puppetOf = gameState.countries[Countries.Senegambia].puppetOf;
    Countries playerCountry = gameState.playerCountry;
    return !(puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue);
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    this.MarkEventAsDone(gameState, 1);
    eventDrawInfo.optionsCount = 1;
    eventDrawInfo.image = this.Id;
    eventDrawInfo.eventTitle = LanguageManager.inst["events", $"events{this.Id}Title"];
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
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
    unitOfWorkArray2[0].AddCountryOnMap(gameState, Countries.Senegambia, false);
    unitOfWorkArray2[0].AddCountryOnMap(gameState, Countries.Senegal, true);
    unitOfWorkArray2[0].AddCountryOnMap(gameState, Countries.Gambia, true);
    gameState.countries[Countries.Senegal].activeInGame = true;
    gameState.countries[Countries.Gambia].activeInGame = true;
    gameState.countries[Countries.Gambia].isCoupAvailable = true;
    gameState.countries[Countries.Gambia].SocPolStability = 50f;
    gameState.countries[Countries.Gambia].EconomicStability = 50f;
    gameState.countries[Countries.Senegal].isCoupAvailable = true;
    gameState.countries[Countries.Senegal].SocPolStability = 50f;
    gameState.countries[Countries.Senegal].EconomicStability = 50f;
    CountryUtils.TransferRegion(gameState, Regions.MainSenegal, Countries.Senegal);
    CountryUtils.TransferRegion(gameState, Regions.MainGambia, Countries.Gambia);
    this.DeleteCountry(gameState, Countries.Senegambia);
    eventDrawInfo.eventNextButtonAltText = $"<color=blue>{LanguageManager.inst["events", "OnceEffect"]}</color>\n{unitOfWorkArray2[0].FinalizeInColor()}";
    return unitOfWorkArray1;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
  }

  private void DeleteCountry(GameState gameState, Countries country)
  {
    Country country1 = gameState.countries[country];
    country1.activeInGame = false;
    country1.puppetOf = new Countries?();
    country1.puppetType = Country.PuppetType.None;
    country1.economyAlliance = Country.EconomyAllianceType.None;
    country1.leaderType = Country.LeaderType.None;
    country1.hasBase = Country.BasesType.None;
    country1.trade = false;
    country1.underOurSanctions = false;
    this.ClearDiplomacyButtonsForCountry(gameState, country);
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
