using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Frontend.UI;

public class ElementsHorizontalSelect : MonoBehaviour
{
  [SerializeField]
  private UnityEvent<int> onChanged;
  [SerializeField]
  private List<RectTransform> objectsToSelect = new List<RectTransform>();
  [SerializeField]
  private float animationTime = 1f;
  [SerializeField]
  private int selected;
  private int previouslySelected;
  private float animationTimeProgress;
  private bool isAnimated;
  private bool isLeftAnimation;

  private void OnEnable()
  {
    this.objectsToSelect.Clear();
    for (int index = 0; index < this.transform.childCount; ++index)
      this.objectsToSelect.Add(this.transform.GetChild(index).GetComponent<RectTransform>());
    this.Repaint();
  }

  public int GetSelected() => this.selected;

  private void Repaint()
  {
    for (int index = 0; index < this.objectsToSelect.Count; ++index)
      this.objectsToSelect[index].gameObject.SetActive(index == this.selected || index == this.previouslySelected && this.isAnimated);
    if (this.isAnimated)
    {
      float x = this.objectsToSelect[this.previouslySelected].rect.size.x;
      float t = Mathf.Clamp01(this.animationTimeProgress / this.animationTime);
      if (this.isLeftAnimation)
      {
        this.objectsToSelect[this.selected].localPosition = new Vector3(Mathf.Lerp(-x, 0.0f, t), this.objectsToSelect[this.selected].localPosition.y, this.objectsToSelect[this.selected].localPosition.z);
        this.objectsToSelect[this.previouslySelected].localPosition = new Vector3(Mathf.Lerp(0.0f, x, t), this.objectsToSelect[this.selected].localPosition.y, this.objectsToSelect[this.selected].localPosition.z);
      }
      else
      {
        this.objectsToSelect[this.selected].localPosition = new Vector3(Mathf.Lerp(x, 0.0f, t), this.objectsToSelect[this.selected].localPosition.y, this.objectsToSelect[this.selected].localPosition.z);
        this.objectsToSelect[this.previouslySelected].localPosition = new Vector3(Mathf.Lerp(0.0f, -x, t), this.objectsToSelect[this.selected].localPosition.y, this.objectsToSelect[this.selected].localPosition.z);
      }
    }
    else
      this.objectsToSelect[this.selected].localPosition = new Vector3(0.0f, this.objectsToSelect[this.selected].localPosition.y, this.objectsToSelect[this.selected].localPosition.z);
  }

  public void SetK(float position)
  {
  }

  public void Next()
  {
    if (this.isAnimated)
      return;
    this.previouslySelected = this.selected;
    ++this.selected;
    if (this.selected >= this.objectsToSelect.Count)
      this.selected = 0;
    this.isAnimated = true;
    this.animationTimeProgress = 0.0f;
    this.isLeftAnimation = false;
    this.Repaint();
    this.onChanged.Invoke(this.selected);
  }

  public void Prev()
  {
    if (this.isAnimated)
      return;
    this.previouslySelected = this.selected;
    --this.selected;
    if (this.selected < 0)
      this.selected = this.objectsToSelect.Count - 1;
    this.isAnimated = true;
    this.animationTimeProgress = 0.0f;
    this.isLeftAnimation = true;
    this.Repaint();
    this.onChanged.Invoke(this.selected);
  }

  private void Update()
  {
    if (!this.isAnimated)
      return;
    this.animationTimeProgress += Time.deltaTime;
    if ((double) this.animationTimeProgress >= (double) this.animationTime)
      this.isAnimated = false;
    this.Repaint();
  }
}
