using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.UI;

[RequireComponent(typeof (Image))]
public class SpriteSwapper : MonoBehaviour
{
  [SerializeField]
  private Sprite[] sprites;

  public void ChangeSprite(int number) => this.GetComponent<Image>().sprite = this.sprites[number];
}
