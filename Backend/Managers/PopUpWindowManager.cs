using Backend.Interfaces;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

#nullable disable
namespace Backend.Managers;

public class PopUpWindowManager : MonoBehaviour, IInitializable
{
  [SerializeField]
  private RectTransform canvas;
  [SerializeField]
  private RectTransform mainWindow;
  [SerializeField]
  private RectTransform mainWindowImage;
  [SerializeField]
  private RectTransform alterWindowImage;
  [SerializeField]
  private TextMeshProUGUI mainText;
  [SerializeField]
  private TextMeshProUGUI mainHeader;
  [SerializeField]
  private TextMeshProUGUI alterText;
  [SerializeField]
  private CanvasGroup group;
  private float time;
  [Range(0.1f, 1f)]
  [SerializeField]
  private float animationTime = 0.5f;
  [SerializeField]
  private float mainWindowMargin = 0.5f;
  [SerializeField]
  private float altWindowMargin = -2f;
  private PopUpWindowManager.PopUpWindowState state = PopUpWindowManager.PopUpWindowState.Hidden;
  private bool hasTitle;
  private MonoBehaviour owner;
  private Vector2 lastPos = Vector2.zero;
  public static PopUpWindowManager inst;
  private bool isGluedToCursor;
  private bool isRightSided;
  private RectTransform currentImageRect;
  private float margin;

  public MonoBehaviour Owner => this.owner;

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    PopUpWindowManager popUpWindowManager = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    PopUpWindowManager.inst = popUpWindowManager;
    Object.DontDestroyOnLoad((Object) popUpWindowManager.gameObject);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void Show(
    string text,
    string title,
    MonoBehaviour caller,
    Vector3? worldPos = null,
    bool rightSided = true,
    bool isGluedToCursor = false)
  {
    if (string.IsNullOrEmpty(text))
    {
      if (this.state != PopUpWindowManager.PopUpWindowState.Hidden)
      {
        this.state = PopUpWindowManager.PopUpWindowState.AnimationHiding;
        this.time = this.animationTime;
      }
      this.owner = caller;
    }
    else
    {
      this.hasTitle = !string.IsNullOrEmpty(title);
      this.mainHeader.text = title;
      TextMeshProUGUI textMeshProUgui = this.hasTitle ? this.mainText : this.alterText;
      textMeshProUgui.text = text;
      float num = this.hasTitle ? Mathf.Max(textMeshProUgui.preferredWidth, this.mainHeader.preferredWidth) : textMeshProUgui.preferredWidth;
      if (this.hasTitle)
      {
        this.currentImageRect = this.mainWindowImage;
        this.mainWindowImage.gameObject.SetActive(true);
        this.alterWindowImage.gameObject.SetActive(false);
        this.mainWindowImage.pivot = new Vector2(rightSided ? 0.0f : 1f, 1f);
        this.mainWindowImage.anchoredPosition = Vector2.zero;
        this.margin = this.mainWindowMargin;
      }
      else
      {
        this.currentImageRect = this.alterWindowImage;
        this.mainWindowImage.gameObject.SetActive(false);
        this.alterWindowImage.gameObject.SetActive(true);
        this.alterWindowImage.pivot = new Vector2(rightSided ? 0.0f : 1f, 1f);
        this.alterWindowImage.anchoredPosition = new Vector2((float) (50 * (rightSided ? -1 : 1)), 50f);
        this.margin = this.altWindowMargin;
      }
      this.currentImageRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (double) num < 600.0 ? num + 100f : 700f);
      textMeshProUgui.ForceMeshUpdate(false, false);
      LayoutRebuilder.ForceRebuildLayoutImmediate(this.currentImageRect);
      this.currentImageRect.GetComponent<VerticalLayoutGroup>().CalculateLayoutInputVertical();
      LayoutRebuilder.ForceRebuildLayoutImmediate(this.currentImageRect);
      this.lastPos = !worldPos.HasValue || isGluedToCursor ? ((Object) this.owner == (Object) caller ? this.lastPos : (Vector2) Camera.main.ScreenToViewportPoint((Vector3) Pointer.current.position.ReadValue())) : (Vector2) Camera.main.WorldToViewportPoint(worldPos.Value);
      this.isRightSided = rightSided;
      this.SetWindowPosition();
      if ((Object) this.owner != (Object) caller || this.state == PopUpWindowManager.PopUpWindowState.Hidden)
      {
        this.group.alpha = 0.0f;
        this.time = this.animationTime;
        this.state = PopUpWindowManager.PopUpWindowState.AnimationShowing;
        this.owner = caller;
      }
      else
      {
        this.group.alpha = 1f;
        this.state = PopUpWindowManager.PopUpWindowState.Showed;
      }
      this.isGluedToCursor = isGluedToCursor;
    }
  }

  public void Hide(MonoBehaviour caller)
  {
    if (this.state == PopUpWindowManager.PopUpWindowState.Hidden || !((Object) caller == (Object) this.owner))
      return;
    this.owner = (MonoBehaviour) null;
    this.state = PopUpWindowManager.PopUpWindowState.AnimationHiding;
    this.time = this.animationTime;
  }

  private void SetWindowPosition()
  {
    Vector2 vector2 = this.lastPos * this.canvas.sizeDelta;
    if (this.isRightSided)
      this.mainWindow.anchoredPosition = new Vector2(Mathf.Clamp(vector2.x, this.margin, this.canvas.sizeDelta.x - this.margin - this.currentImageRect.sizeDelta.x), Mathf.Clamp(vector2.y, (float) ((double) this.margin + (double) this.currentImageRect.sizeDelta.y - (this.hasTitle ? 0.0 : 50.0)), this.canvas.sizeDelta.y - this.margin));
    else
      this.mainWindow.anchoredPosition = new Vector2(Mathf.Clamp(vector2.x, this.margin + this.currentImageRect.sizeDelta.x, this.canvas.sizeDelta.x - this.margin), Mathf.Clamp(vector2.y, (float) ((double) this.margin + (double) this.currentImageRect.sizeDelta.y - (this.hasTitle ? 0.0 : 50.0)), this.canvas.sizeDelta.y - this.margin));
  }

  private void Update()
  {
    if (this.isGluedToCursor && this.state != PopUpWindowManager.PopUpWindowState.Hidden)
    {
      this.lastPos = (Vector2) Camera.main.ScreenToViewportPoint((Vector3) Pointer.current.position.ReadValue());
      this.SetWindowPosition();
    }
    if (this.state == PopUpWindowManager.PopUpWindowState.AnimationShowing)
    {
      this.time -= Time.deltaTime;
      if ((double) this.time <= 0.0)
      {
        this.state = PopUpWindowManager.PopUpWindowState.Showed;
        this.group.alpha = 1f;
      }
      else
        this.group.alpha = (float) (1.0 - (double) this.time / (double) this.animationTime);
    }
    else
    {
      if (this.state != PopUpWindowManager.PopUpWindowState.AnimationHiding)
        return;
      this.time -= Time.deltaTime;
      if ((double) this.time <= 0.0)
      {
        this.state = PopUpWindowManager.PopUpWindowState.Hidden;
        this.group.alpha = 0.0f;
      }
      else
        this.group.alpha = this.time / this.animationTime;
    }
  }

  private enum PopUpWindowState
  {
    AnimationShowing,
    AnimationHiding,
    Showed,
    Hidden,
  }
}
