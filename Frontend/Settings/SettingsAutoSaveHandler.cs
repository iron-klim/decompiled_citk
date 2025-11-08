using Backend.Managers;
using TMPro;
using UnityEngine;

#nullable disable
namespace Frontend.Settings;

public class SettingsAutoSaveHandler : MonoBehaviour
{
  public TextMeshProUGUI textField;

  private void Start() => this.Repaint();

  private void Repaint()
  {
    this.textField.SetText(LanguageManager.inst["autosavetype", $"autosavetype{(int) AutoSaveManager.inst.tempAutosave}"]);
  }

  public void ChangeAutoSave(int number)
  {
    if (number == 0)
    {
      int newType = (int) (AutoSaveManager.inst.tempAutosave - 1);
      if (newType <= -1)
        newType = 3;
      AutoSaveManager.inst.SetAutoSaveType((AutoSaveType) newType);
    }
    else
    {
      int newType = (int) (AutoSaveManager.inst.tempAutosave + 1);
      if (newType >= 4)
        newType = 0;
      AutoSaveManager.inst.SetAutoSaveType((AutoSaveType) newType);
    }
    this.Repaint();
  }
}
