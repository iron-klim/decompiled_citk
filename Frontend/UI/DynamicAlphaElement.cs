using UnityEngine;

#nullable disable
namespace Frontend.UI;

[RequireComponent(typeof (CanvasGroup))]
public class DynamicAlphaElement : MonoBehaviour
{
  [SerializeField]
  [Range(0.05f, 2f)]
  private float animationTime = 0.5f;
  [SerializeField]
  private bool needToDisableGameObject;
  private float currentTime;
  private float lastValue;
  private float targetValue;
  private bool isAnimating;

  public void Show() => this.ChangeValue(1f);

  public void Hide() => this.ChangeValue(0.0f);

  private void ChangeValue(float newValue, bool setImmediately = false)
  {
    if ((double) this.targetValue == (double) newValue && this.isAnimating)
      return;
    this.targetValue = newValue;
    this.currentTime = 0.0f;
    this.isAnimating = true;
    this.lastValue = this.GetComponent<CanvasGroup>().alpha;
    if ((double) newValue > 0.0 && this.needToDisableGameObject)
      this.gameObject.SetActive(true);
    if (!setImmediately)
      return;
    this.EndAnimation();
  }

  public void EndAnimation()
  {
    this.isAnimating = false;
    this.GetComponent<CanvasGroup>().alpha = this.targetValue;
    this.lastValue = this.targetValue;
    if (!this.needToDisableGameObject)
      return;
    this.gameObject.SetActive((double) this.targetValue > 0.0);
  }

  private void Update()
  {
    if (!this.isAnimating)
      return;
    this.currentTime += Time.deltaTime;
    if ((double) this.currentTime >= (double) this.animationTime)
      this.EndAnimation();
    else
      this.GetComponent<CanvasGroup>().alpha = Mathf.SmoothStep(this.lastValue, this.targetValue, this.currentTime / this.animationTime);
  }
}
