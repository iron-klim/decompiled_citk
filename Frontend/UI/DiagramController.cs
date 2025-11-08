using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

#nullable disable
namespace Frontend.UI;

[RequireComponent(typeof (Image))]
public class DiagramController : 
  MonoBehaviour,
  IPointerEnterHandler,
  IEventSystemHandler,
  IPointerExitHandler
{
  private const int segmentsCount = 8;
  [SerializeField]
  private bool selectable = true;
  [SerializeField]
  private bool animated = true;
  [SerializeField]
  private float animationTime = 0.1f;
  [SerializeField]
  private Color selectionColor = Color.white;
  private float[] _SegmentsDeg = new float[8];
  private float[] _BordersDeg = new float[8];
  private Color[] _SegmentsColors = new Color[8];
  private Color[] _AnimationColors = new Color[8];
  [SerializeField]
  private Material diagramMaterial;
  [SerializeField]
  private UnityEvent<int, int, float> onBeingAnimated;
  [SerializeField]
  private UnityEvent<int> onSelectedSector;
  private bool isHovering;
  private int prevSegment = -1;
  private int currentSegment = -1;
  private float animationProgress;

  private void Awake() => this.GetComponent<Image>().alphaHitTestMinimumThreshold = 0.4f;

  private void SendValuesToShader(
    float[] _BordersDeg,
    float[] _SegmentsDeg,
    Color[] _SegmentsColors)
  {
    this.diagramMaterial.SetFloatArray(nameof (_BordersDeg), _BordersDeg);
    this.diagramMaterial.SetFloatArray(nameof (_SegmentsDeg), _SegmentsDeg);
    this.diagramMaterial.SetColorArray(nameof (_SegmentsColors), _SegmentsColors);
  }

  public void Repaint(float[] segmentsValues, Color[] colors)
  {
    if (((IEnumerable<float>) segmentsValues).Any<float>((Func<float, bool>) (v => (double) v < 0.0)))
      throw new Exception("Value of the segment can't be negative");
    if ((double) ((IEnumerable<float>) segmentsValues).Sum() <= 0.0)
      throw new Exception("Sum of segments should be positive");
    if (segmentsValues.Length != colors.Length)
      throw new Exception("segmentsValues[] length doesn't match colors[] length");
    if (segmentsValues.Length != 8)
      throw new Exception("segmentsValues[] length doesn't match segmentsCount const");
    this._SegmentsColors = colors;
    float num = ((IEnumerable<float>) segmentsValues).Sum();
    for (int index = 0; index < 8; ++index)
      this._SegmentsDeg[index] = (float) ((double) segmentsValues[index] / (double) num * 360.0 + (index > 0 ? (double) this._SegmentsDeg[index - 1] : 0.0));
    bool flag = ((IEnumerable<float>) segmentsValues).Where<float>((Func<float, bool>) (v => (double) v > 0.0)).Count<float>() >= 2;
    for (int index = 7; index >= 0; --index)
      this._BordersDeg[index] = (double) segmentsValues[index] > 0.0 & flag ? this._SegmentsDeg[index] : -1f;
    this.SendValuesToShader(this._BordersDeg, this._SegmentsDeg, this._SegmentsColors);
  }

  private int GetSegmentFromLocalPosition(Vector2 localPos)
  {
    float f = (double) localPos.x != 0.0 || (double) localPos.y != 0.0 ? Mathf.Atan2(localPos.x, localPos.y) : 0.0f;
    float num = (double) localPos.x <= 0.0 ? (float) (-57.295780181884766 * (double) Mathf.Abs(f) + 360.0) : 57.29578f * f;
    int fromLocalPosition = -1;
    for (int index = 7; index >= 0; --index)
      fromLocalPosition = (double) num <= (double) this._SegmentsDeg[index] ? index : fromLocalPosition;
    return fromLocalPosition;
  }

  private void HandleAnimation(int segment)
  {
    if (!this.animated)
    {
      if (this.currentSegment == segment)
        return;
      this.onSelectedSector.Invoke(segment);
      this.prevSegment = this.currentSegment;
      this.currentSegment = segment;
      for (int index = 0; index < 8; ++index)
        this._AnimationColors[index] = index == this.currentSegment ? this.selectionColor : this._SegmentsColors[index];
      this.SendValuesToShader(this._BordersDeg, this._SegmentsDeg, this._AnimationColors);
    }
    else
    {
      if (this.currentSegment != segment)
      {
        this.onSelectedSector.Invoke(segment);
        this.prevSegment = this.currentSegment;
        this.currentSegment = segment;
        this.animationProgress = 0.0f;
      }
      if ((double) this.animationProgress >= 1.0)
        return;
      this.animationProgress += Time.deltaTime / this.animationTime;
      this.onBeingAnimated.Invoke(this.prevSegment, this.currentSegment, this.animationProgress);
      for (int index = 0; index < 8; ++index)
        this._AnimationColors[index] = index != this.prevSegment ? (index != this.currentSegment ? this._SegmentsColors[index] : Color.Lerp(this._SegmentsColors[index], this.selectionColor, this.animationProgress)) : Color.Lerp(this.selectionColor, this._SegmentsColors[index], this.animationProgress);
      this.SendValuesToShader(this._BordersDeg, this._SegmentsDeg, this._AnimationColors);
    }
  }

  private void Update()
  {
    if (!this.selectable)
      return;
    int segment = -1;
    if (this.isHovering)
      segment = this.GetSegmentFromLocalPosition((Vector2) this.transform.InverseTransformPoint(Camera.main.ScreenToWorldPoint((Vector3) Pointer.current.position.ReadValue())) / this.GetComponent<RectTransform>().sizeDelta);
    this.HandleAnimation(segment);
  }

  void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData) => this.isHovering = true;

  void IPointerExitHandler.OnPointerExit(PointerEventData eventData) => this.isHovering = false;
}
