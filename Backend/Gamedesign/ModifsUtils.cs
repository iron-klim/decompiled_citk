using Backend.Gamedesign.ModifsSystem;
using Backend.Gamedesign.ModifsSystem.Modificators;
using Backend.Gamedesign.ModifsSystem.Utils;
using Backend.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign;

public static class ModifsUtils
{
  public static void TickModifs(GameState gameState)
  {
    foreach (int key in gameState.activeModificators.Where<KeyValuePair<int, ModificatorState>>((Func<KeyValuePair<int, ModificatorState>, bool>) (mod =>
    {
      if (!mod.Value.endingDate.HasValue)
        return false;
      DateTime? endingDate = mod.Value.endingDate;
      DateTime date = gameState.date;
      return endingDate.HasValue && endingDate.GetValueOrDefault() < date;
    })).Select<KeyValuePair<int, ModificatorState>, int>((Func<KeyValuePair<int, ModificatorState>, int>) (mod => mod.Key)).ToList<int>())
      gameState.activeModificators.Remove(key);
    foreach (AbstractModificator modificatorsClass in ModifsManager.inst.GetActiveModificatorsClasses(gameState))
    {
      ModificatorState activeModificator = gameState.activeModificators[modificatorsClass.Id];
      if (modificatorsClass.Type == ModificatorStateType.LeveledPlusProgress)
        ModifsUtils.ChangeModiefLevelProgress(activeModificator);
      modificatorsClass.DoInfluence(gameState, ref activeModificator.level, ref activeModificator.progressToNextLevel);
      if (modificatorsClass.Type == ModificatorStateType.LeveledPlusProgress)
        ModifsUtils.ChangeModiefLevelProgress(activeModificator);
    }
    foreach (AbstractModificator modificatorsClass in ModifsManager.inst.GetActiveModificatorsClasses(gameState))
      modificatorsClass.HandleModifAutomaticDeActivation(gameState);
    foreach (AbstractModificator modificatorsClass in ModifsManager.inst.GetUnActiveModificatorsClasses(gameState))
      modificatorsClass.HandleModifAutomaticActivation(gameState);
    foreach (KeyValuePair<int, DecisionState> keyValuePair in gameState.activeDecisions.Where<KeyValuePair<int, DecisionState>>((Func<KeyValuePair<int, DecisionState>, bool>) (d => d.Value.cooldown.HasValue)))
      ModifsUtils.ChangeDecisionsCooldownProgress(keyValuePair.Key, keyValuePair.Value, gameState);
  }

  public static void UpdateModificatorsStatusChangeDate(GameState gameState)
  {
    foreach (int key in gameState.modificatorsStatusesHistory.Where<KeyValuePair<int, MofidicatorStatusHistory>>((Func<KeyValuePair<int, MofidicatorStatusHistory>, bool>) (m => m.Value.wasActivated && !gameState.activeModificators.ContainsKey(m.Key))).Select<KeyValuePair<int, MofidicatorStatusHistory>, int>((Func<KeyValuePair<int, MofidicatorStatusHistory>, int>) (kvp => kvp.Key)).ToList<int>())
      gameState.modificatorsStatusesHistory[key] = new MofidicatorStatusHistory()
      {
        wasActivated = false,
        lastChangeDate = gameState.date
      };
    foreach (int key in gameState.activeModificators.Keys.Where<int>((Func<int, bool>) (k => !gameState.modificatorsStatusesHistory.ContainsKey(k) || !gameState.modificatorsStatusesHistory[k].wasActivated)).ToList<int>())
      gameState.modificatorsStatusesHistory[key] = new MofidicatorStatusHistory()
      {
        wasActivated = true,
        lastChangeDate = gameState.date
      };
    foreach (KeyValuePair<int, ModificatorState> activeModificator in gameState.activeModificators)
    {
      if (!gameState.modificatorsStatusesHistory[activeModificator.Key].previousLevel.HasValue)
      {
        gameState.modificatorsStatusesHistory[activeModificator.Key].previousLevel = new int?(activeModificator.Value.level);
        gameState.modificatorsStatusesHistory[activeModificator.Key].lastRecordLevel = new int?(activeModificator.Value.level);
        gameState.modificatorsStatusesHistory[activeModificator.Key].lastLevelChangeDate = DateTime.MinValue;
      }
      else
      {
        int? lastRecordLevel = gameState.modificatorsStatusesHistory[activeModificator.Key].lastRecordLevel;
        int level = activeModificator.Value.level;
        if (!(lastRecordLevel.GetValueOrDefault() == level & lastRecordLevel.HasValue))
        {
          gameState.modificatorsStatusesHistory[activeModificator.Key].lastLevelChangeDate = gameState.date;
          gameState.modificatorsStatusesHistory[activeModificator.Key].previousLevel = gameState.modificatorsStatusesHistory[activeModificator.Key].lastRecordLevel;
          gameState.modificatorsStatusesHistory[activeModificator.Key].lastRecordLevel = new int?(activeModificator.Value.level);
        }
      }
    }
    foreach (int key in gameState.modificatorsStatusesHistory.Keys.Where<int>((Func<int, bool>) (k => !gameState.activeModificators.ContainsKey(k))).ToList<int>())
      gameState.modificatorsStatusesHistory.Remove(key);
  }

  public static void ChangeModiefLevelProgress(ModificatorState mod)
  {
    if ((double) mod.progressToNextLevel >= 1.0 && mod.level <= 10)
      mod.level = (int) mod.progressToNextLevel / 100;
    else if (mod.level > 10)
      mod.level = 10;
    mod.progressToNextLevel = Mathf.Clamp(mod.progressToNextLevel, 0.0f, 1000f);
  }

  public static string GetModifiesEndDate(ModificatorState mod)
  {
    if (!mod.endingDate.HasValue)
      return (string) null;
    LanguageManager inst = LanguageManager.inst;
    DateTime dateTime = mod.endingDate.Value;
    string str1 = $"month{dateTime.Month}";
    string str2 = inst["decisions_window", str1] ?? "";
    string str3 = LanguageManager.inst["decisions_window", "mod_active_until"];
    string str4 = str2;
    dateTime = mod.endingDate.Value;
    // ISSUE: variable of a boxed type
    __Boxed<int> year = (ValueType) dateTime.Year;
    return $"<color=orange>{str3}: {str4} {year}</color>";
  }

  public static string GetDecisionEndDate(DecisionState dec)
  {
    if (!dec.cooldown.HasValue)
      return (string) null;
    LanguageManager inst = LanguageManager.inst;
    DateTime dateTime = dec.cooldown.Value;
    string str1 = $"month{dateTime.Month}";
    string str2 = inst["decisions_window", str1] ?? "";
    string str3 = LanguageManager.inst["decisions_window", "add_decision_until2"];
    string str4 = str2;
    dateTime = dec.cooldown.Value;
    // ISSUE: variable of a boxed type
    __Boxed<int> year = (ValueType) dateTime.Year;
    return $"<color=orange>{str3}: {str4} {year}</color>";
  }

  public static string GetEventEndDate(int num)
  {
    EventCompletionState eventCompletionState = GameStateManager.inst.GameState.eventsDone[num];
    DateTime expirationDate = eventCompletionState.expirationDate;
    string str = LanguageManager.inst["decisions_window", $"month{eventCompletionState.expirationDate.Month}"] ?? "";
    return $"<color=orange>{LanguageManager.inst["decisions_window", "add_decision_until2"]}: {str} {eventCompletionState.expirationDate.Year}</color>";
  }

  public static void ChangeDecisionsCooldownProgress(
    int key,
    DecisionState dec,
    GameState gameState)
  {
    if (!dec.cooldown.HasValue)
      return;
    DateTime? cooldown = dec.cooldown;
    DateTime date = gameState.date;
    if ((cooldown.HasValue ? (cooldown.GetValueOrDefault() <= date ? 1 : 0) : 0) == 0)
      return;
    if (gameState.acceptedDecisions.Contains(key))
      gameState.acceptedDecisions.Remove(key);
    dec.cooldown = new DateTime?();
  }
}
