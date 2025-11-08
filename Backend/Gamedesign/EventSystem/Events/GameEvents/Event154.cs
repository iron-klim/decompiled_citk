using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(154)]
public class Event154 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 121,
    startDate = DateTime.MinValue,
    endDate = DateTime.MaxValue,
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Message
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    return !this.IfThisEventWasEverDone(gameState) && !DoctrineUtils.IsOneParty(gameState);
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    eventDrawInfo.optionsCount = 1;
    eventDrawInfo.image = 31 /*0x1F*/;
    eventDrawInfo.eventTitle = $"{LanguageManager.inst["events", $"events{this.Id}Title"]} {HighCouncilUtils.GetOfficialParliamentName(gameState, 3)}";
    eventDrawInfo.optionsEnabled = new bool[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNames = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsNamesAlt = new string[eventDrawInfo.optionsCount];
    eventDrawInfo.optionsConditions = new string[eventDrawInfo.optionsCount];
    UnitOfWork[] unitOfWorkArray = new UnitOfWork[eventDrawInfo.optionsCount];
    for (int index = 0; index < eventDrawInfo.optionsCount; ++index)
    {
      unitOfWorkArray[index] = UnitOfWork.StartCreation();
      eventDrawInfo.optionsEnabled[index] = true;
    }
    eventDrawInfo.eventNextButtonAltText = LanguageManager.inst["events", $"events{this.Id}Adds0"] ?? "";
    Dictionary<Factions, int> places = new Dictionary<Factions, int>();
    gameState.GetParliamentState(places);
    gameState.GetDisplayableParliamentState(places);
    string str = "";
    foreach (KeyValuePair<Factions, MultiPartyClass> partyState in gameState.partyStates)
      partyState.Value.displayNumbersWhenMultiParty = places[partyState.Key];
    foreach (Factions factions in (Factions[]) Enum.GetValues(typeof (Factions)))
    {
      if (gameState.factionsStates[factions].factionBanState == FactionState.FactionBanState.Legal && factions != HighCouncilUtils.GetLeadingFaction(gameState))
        str = $"{str}\n\t{string.Format(LanguageManager.inst["events", $"events{this.Id}Desc1"], (object) $"<b>{HighCouncilUtils.GetCurrentFactionName(gameState, factions, true)}</b>", (object) gameState.parliamentState[(int) factions])}";
    }
    this.MarkEventAsDone(gameState, 1);
    eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", $"events{this.Id}Desc"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true), (object) HighCouncilUtils.GetOfficialParliamentName(gameState, 3), (object) str, (object) $"<b>{HighCouncilUtils.GetCurrentFactionName(gameState, HighCouncilUtils.GetLeadingFaction(gameState), true)}</b>", (object) gameState.parliamentState[(int) HighCouncilUtils.GetLeadingFaction(gameState)]);
    gameState.eventsDone[this.Id].expirationDate = gameState.date.AddMonths(24);
    return unitOfWorkArray;
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    foreach (KeyValuePair<Countries, Country> keyValuePair in gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (country => country.Value.activeInGame)))
      CountryUtils.MakeBoundaryForCountry(gameState, keyValuePair.Key);
    return string.Format(LanguageManager.inst["events", $"events{this.Id}Result{choice}"], (object) CountryUtils.GetCountryName(gameState, gameState.playerCountry, true));
  }
}
