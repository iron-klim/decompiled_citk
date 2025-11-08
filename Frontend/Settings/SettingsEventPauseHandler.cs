using Backend.Managers;
using TMPro;
using UnityEngine;

#nullable disable
namespace Frontend.Settings;

public class SettingsEventPauseHandler : MonoBehaviour
{
  public TextMeshProUGUI textField;

  private void Start() => this.Repaint();

  private void Repaint()
  {
    this.textField.SetText(LanguageManager.inst["settings", GamedesignSettingsManager.inst.IsPauseAfterEventEnabled() ? "Yes" : "No"]);
  }

  public void ChangeState(int number)
  {
    GamedesignSettingsManager.inst.ChangePauseAfterEvent(!GamedesignSettingsManager.inst.IsPauseAfterEventEnabled());
    this.Repaint();
  }
}
