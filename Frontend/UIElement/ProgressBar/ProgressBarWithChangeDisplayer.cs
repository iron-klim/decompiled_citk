using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.UIElement.ProgressBar;

public class ProgressBarWithChangeDisplayer : MonoBehaviour
{
  [SerializeField]
  private Slider slider;
  [SerializeField]
  private RectTransform redField;
  [SerializeField]
  private RectTransform greenField;

  public void SetValue(float a, float lastChange, bool invertColors = false)
  {
    if (invertColors)
    {
      this.redField.GetComponent<Image>().color = Color.green;
      this.greenField.GetComponent<Image>().color = Color.red;
    }
    else
    {
      this.redField.GetComponent<Image>().color = Color.red;
      this.greenField.GetComponent<Image>().color = Color.green;
    }
    if ((double) lastChange == 0.0)
    {
      this.redField.gameObject.SetActive(false);
      this.greenField.gameObject.SetActive(false);
      this.slider.normalizedValue = a;
    }
    else if ((double) lastChange > 0.0)
    {
      this.redField.gameObject.SetActive(false);
      this.greenField.gameObject.SetActive(true);
      this.slider.normalizedValue = a;
      this.greenField.anchorMin = new Vector2((float) (1.0 - (double) lastChange / (double) a), 0.0f);
    }
    else
    {
      if ((double) lastChange >= 0.0)
        return;
      this.redField.gameObject.SetActive(true);
      this.greenField.gameObject.SetActive(false);
      this.slider.normalizedValue = a - lastChange;
      this.redField.anchorMin = new Vector2((float) (1.0 - -(double) lastChange / ((double) a - (double) lastChange)), 0.0f);
    }
  }
}
