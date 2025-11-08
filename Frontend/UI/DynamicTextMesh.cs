using TMPro;
using UnityEngine;

#nullable disable
namespace Frontend.UI;

public class DynamicTextMesh : MonoBehaviour
{
  [SerializeField]
  [Range(0.05f, 2f)]
  private float animationTime = 0.5f;
  [SerializeField]
  private TextMeshProUGUI primaryTextMesh;
  [SerializeField]
  private TextMeshProUGUI secondaryTextMesh;
  private float currentTime;
  private bool isAnimating;

  public string text
  {
    set => this.ChangeValue(value);
  }

  public void ChangeValue(string newValue, bool setImmediately = false)
  {
    if (newValue == this.primaryTextMesh.text)
      return;
    this.currentTime = 0.0f;
    this.isAnimating = true;
    this.secondaryTextMesh.gameObject.SetActive(true);
    this.primaryTextMesh.alpha = 0.0f;
    this.secondaryTextMesh.alpha = 1f;
    this.secondaryTextMesh.text = this.primaryTextMesh.text;
    this.primaryTextMesh.text = newValue;
    if (!setImmediately)
      return;
    this.EndAnimation();
  }

  public void EndAnimation()
  {
    this.isAnimating = false;
    this.secondaryTextMesh.gameObject.SetActive(false);
    this.primaryTextMesh.alpha = 1f;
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
      this.primaryTextMesh.alpha = this.currentTime / this.animationTime;
      this.secondaryTextMesh.alpha = (float) (1.0 - (double) this.currentTime / (double) this.animationTime);
    }
  }
}
