using Frontend.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Frontend.UIElement.Dropdown;

[RequireComponent(typeof (Button))]
public class SimpleDropdown : MonoBehaviour
{
  private GameObject blocker;
  [SerializeField]
  private GameObject dropdownBody;
  [SerializeField]
  private float animationSpeed = 0.2f;
  private SimpleDropdown.DropdownState state;

  private static T GetOrAddComponent<T>(GameObject go) where T : Component
  {
    T orAddComponent = go.GetComponent<T>();
    if (!(bool) (Object) orAddComponent)
      orAddComponent = go.AddComponent<T>();
    return orAddComponent;
  }

  private void Awake()
  {
    Canvas orAddComponent = SimpleDropdown.GetOrAddComponent<Canvas>(this.dropdownBody);
    orAddComponent.overrideSorting = true;
    orAddComponent.sortingOrder = 30000;
    SimpleDropdown.GetOrAddComponent<CanvasGroup>(this.dropdownBody);
    SimpleDropdown.GetOrAddComponent<GraphicRaycaster>(this.dropdownBody);
    SimpleDropdown.GetOrAddComponent<GraphicRaycasterController>(this.dropdownBody);
    this.blocker = this.CreateBlocker(this.GetComponentInParent<Canvas>().rootCanvas);
    this.blocker.SetActive(false);
    this.dropdownBody.SetActive(false);
  }

  private GameObject CreateBlocker(Canvas rootCanvas)
  {
    GameObject blocker = new GameObject("Blocker");
    RectTransform rectTransform = blocker.AddComponent<RectTransform>();
    rectTransform.SetParent(rootCanvas.transform, false);
    rectTransform.anchorMin = (Vector2) Vector3.zero;
    rectTransform.anchorMax = (Vector2) Vector3.one;
    rectTransform.sizeDelta = Vector2.zero;
    Canvas canvas = blocker.AddComponent<Canvas>();
    canvas.overrideSorting = true;
    Canvas component = this.dropdownBody.GetComponent<Canvas>();
    canvas.sortingLayerID = component.sortingLayerID;
    canvas.sortingOrder = component.sortingOrder - 1;
    blocker.AddComponent<GraphicRaycaster>();
    blocker.AddComponent<GraphicRaycasterController>();
    blocker.AddComponent<Image>().color = Color.clear;
    blocker.AddComponent<Button>().onClick.AddListener(new UnityAction(this.Hide));
    return blocker;
  }

  public void Show()
  {
    if (this.state != SimpleDropdown.DropdownState.Hidden)
      return;
    this.state = SimpleDropdown.DropdownState.ShowAnimation;
    this.dropdownBody.SetActive(true);
    this.dropdownBody.GetComponent<CanvasGroup>().alpha = 0.0f;
    this.blocker.SetActive(true);
    this.GetComponent<Button>().interactable = false;
  }

  public void Hide()
  {
    if (this.state != SimpleDropdown.DropdownState.Shown)
      return;
    this.state = SimpleDropdown.DropdownState.HideAnimation;
    this.dropdownBody.GetComponent<CanvasGroup>().alpha = 1f;
  }

  private void Update()
  {
    if (this.state == SimpleDropdown.DropdownState.HideAnimation)
    {
      float num = this.dropdownBody.GetComponent<CanvasGroup>().alpha - Time.deltaTime / this.animationSpeed;
      if ((double) num <= 0.0)
        this.FinalizeHide();
      else
        this.dropdownBody.GetComponent<CanvasGroup>().alpha = num;
    }
    else
    {
      if (this.state != SimpleDropdown.DropdownState.ShowAnimation)
        return;
      float num = this.dropdownBody.GetComponent<CanvasGroup>().alpha + Time.deltaTime / this.animationSpeed;
      if ((double) num >= 1.0)
        this.FinalizeShow();
      else
        this.dropdownBody.GetComponent<CanvasGroup>().alpha = num;
    }
  }

  public void FinalizeHide()
  {
    this.dropdownBody.SetActive(false);
    this.state = SimpleDropdown.DropdownState.Hidden;
    this.blocker.SetActive(false);
    this.GetComponent<Button>().interactable = true;
  }

  public void FinalizeShow()
  {
    this.dropdownBody.GetComponent<CanvasGroup>().alpha = 1f;
    this.state = SimpleDropdown.DropdownState.Shown;
  }

  private enum DropdownState
  {
    Hidden,
    Shown,
    ShowAnimation,
    HideAnimation,
  }
}
