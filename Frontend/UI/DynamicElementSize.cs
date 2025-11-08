using UnityEngine;

#nullable disable
namespace Frontend.UI;

[RequireComponent(typeof (RectTransform))]
public class DynamicElementSize : MonoBehaviour
{
  [SerializeField]
  [Range(0.05f, 2f)]
  private float animationTime = 0.5f;
  private float currentTime;
  private Vector2 lastValue = Vector2.zero;
  private Vector2 targetValue = Vector2.zero;
  private bool isAnimating;
  [SerializeField]
  private bool changeX;
  [SerializeField]
  private bool changeY;
  [SerializeField]
  private Vector2 xInterval = Vector2.zero;
  [SerializeField]
  private Vector2 yInterval = Vector2.zero;

  public void ChangeValue(Vector2 newValue, bool setImmediately = false)
  {
    this.targetValue = newValue;
    this.currentTime = 0.0f;
    this.isAnimating = true;
    this.lastValue = this.GetComponent<RectTransform>().sizeDelta;
    this.lastValue = new Vector2(Mathf.InverseLerp(this.xInterval.x, this.xInterval.y, this.lastValue.x), Mathf.InverseLerp(this.yInterval.x, this.yInterval.y, this.lastValue.y));
    if (!setImmediately)
      return;
    this.EndAnimation();
  }

  public void EndAnimation()
  {
    this.isAnimating = false;
    if (this.changeX)
      this.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Lerp(this.xInterval.x, this.xInterval.y, this.targetValue.x));
    if (!this.changeY)
      return;
    this.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Lerp(this.yInterval.x, this.yInterval.y, this.targetValue.y));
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
      float t = this.currentTime / this.animationTime;
      if (this.changeX)
        this.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Lerp(this.xInterval.x, this.xInterval.y, Mathf.SmoothStep(this.lastValue.x, this.targetValue.x, t)));
      if (!this.changeY)
        return;
      this.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Lerp(this.yInterval.x, this.yInterval.y, Mathf.SmoothStep(this.lastValue.y, this.targetValue.y, t)));
    }
  }
}
