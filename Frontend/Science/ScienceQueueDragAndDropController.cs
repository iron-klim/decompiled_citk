using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Science;

public class ScienceQueueDragAndDropController : MonoBehaviour
{
  [SerializeField]
  private Canvas canvas;
  [SerializeField]
  private ScieneLocalWindowController scieneLocalWindowController;
  private GameObject draggedDummy;
  private ScienceQueueEntity draggedEntity;
  private int lastGoodNewIndex = -1;
  private Vector2 cursorOffset;

  public void OnClick(int queuePosition)
  {
    this.scieneLocalWindowController.OnQueueEntityClicked(queuePosition);
  }

  private int CalculateClosestIndex(Vector2 cursorPosition)
  {
    Vector2 worldPos = this.CursorToWorldPosition(cursorPosition);
    IOrderedEnumerable<GameObject> source = this.scieneLocalWindowController.scienceQueueObjects.Where<GameObject>((Func<GameObject, bool>) (o => o.activeSelf)).Where<GameObject>((Func<GameObject, bool>) (o => (UnityEngine.Object) o.GetComponent<ScienceQueueEntity>() != (UnityEngine.Object) this.draggedEntity)).Where<GameObject>((Func<GameObject, bool>) (o => (double) o.GetComponent<RectTransform>().position.y > (double) worldPos.y)).OrderBy<GameObject, float>((Func<GameObject, float>) (o => o.GetComponent<RectTransform>().position.y));
    int closestIndex;
    if (source.Any<GameObject>())
    {
      closestIndex = this.scieneLocalWindowController.scienceQueueObjects.IndexOf(source.First<GameObject>());
      if (closestIndex != this.scieneLocalWindowController.scienceQueueObjects.Where<GameObject>((Func<GameObject, bool>) (o => o.activeSelf)).Max<GameObject>((Func<GameObject, int>) (o => o.GetComponent<ScienceQueueEntity>().QueuePosition)) && closestIndex <= this.draggedEntity.QueuePosition)
        ++closestIndex;
    }
    else
      closestIndex = 0;
    return closestIndex;
  }

  private GameObject CreateDraggedDummy(ScienceQueueEntity entity)
  {
    GameObject gameObject = entity.transform.GetChild(0).gameObject;
    GameObject draggedDummy = UnityEngine.Object.Instantiate<GameObject>(gameObject, entity.transform.parent);
    draggedDummy.GetComponent<Image>().raycastTarget = false;
    draggedDummy.GetComponent<RectTransform>().position = gameObject.GetComponent<RectTransform>().position;
    draggedDummy.transform.SetParent(this.canvas.transform);
    draggedDummy.transform.SetAsLastSibling();
    return draggedDummy;
  }

  private void RemoveDraggedDummy()
  {
    if (!((UnityEngine.Object) this.draggedDummy != (UnityEngine.Object) null))
      return;
    UnityEngine.Object.Destroy((UnityEngine.Object) this.draggedDummy);
    this.draggedDummy = (GameObject) null;
  }

  private Vector2 CursorToWorldPosition(Vector2 cursorPosition)
  {
    Vector3 worldPoint;
    return RectTransformUtility.ScreenPointToWorldPointInRectangle(this.canvas.GetComponent<RectTransform>(), cursorPosition, Camera.main, out worldPoint) ? (Vector2) worldPoint : Vector2.zero;
  }

  public void StartDrag(ScienceQueueEntity entity, Vector2 cursorPosition)
  {
    this.draggedDummy = this.CreateDraggedDummy(entity);
    this.lastGoodNewIndex = entity.QueuePosition;
    this.cursorOffset = (Vector2) this.draggedDummy.GetComponent<RectTransform>().position - this.CursorToWorldPosition(cursorPosition);
    this.draggedEntity = entity;
    this.draggedEntity.Hide();
  }

  public void EndDrag(ScienceQueueEntity entity)
  {
    this.RemoveDraggedDummy();
    this.draggedEntity.Show();
    this.scieneLocalWindowController.ChangeQueuePosition(this.draggedEntity.QueuePosition, this.lastGoodNewIndex);
  }

  public void OnDrag(ScienceQueueEntity entity, Vector2 cursorPosition)
  {
    if ((UnityEngine.Object) this.draggedDummy == (UnityEngine.Object) null)
      return;
    this.draggedDummy.GetComponent<RectTransform>().position = (Vector3) (this.CursorToWorldPosition(cursorPosition) + this.cursorOffset);
    this.TestNewIndexAndUpdateEntityPosition(this.CalculateClosestIndex(cursorPosition));
  }

  private void TestNewIndexAndUpdateEntityPosition(int newPossibleIndex)
  {
    if (newPossibleIndex == this.lastGoodNewIndex || !this.scieneLocalWindowController.CanChangeQueuePosition(this.draggedEntity.QueuePosition, newPossibleIndex))
      return;
    this.lastGoodNewIndex = newPossibleIndex;
    this.draggedEntity.transform.SetSiblingIndex(this.lastGoodNewIndex);
  }
}
