using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Frontend.UI;

[RequireComponent(typeof (Slider))]
public class SliderColorChanger : MonoBehaviour
{
  [SerializeField]
  private Image targetImage;
  [SerializeField]
  private Color minColor;
  [SerializeField]
  private Color maxColor;

  private void Awake()
  {
    this.GetComponent<Slider>().onValueChanged.AddListener(new UnityAction<float>(this.OnUpdate));
  }

  private void OnUpdate(float f)
  {
    this.targetImage.color = Color.Lerp(this.minColor, this.maxColor, this.GetComponent<Slider>().normalizedValue);
  }
}
