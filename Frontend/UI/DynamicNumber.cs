using TMPro;
using UnityEngine;

#nullable disable
namespace Frontend.UI;

[RequireComponent(typeof (TextMeshProUGUI))]
public class DynamicNumber : MonoBehaviour
{
  [SerializeField]
  [Range(0.05f, 2f)]
  private float animationTime = 0.5f;
  private float currentTime;
  [SerializeField]
  private int lastValue;
  private int targetValue;
  private bool isAnimating;
  public string displayPattern;

  public void ChangeValue(int newValue, bool setImmediately = false)
  {
    if (newValue == this.targetValue)
      return;
    this.targetValue = newValue;
    this.currentTime = 0.0f;
    this.isAnimating = true;
    if (!setImmediately)
      return;
    this.EndAnimation();
  }

  public void EndAnimation()
  {
    this.isAnimating = false;
    this.lastValue = this.targetValue;
    this.GetComponent<TextMeshProUGUI>().text = string.Format(this.displayPattern, (object) this.targetValue);
  }

  private void Update()
  {
    if (!this.isAnimating)
      return;
    this.currentTime += Time.deltaTime;
    if ((double) this.currentTime >= (double) this.animationTime)
    {
      this.EndAnimation();
    }
    else
    {
      float f = Mathf.SmoothStep((float) this.lastValue, (float) this.targetValue, this.currentTime / this.animationTime);
      this.GetComponent<TextMeshProUGUI>().text = string.Format(this.displayPattern, (object) Mathf.RoundToInt(f));
    }
  }
}
