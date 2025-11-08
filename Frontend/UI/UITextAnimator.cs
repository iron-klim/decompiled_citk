using TMPro;
using UnityEngine;

#nullable disable
namespace Frontend.UI;

public class UITextAnimator : MonoBehaviour
{
  [SerializeField]
  private TextMeshProUGUI mainText;
  [SerializeField]
  private TextMeshProUGUI animationCopyText;
  [SerializeField]
  private Color textColor = Color.white;
  private string currentText = "";
  private string prevText = "";
  [SerializeField]
  private float animationTime = 0.25f;
  private float currentAnimationTime;
  private bool isAnimated;

  private void Update()
  {
    if (!this.isAnimated)
      return;
    this.currentAnimationTime += Time.deltaTime;
    if ((double) this.currentAnimationTime >= (double) this.animationTime)
    {
      this.isAnimated = false;
      this.animationCopyText.color = Color.clear;
      this.mainText.color = this.textColor;
    }
    else
    {
      this.animationCopyText.color = new Color(this.textColor.r, this.textColor.g, this.textColor.b, (float) (1.0 - (double) this.currentAnimationTime / (double) this.animationTime));
      this.mainText.color = new Color(this.textColor.r, this.textColor.g, this.textColor.b, this.currentAnimationTime / this.animationTime);
    }
  }

  public void SetTextImmediately(string text)
  {
    this.isAnimated = false;
    this.animationCopyText.color = Color.clear;
    this.mainText.color = this.textColor;
    this.mainText.text = this.currentText = text;
  }

  public void SetText(string text)
  {
    this.isAnimated = true;
    this.currentAnimationTime = 0.0f;
    this.animationCopyText.text = this.prevText = this.currentText;
    this.mainText.text = this.currentText = text;
  }
}
