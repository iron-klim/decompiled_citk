using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Frontend.WarsScene;

public class WarRegionEntity : MonoBehaviour
{
  [SerializeField]
  private Vector2 mapSize = Vector2.one;
  private Vector2 xConstraints;
  private Vector2 yConstraints;
  private Vector2 startMousePos;
  private Vector2 startCameraPos;
  [SerializeField]
  private Vector2 cameraSizeConstraints;
  public WarSectorEntity[] sectors;
  public WarsSceneController controller;
  public List<SupplyLineController> supplyLines;

  private void SetCameraSize()
  {
    Camera.main.orthographicSize = Mathf.Min(this.mapSize.x * 0.5f / Camera.main.aspect, this.mapSize.y * 0.5f);
  }

  private void RecalculateConstraints()
  {
    Vector2 vector2 = new Vector2(Camera.main.orthographicSize * Camera.main.aspect, Camera.main.orthographicSize) * 2f;
    this.xConstraints = new Vector2((float) -((double) this.mapSize.x - (double) vector2.x), this.mapSize.x - vector2.x) * 0.5f;
    this.yConstraints = new Vector2((float) -((double) this.mapSize.y - (double) vector2.y), this.mapSize.y - vector2.y) * 0.5f;
  }

  private void Awake()
  {
    this.SetCameraSize();
    this.SetPosition(Vector2.zero);
  }

  private Vector3 CalcConstrainedPos(Vector3 resultPos)
  {
    return new Vector3(Mathf.Clamp(resultPos.x, this.xConstraints.x, this.xConstraints.y), Mathf.Clamp(resultPos.y, this.yConstraints.x, this.yConstraints.y), -10f);
  }

  private void SetPosition(Vector2 newPos)
  {
    this.RecalculateConstraints();
    Camera.main.transform.position = this.CalcConstrainedPos((Vector3) newPos);
  }

  public void OnBeginDrag(BaseEventData eventData)
  {
    this.startCameraPos = (Vector2) Camera.main.transform.position;
    this.startMousePos = ((PointerEventData) eventData).position;
  }

  public void OnDrag(BaseEventData eventData)
  {
    this.SetPosition(this.startCameraPos + (Vector2) (Camera.main.ScreenToWorldPoint((Vector3) this.startMousePos) - Camera.main.ScreenToWorldPoint((Vector3) ((PointerEventData) eventData).position)));
  }

  public void OnEndDrag(BaseEventData eventData)
  {
  }

  public void OnSectorPress(int number) => this.controller.OnSectorPress(new int?(number));

  public void Repaint(
    GameState gameState,
    Wars war,
    WarInfo warInfo,
    int? selectedSector,
    WarPhysicalRegionInfo.RegionType[] sectorsTypes)
  {
    for (int sector1 = 0; sector1 < this.sectors.Length; ++sector1)
    {
      (string title, string description) sectorDescription = WarsUtils.GetSectorDescription(gameState, war, sector1, sectorsTypes[sector1]);
      WarSectorEntity sector2 = this.sectors[sector1];
      double control = (double) warInfo.sectors[sector1].Control / 100.0;
      int? nullable = selectedSector;
      int num1 = sector1;
      int num2 = nullable.GetValueOrDefault() == num1 & nullable.HasValue ? 1 : 0;
      int num3 = warInfo.sectors[sector1].wasDestroyed ? 0 : (sectorsTypes[sector1] == WarPhysicalRegionInfo.RegionType.AgriculturalCenter ? 1 : 0);
      int num4 = warInfo.sectors[sector1].wasDestroyed ? 0 : (sectorsTypes[sector1] == WarPhysicalRegionInfo.RegionType.IndustrialCenter ? 1 : 0);
      string description = sectorDescription.description;
      string title = sectorDescription.title;
      sector2.Repaint((float) control, num2 != 0, num3 != 0, num4 != 0, description, title);
    }
    this.RepaintSupplyLines(warInfo, gameState, war);
  }

  private void RepaintSupplyLines(WarInfo warInfo, GameState gameState, Wars war)
  {
    foreach (SupplyLineController supplyLine in this.supplyLines)
      supplyLine.Repaint(warInfo, gameState, war);
  }
}
