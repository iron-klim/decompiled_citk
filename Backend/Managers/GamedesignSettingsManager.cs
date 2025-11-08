using Backend.Interfaces;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Backend.Managers;

public class GamedesignSettingsManager : MonoBehaviour, IInitializable
{
  public static GamedesignSettingsManager inst;
  private bool enableEventPauseTemp;
  private bool enableEventPauseCurrent;
  private bool enableTutorialTemp;
  private bool enableTutorialCurrent;

  IEnumerator IInitializable.Initialize()
  {
    GamedesignSettingsManager gamedesignSettingsManager = this;
    Object.DontDestroyOnLoad((Object) gamedesignSettingsManager.gameObject);
    GamedesignSettingsManager.inst = gamedesignSettingsManager;
    if (!PlayerPrefs.HasKey("event_pause"))
    {
      PlayerPrefs.SetInt("event_pause", 0);
      gamedesignSettingsManager.enableEventPauseTemp = gamedesignSettingsManager.enableEventPauseCurrent = false;
    }
    else
      gamedesignSettingsManager.enableEventPauseTemp = gamedesignSettingsManager.enableEventPauseCurrent = PlayerPrefs.GetInt("event_pause") != 0;
    if (!PlayerPrefs.HasKey("tutorial"))
    {
      PlayerPrefs.SetInt("tutorial", 1);
      gamedesignSettingsManager.enableTutorialTemp = gamedesignSettingsManager.enableTutorialCurrent = true;
    }
    else
      gamedesignSettingsManager.enableTutorialTemp = gamedesignSettingsManager.enableTutorialCurrent = PlayerPrefs.GetInt("tutorial") != 0;
    yield return (object) null;
  }

  public bool IsTutorialEnabled() => this.enableTutorialTemp;

  public void ChangeTutorialEnabled(bool value) => this.enableTutorialTemp = value;

  public bool IsPauseAfterEventEnabled() => this.enableEventPauseTemp;

  public void ChangePauseAfterEvent(bool value) => this.enableEventPauseTemp = value;

  public void ApplySettings()
  {
    this.enableEventPauseCurrent = this.enableEventPauseTemp;
    PlayerPrefs.SetInt("event_pause", this.enableEventPauseCurrent ? 1 : 0);
    this.enableTutorialCurrent = this.enableTutorialTemp;
    PlayerPrefs.SetInt("tutorial", this.enableTutorialCurrent ? 1 : 0);
  }

  public void GoBackToPrevSettings()
  {
    this.enableEventPauseTemp = this.enableEventPauseCurrent;
    this.enableTutorialTemp = this.enableTutorialCurrent;
  }
}
