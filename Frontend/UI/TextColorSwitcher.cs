using TMPro;
using UnityEngine;

#nullable disable
namespace Frontend.UI;

public class TextColorSwitcher : MonoBehaviour
{
  [SerializeField]
  private TextMeshProUGUI textMeshPro;
  [SerializeField]
  private Color[] colors;

  public void SwitchColor(int colorNumberInArray)
  {
    this.textMeshPro.color = this.colors[colorNumberInArray];
  }
}
