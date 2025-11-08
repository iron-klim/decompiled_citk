using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.UI;

[RequireComponent(typeof (RawImage))]
public class GraphController : MonoBehaviour
{
  private const int shaderPointsArrayLength = 100;
  [SerializeField]
  private Vector2[] points = new Vector2[50];

  private Material GraphMaterial => this.GetComponent<RawImage>().materialForRendering;

  public void Repaint(Vector2[] normalizedPoints, Vector2 size, Color color)
  {
    if (normalizedPoints.Length > 100)
      throw new Exception("Passed array is longer than expected. Shader can't display such a long array of points");
    if (normalizedPoints.Length < 2)
      throw new Exception("Can't display less than two points");
    RectTransform component = this.GetComponent<RectTransform>();
    component.sizeDelta = size;
    float ratioCorrection = size.x / size.y;
    this.GetComponent<RawImage>().uvRect = new Rect(0.0f, 0.0f, ratioCorrection, 1f);
    Transform root = component.root;
    this.points = Enumerable.Repeat<Vector2>(normalizedPoints[0], 100 - normalizedPoints.Length).Concat<Vector2>((IEnumerable<Vector2>) normalizedPoints).Select<Vector2, Vector2>((Func<Vector2, Vector2>) (p => new Vector2(p.x * ratioCorrection, p.y))).ToArray<Vector2>();
    this.GetComponent<RawImage>().color = color;
    this.SendValuedToShader();
  }

  private void SendValuedToShader()
  {
    this.GraphMaterial.SetVectorArray("points", ((IEnumerable<Vector2>) this.points).Select<Vector2, Vector4>((Func<Vector2, Vector4>) (p => new Vector4(p.x, p.y, 0.0f, 0.0f))).ToList<Vector4>());
  }
}
