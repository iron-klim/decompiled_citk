using Backend.Managers;
using TMPro;
using UnityEngine;

#nullable disable
namespace Frontend.Settings;

public class SettingsLanguageHandler : MonoBehaviour
{
  public TextMeshProUGUI textField;

  private void Start() => this.Repaint();

  private void Repaint() => this.textField.SetText(LanguageManager.inst.tempLanguage.ToString());

  public void ChangeLanguage(int number)
  {
    LanguageManager.inst.tempLanguage = LanguageManager.inst.tempLanguage == SystemLanguage.Russian ? SystemLanguage.English : SystemLanguage.Russian;
    this.Repaint();
  }
}
