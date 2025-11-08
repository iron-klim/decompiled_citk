using Backend.Gamedesign;
using UnityEngine;

#nullable disable
namespace Frontend.Map;

public class BorderController : MonoBehaviour
{
  [SerializeField]
  private MapController controller;
  [SerializeField]
  private Regions region1;
  [SerializeField]
  private Regions region2;
  private SpriteRenderer spriteRenderer;

  public Regions Region1 => this.region1;

  public Regions Region2 => this.region2;

  private void Awake()
  {
    this.spriteRenderer = this.GetComponent<SpriteRenderer>();
    this.controller.RegisterBorder(this);
  }

  public void Repaint(MapBorderType borderType)
  {
    switch (borderType)
    {
      case MapBorderType.None:
        this.spriteRenderer.color = Color.clear;
        break;
      case MapBorderType.Semitransparent:
        this.spriteRenderer.color = Color.black;
        break;
      case MapBorderType.Opaque:
        this.spriteRenderer.color = Color.white;
        break;
    }
  }
}
