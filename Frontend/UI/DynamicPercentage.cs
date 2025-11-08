using TMPro;
using UnityEngine;

#nullable disable
namespace Frontend.UI;

[RequireComponent(typeof (TextMeshProUGUI))]
public class DynamicPercentage : MonoBehaviour
{
  [SerializeField]
  [Range(0.05f, 2f)]
  private float animationTime = 0.5f;
  private float currentTime;
  [SerializeField]
  private float lastValue;
  private float targetValue;
  private bool isAnimating;
  [SerializeField]
  private string displayPattern;
  [SerializeField]
  private Vector2 interval = new Vector2(0.0f, 100f);

  public void ChangeValue(float newValue, bool setImmediately = false)
  {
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
    this.GetComponent<TextMeshProUGUI>().text = string.Format(this.displayPattern, (object) Mathf.Lerp(this.interval.x, this.interval.y, this.targetValue));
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
      float num = Mathf.Lerp(this.interval.x, this.interval.y, Mathf.SmoothStep(this.lastValue, this.targetValue, this.currentTime / this.animationTime));
      this.GetComponent<TextMeshProUGUI>().text = string.Format(this.displayPattern, (object) num);
    }
  }
}
