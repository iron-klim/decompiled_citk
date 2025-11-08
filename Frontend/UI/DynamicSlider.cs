using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.UI;

[RequireComponent(typeof (Slider))]
public class DynamicSlider : MonoBehaviour
{
  [SerializeField]
  [Range(0.05f, 2f)]
  private float animationTime = 0.5f;
  private float currentTime;
  private float lastValue;
  private float targetValue;
  private bool isAnimating;

  public float value
  {
    set => this.ChangeValue(value);
  }

  public void ChangeValue(float newValue, bool setImmediately = false)
  {
    if ((double) newValue == (double) this.GetComponent<Slider>().value)
      return;
    this.targetValue = newValue;
    this.currentTime = 0.0f;
    this.isAnimating = true;
    this.lastValue = this.GetComponent<Slider>().value;
    if (!setImmediately)
      return;
    this.EndAnimation();
  }

  public void EndAnimation()
  {
    this.isAnimating = false;
    this.GetComponent<Slider>().value = this.lastValue = this.targetValue;
  }

  private void Update()
  {
    if (!this.isAnimating)
      return;
    this.currentTime += Time.deltaTime;
    if ((double) this.currentTime >= (double) this.animationTime)
      this.EndAnimation();
    else
      this.GetComponent<Slider>().value = Mathf.SmoothStep(this.lastValue, this.targetValue, this.currentTime / this.animationTime);
  }
}
