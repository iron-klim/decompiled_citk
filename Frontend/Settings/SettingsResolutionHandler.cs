using Backend.Managers;
using TMPro;
using UnityEngine;

#nullable disable
namespace Frontend.Settings;

public class SettingsResolutionHandler : MonoBehaviour
{
  [SerializeField]
  private TextMeshProUGUI textFieldResolution;
  [SerializeField]
  private TextMeshProUGUI textFieldMapSetting;
  [SerializeField]
  private TextMeshProUGUI textFieldGrayscaleSetting;
  [SerializeField]
  private TextMeshProUGUI textFieldEventFontSize;
  [SerializeField]
  private TextMeshProUGUI textFieldWindowedMode;

  private void Start() => this.Repaint();

  private string ResolutionToString(Resolution resolution)
  {
    return $"{resolution.width}x{resolution.height} @ {resolution.refreshRateRatio.value:F0} Hz";
  }

  private void Repaint()
  {
    this.textFieldResolution.SetText(this.ResolutionToString(ResolutionManager.inst.resolutions[ResolutionManager.inst.CurrentResolution]));
    this.textFieldMapSetting.SetText(LanguageManager.inst["map_settings_type", $"setting{(int) ResolutionManager.inst.CurrentMapSetting}"]);
    this.textFieldGrayscaleSetting.SetText(LanguageManager.inst["settings", ResolutionManager.inst.CurrentGrayscaleSetting.ToString()]);
    this.textFieldEventFontSize.SetText(ResolutionManager.inst.CurrentEventFontSize.ToString());
    this.textFieldWindowedMode.SetText(LanguageManager.inst["settings", ResolutionManager.inst.CurrentFullScreenMode ? "fullscreen" : "window"]);
  }

  public void ChangeWindowedMode()
  {
    ResolutionManager.inst.ChangeWindowMode(!ResolutionManager.inst.CurrentFullScreenMode);
    this.Repaint();
  }

  public void ChangeMapSetting(int number)
  {
    if (number == 1)
    {
      int mapSetting = (int) (ResolutionManager.inst.CurrentMapSetting - 1);
      if (mapSetting < 0)
        mapSetting = 4;
      ResolutionManager.inst.ChangeMapSetting((ResolutionManager.PoliticalMapSetting) mapSetting);
    }
    else
    {
      int mapSetting = (int) (ResolutionManager.inst.CurrentMapSetting + 1);
      if (mapSetting > 4)
        mapSetting = 0;
      ResolutionManager.inst.ChangeMapSetting((ResolutionManager.PoliticalMapSetting) mapSetting);
    }
    this.Repaint();
  }

  public void ChangeGrayScaleSetting()
  {
    ResolutionManager.inst.ChangeGrayscaleSetting(ResolutionManager.inst.CurrentGrayscaleSetting == ResolutionManager.MapGrayscale.Yes ? ResolutionManager.MapGrayscale.No : ResolutionManager.MapGrayscale.Yes);
    this.Repaint();
  }

  public void ChangeResolution(int number)
  {
    if (number == 0)
    {
      int newResolution = ResolutionManager.inst.CurrentResolution - 1;
      if (newResolution <= -1)
        newResolution = ResolutionManager.inst.resolutions.Length - 1;
      ResolutionManager.inst.ChangeResolution(newResolution);
    }
    else
    {
      int newResolution = ResolutionManager.inst.CurrentResolution + 1;
      if (newResolution >= ResolutionManager.inst.resolutions.Length)
        newResolution = 0;
      ResolutionManager.inst.ChangeResolution(newResolution);
    }
    this.Repaint();
  }

  public void ChangeEventFontSize(int change)
  {
    ResolutionManager.inst.ChangeEventFontSize(Mathf.Clamp(ResolutionManager.inst.CurrentEventFontSize + change, 20, 50));
    this.Repaint();
  }
}
