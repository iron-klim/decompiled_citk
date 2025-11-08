using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.EventSystem.Events;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Interfaces;
using Backend.Managers;
using Backend.Managers.Steam;
using Backend.OtherUtils;
using Frontend.SceneLoadManagement;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.EventSystem.Utils;

public class EventManager : MonoBehaviour, IInitializable
{
  public static EventManager inst;
  private Dictionary<int, AbstractEvent> events = new Dictionary<int, AbstractEvent>();
  private Dictionary<int, AbstractEvent> crisisEvents = new Dictionary<int, AbstractEvent>();

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    EventManager eventManager = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    EventManager.inst = eventManager;
    eventManager.OrganizeEvents();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void ProccessEventImmediately(
    GameState gameState,
    int Id,
    bool openEventsWindowImmediately,
    bool shouldNotCheckConditionsAfterItsAdded = true)
  {
    gameState.currentEventsIds.Push((Id, shouldNotCheckConditionsAfterItsAdded));
    if (!openEventsWindowImmediately)
      return;
    this.OpenEventWindow();
  }

  public void OpenEventWindow() => SceneLoadManager.inst.LoadScene(11, displayAnimation: false);

  private void OrganizeEvents()
  {
    foreach (Type typesByAttribute in ReflectionUtils.GetTypesByAttributes(typeof (EventAttribute)))
    {
      AbstractEvent instance = Activator.CreateInstance(typesByAttribute) as AbstractEvent;
      if (instance.EventInfo.isCrisis)
        this.crisisEvents.Add(instance.Id, instance);
      else
        this.events.Add(instance.Id, instance);
    }
  }

  public int? GetNewCrisisEvent(GameState gameState)
  {
    int? newCrisisEvent = new int?();
    foreach (KeyValuePair<int, AbstractEvent> crisisEvent in this.crisisEvents)
    {
      AbstractEvent abstractEvent = crisisEvent.Value;
      EventInfo eventInfo = abstractEvent.EventInfo;
      if (eventInfo.countryLimitation.HasValue)
      {
        Countries? countryLimitation = eventInfo.countryLimitation;
        Countries playerCountry = gameState.playerCountry;
        if (!(countryLimitation.GetValueOrDefault() == playerCountry & countryLimitation.HasValue))
          continue;
      }
      if (!abstractEvent.CanBeAddedOnlyManually && abstractEvent.CheckConditions(gameState))
      {
        newCrisisEvent = new int?(crisisEvent.Key);
        break;
      }
    }
    return newCrisisEvent;
  }

  public int? GetNewEvent(GameState gameState)
  {
    byte num = 0;
    int? newEvent = new int?();
    foreach (KeyValuePair<int, AbstractEvent> keyValuePair in this.events)
    {
      if (num != byte.MaxValue)
      {
        AbstractEvent abstractEvent = keyValuePair.Value;
        EventInfo eventInfo = abstractEvent.EventInfo;
        if ((int) eventInfo.priority >= (int) num && eventInfo.startDate <= gameState.date && eventInfo.endDate >= gameState.date)
        {
          if (eventInfo.countryLimitation.HasValue)
          {
            Countries? countryLimitation = eventInfo.countryLimitation;
            Countries playerCountry = gameState.playerCountry;
            if (!(countryLimitation.GetValueOrDefault() == playerCountry & countryLimitation.HasValue))
              continue;
          }
          if (!abstractEvent.CanBeAddedOnlyManually && abstractEvent.CheckConditions(gameState))
          {
            num = eventInfo.priority;
            newEvent = new int?(keyValuePair.Key);
          }
        }
      }
      else
        break;
    }
    return newEvent;
  }

  public (EventType, UnitOfWork[]) StartEvent(
    int Id,
    GameState gameState,
    EventDrawInfo eventDrawInfo)
  {
    AbstractEvent abstractEvent = this.crisisEvents.ContainsKey(Id) ? this.crisisEvents[Id] : this.events[Id];
    return (abstractEvent.EventInfo.eventType, abstractEvent.StartEvent(gameState, eventDrawInfo));
  }

  public string FinishEvent(int Id, GameState gameState, int choice)
  {
    string str = (this.crisisEvents.ContainsKey(Id) ? this.crisisEvents[Id] : this.events[Id]).FinishEvent(gameState, choice);
    AchievmentsManager.inst.TickGameAchievements(gameState, GameStateManager.inst.GameScenario, GameStateManager.inst.GameRules);
    return str;
  }

  public bool CheckEventConditions(int Id, GameState gameState)
  {
    return (this.crisisEvents.ContainsKey(Id) ? this.crisisEvents[Id] : this.events[Id]).CheckConditions(gameState);
  }
}
