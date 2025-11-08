using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Interfaces;
using System;
using System.Collections;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Managers;

public class AutoSaveManager : MonoBehaviour, IInitializable
{
  public AutoSaveType tempAutosave;
  public AutoSaveType autosave;
  public static AutoSaveManager inst;

  IEnumerator IInitializable.Initialize()
  {
    AutoSaveManager autoSaveManager = this;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) autoSaveManager.gameObject);
    AutoSaveManager.inst = autoSaveManager;
    autoSaveManager.tempAutosave = autoSaveManager.autosave = AutoSaveType.None;
    if (PlayerPrefs.HasKey("AutoSave"))
      autoSaveManager.tempAutosave = autoSaveManager.autosave = (AutoSaveType) PlayerPrefs.GetInt("AutoSave");
    else
      autoSaveManager.Switch(autoSaveManager.tempAutosave);
    yield return (object) null;
  }

  public void HandleAutoSave(GameState gameState)
  {
    bool flag = false;
    switch (this.autosave)
    {
      case AutoSaveType.Month:
        flag = gameState.date.Day == 1;
        break;
      case AutoSaveType.HalfYear:
        flag = gameState.date.Day == 1 && (gameState.date.Month == 1 || gameState.date.Month == 7);
        break;
      case AutoSaveType.Year:
        flag = gameState.date.Day == 1 && gameState.date.Month == 1;
        break;
    }
    if (!flag)
      return;
    string currentName = $"Autosave {PoliticUtils.GetPoliticFullName(gameState, gameState.gameCharacter)} {gameState.date.ToString("dd.MM.yyyy")}";
    if (gameState.lastHeroMode)
      currentName = $"{currentName} {gameState.guid.ToString()}";
    if (SaveLoadManager.inst.Saves.Any<SaveLoadManager.SaveMeta>((Func<SaveLoadManager.SaveMeta, bool>) (save => save.name == currentName)))
    {
      SaveLoadManager.SaveMeta saveMeta = SaveLoadManager.inst.Saves.First<SaveLoadManager.SaveMeta>((Func<SaveLoadManager.SaveMeta, bool>) (save => save.name == currentName));
      SaveLoadManager.inst.Delete(saveMeta.guid);
    }
    if (gameState.lastHeroMode && SaveLoadManager.inst.SavesGuids.Contains<Guid>(gameState.guid))
      SaveLoadManager.inst.Delete(gameState.guid);
    SaveLoadManager.inst.Save(gameState, currentName);
  }

  public void SetAutoSaveType(AutoSaveType newType) => this.tempAutosave = newType;

  public void ApplyNewAutoSaveType()
  {
    if (this.autosave == this.tempAutosave)
      return;
    this.autosave = this.tempAutosave;
    this.Switch(this.autosave);
  }

  public void GoBackToPrevSaveType() => this.tempAutosave = this.autosave;

  private void Switch(AutoSaveType autoSaveToWrite)
  {
    PlayerPrefs.SetInt("AutoSave", (int) autoSaveToWrite);
  }
}
