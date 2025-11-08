using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.UI;

[RequireComponent(typeof (Slider))]
public class ScrollToSliderController : MonoBehaviour
{
  public void ReceiveInput(float scrollDelta)
  {
    this.GetComponent<Slider>().normalizedValue += scrollDelta;
  }
}
