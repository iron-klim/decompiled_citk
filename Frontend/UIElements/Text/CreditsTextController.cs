using Backend.Managers;
using Frontend.SceneLoadManagement;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

#nullable disable
namespace Frontend.UIElements.Text;

public class CreditsTextController : MonoBehaviour
{
  [Range(0.001f, 1f)]
  public float animationSpeed = 0.1f;
  private bool startedToScroll;
  public TextMeshProUGUI textMesh;
  private float animationProgress;
  private bool completed;

  public void OnScrollWheel(InputAction.CallbackContext context)
  {
    this.startedToScroll = true;
    if (this.completed)
      return;
    this.animationProgress = Mathf.Clamp(this.animationProgress + context.ReadValue<Vector2>().y * Time.deltaTime, 0.0f, 1.01f);
  }

  private void Start()
  {
    this.textMesh.text = LanguageManager.inst["credits", "text"];
    this.textMesh.ForceMeshUpdate(false, false);
    this.animationProgress = 0.0f;
    this.Update();
  }

  public void OnClick(InputAction.CallbackContext context) => this.TryCancel();

  public void OnSubmit(InputAction.CallbackContext context) => this.TryCancel();

  public void OnCancel(InputAction.CallbackContext context) => this.TryCancel();

  private void TryCancel()
  {
    if (!Frontend.InputManagement.InputManager.inst.CurrentStatus)
      return;
    this.completed = true;
    SceneLoadManager.inst.LoadScene(1, 0.0f, displayAnimation: false);
  }

  private void Update()
  {
    if (GlobalTimeManager.inst.CanRunTime() && !this.startedToScroll)
      this.animationProgress += Time.deltaTime * this.animationSpeed;
    if ((double) this.animationProgress >= 1.0)
    {
      if (this.completed)
        return;
      this.completed = true;
      SceneLoadManager.inst.LoadScene(1, 0.0f, displayAnimation: false);
    }
    else
    {
      float height = this.textMesh.canvas.GetComponent<RectTransform>().rect.height;
      this.textMesh.rectTransform.localPosition = new Vector3(0.0f, Mathf.Lerp(-0.5f * height, this.textMesh.rectTransform.rect.height + 0.5f * height, this.animationProgress), 0.0f);
    }
  }
}
