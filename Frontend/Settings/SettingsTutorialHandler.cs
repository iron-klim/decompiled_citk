using Backend.Managers;
using TMPro;
using UnityEngine;

#nullable disable
namespace Frontend.Settings;

public class SettingsTutorialHandler : MonoBehaviour
{
  public TextMeshProUGUI textField;

  private void Start() => this.Repaint();

  private void Repaint()
  {
    this.textField.SetText(LanguageManager.inst["settings", GamedesignSettingsManager.inst.IsTutorialEnabled() ? "Yes" : "No"]);
  }

  public void ChangeState(int number)
  {
    GamedesignSettingsManager.inst.ChangeTutorialEnabled(!GamedesignSettingsManager.inst.IsTutorialEnabled());
    this.Repaint();
  }
}
