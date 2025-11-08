using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using System;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Events.GameEvents;

[Event(0)]
public class Event0 : AbstractEvent
{
  private readonly EventInfo eventInfo = new EventInfo()
  {
    priority = 10,
    startDate = new DateTime(1985, 3, 11),
    endDate = new DateTime(1985, 4, 1),
    countryLimitation = new Countries?(Countries.USSR),
    eventType = EventType.Message
  };

  public override EventInfo EventInfo => this.eventInfo;

  public override bool CheckConditions(GameState gameState)
  {
    if (this.IfThisEventWasEverDone(gameState))
      return false;
    PoliticPosition? politicPosition1 = gameState.politicPositions[Characters.Chernenko];
    PoliticPosition politicPosition2 = PoliticPosition.President;
    return !(politicPosition1.GetValueOrDefault() == politicPosition2 & politicPosition1.HasValue);
  }

  public override UnitOfWork[] StartEvent(GameState gameState, EventDrawInfo eventDrawInfo)
  {
    string politicFullName1 = PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter, true);
    string surname = PoliticUtils.GetSurname(gameState.gameCharacter, true);
    string politicFullName2 = PoliticUtils.GetPoliticFullName(gameState, Characters.Kuznetsov, true);
    string politicFullName3 = PoliticUtils.GetPoliticFullName(gameState, Characters.Chernenko, true);
    eventDrawInfo.eventTitle = LanguageManager.inst["events", "events0Title"];
    PoliticPosition? politicPosition1 = gameState.politicPositions[Characters.Gorbachev];
    PoliticPosition politicPosition2 = PoliticPosition.President;
    if (politicPosition1.GetValueOrDefault() == politicPosition2 & politicPosition1.HasValue)
    {
      eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", "events0Desc0"], (object) politicFullName1, (object) surname, (object) politicFullName2, (object) politicFullName3, (object) PoliticUtils.GetPoliticFullName(gameState, Characters.Gromyko, true));
    }
    else
    {
      PoliticPosition? politicPosition3 = gameState.politicPositions[Characters.Romanov];
      PoliticPosition politicPosition4 = PoliticPosition.President;
      if (politicPosition3.GetValueOrDefault() == politicPosition4 & politicPosition3.HasValue)
      {
        eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", "events0Desc1"], (object) politicFullName1, (object) surname, (object) politicFullName2, (object) politicFullName3, (object) PoliticUtils.GetPoliticFullName(gameState, Characters.Tikhonov, true), (object) PoliticUtils.GetPoliticFullName(gameState, Characters.Shcherbytsky, true));
      }
      else
      {
        politicPosition3 = gameState.politicPositions[Characters.Grishin];
        PoliticPosition politicPosition5 = PoliticPosition.President;
        if (politicPosition3.GetValueOrDefault() == politicPosition5 & politicPosition3.HasValue)
        {
          eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", "events0Desc2"], (object) politicFullName1, (object) surname, (object) politicFullName2, (object) politicFullName3, (object) PoliticUtils.GetPoliticFullName(gameState, Characters.Shcherbytsky, true));
        }
        else
        {
          politicPosition3 = gameState.politicPositions[Characters.Shcherbytsky];
          PoliticPosition politicPosition6 = PoliticPosition.President;
          if (politicPosition3.GetValueOrDefault() == politicPosition6 & politicPosition3.HasValue)
          {
            eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", "events0Desc3"], (object) politicFullName1, (object) surname, (object) politicFullName2, (object) politicFullName3, (object) PoliticUtils.GetPoliticFullName(gameState, Characters.Tikhonov, true));
          }
          else
          {
            politicPosition3 = gameState.politicPositions[Characters.Gromyko];
            PoliticPosition politicPosition7 = PoliticPosition.President;
            if (politicPosition3.GetValueOrDefault() == politicPosition7 & politicPosition3.HasValue)
            {
              eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", "events0Desc4"], (object) politicFullName1, (object) surname, (object) politicFullName2, (object) politicFullName3, (object) PoliticUtils.GetPoliticFullName(gameState, Characters.Gromyko, true));
            }
            else
            {
              politicPosition3 = gameState.politicPositions[Characters.CustomCharacter];
              PoliticPosition politicPosition8 = PoliticPosition.President;
              if (politicPosition3.GetValueOrDefault() == politicPosition8 & politicPosition3.HasValue)
                eventDrawInfo.eventDesc = string.Format(LanguageManager.inst["events", "events0Desc5"], (object) politicFullName1, (object) surname, (object) politicFullName2, (object) politicFullName3);
            }
          }
        }
      }
    }
    CountryUtils.GetRepublicsOfPlayer(gameState);
    this.MarkEventAsDone(gameState, 0);
    eventDrawInfo.image = 0;
    return new UnitOfWork[eventDrawInfo.optionsCount];
  }

  public override string FinishEvent(GameState gameState, int choice)
  {
    this.MarkEventAsDone(gameState, choice);
    Debug.Log((object) "finish");
    return "Кончили событие 0! Охуенный результат!";
  }
}
