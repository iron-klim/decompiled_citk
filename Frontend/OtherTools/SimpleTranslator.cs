using Backend.Managers;
using TMPro;
using UnityEngine;

#nullable disable
namespace Frontend.OtherTools;

public class SimpleTranslator : MonoBehaviour
{
  public string category = "";
  public string text = "";
  public TextMeshProUGUI textField;

  private void Start() => this.textField.text = LanguageManager.inst[this.category, this.text];
}
