using UnityEngine;

#nullable disable
namespace Frontend.UI;

public class SpriteColorSwitcher : MonoBehaviour
{
  [SerializeField]
  private SpriteRenderer spriteRenderer;
  [SerializeField]
  private Color[] colors;

  public void SwitchColor(int colorNumberInArray)
  {
    this.spriteRenderer.color = this.colors[colorNumberInArray];
  }
}
