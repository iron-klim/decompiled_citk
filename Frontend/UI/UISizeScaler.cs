using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Frontend.UI;

[ExecuteAlways]
public class UISizeScaler : UIBehaviour, ILayoutSelfController, ILayoutController
{
  [SerializeField]
  private List<RectTransform> followers = new List<RectTransform>();

  private Vector2 GetParentSize()
  {
    RectTransform parent = this.GetComponent<RectTransform>().parent as RectTransform;
    return (bool) (Object) parent ? parent.rect.size : Vector2.zero;
  }

  private Vector2 GetSelfSize() => this.GetComponent<RectTransform>().rect.size;

  public virtual void SetLayoutHorizontal() => this.UpdateRectTransform();

  public virtual void SetLayoutVertical() => this.UpdateRectTransform();

  protected override void OnRectTransformDimensionsChange() => this.UpdateRectTransform();

  [ContextMenu("RepaintNow")]
  private void UpdateRectTransform()
  {
    float num = Mathf.Min(this.GetParentSize().x / this.GetSelfSize().x, this.GetParentSize().y / this.GetSelfSize().y);
    if ((double) num < 0.0 || float.IsInfinity(num) || float.IsNaN(num))
      return;
    Vector3 vector3 = new Vector3(num, num, 1f);
    this.GetComponent<RectTransform>().localScale = vector3;
    foreach (Transform follower in this.followers)
      follower.localScale = vector3;
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    this.UpdateRectTransform();
  }
}
