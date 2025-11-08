using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.UI;

public class ImageFiller : MonoBehaviour
{
  public Slider slider;
  public Image image;

  public void OnChange() => this.image.fillAmount = this.slider.normalizedValue;
}
