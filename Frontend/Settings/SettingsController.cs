using Backend.Managers;
using Frontend.SceneLoadManagement;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Settings;

public class SettingsController : MonoBehaviour
{
  private SettingsController.SettingsWindow currentWindow;
  public GameObject[] windows;
  public Button[] sectionButtons;

  private void Start() => this.Repaint();

  private void Repaint()
  {
    for (int index = 0; index <= 3; ++index)
    {
      this.windows[index].SetActive((SettingsController.SettingsWindow) index == this.currentWindow);
      this.sectionButtons[index].interactable = (SettingsController.SettingsWindow) index != this.currentWindow;
    }
  }

  public void ApplySettings()
  {
    ResolutionManager.inst.ApplyResolution();
    ResolutionManager.inst.ApplyMapSetting();
    ResolutionManager.inst.ApplyEventFontSize();
    LanguageManager.inst.ApplyNewLanguage();
    NoiseController.inst.ApplyVolume();
    MusicController.inst.ApplyVolume();
    AutoSaveManager.inst.ApplyNewAutoSaveType();
    ModsManager.inst.ApplyNewModsList();
    GamedesignSettingsManager.inst.ApplySettings();
    SceneLoadManager.inst.LoadScene(SceneLoadManager.inst.PreviousScene, 0.0f, displayAnimation: false);
  }

  public void CancelSettings()
  {
    ResolutionManager.inst.GoBackToPrevResolution();
    ResolutionManager.inst.GoBackToPrevMapSetting();
    ResolutionManager.inst.GoBackToPrevEventFontSize();
    LanguageManager.inst.GoBackToPrevLanguage();
    NoiseController.inst.GoBackToPrevVolume();
    MusicController.inst.GoBackToPrevVolume();
    AutoSaveManager.inst.GoBackToPrevSaveType();
    ModsManager.inst.ResetModsList();
    GamedesignSettingsManager.inst.GoBackToPrevSettings();
    SceneLoadManager.inst.LoadScene(SceneLoadManager.inst.PreviousScene, 0.0f, displayAnimation: false);
  }

  public void ChangeWindow(int number)
  {
    this.currentWindow = (SettingsController.SettingsWindow) number;
    this.Repaint();
  }

  private enum SettingsWindow
  {
    Game,
    Screen,
    Sound,
    Mods,
  }
}
