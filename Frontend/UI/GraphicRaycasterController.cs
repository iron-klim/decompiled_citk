using Frontend.InputManagement;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Frontend.UI;

[RequireComponent(typeof (BaseRaycaster))]
public class GraphicRaycasterController : MonoBehaviour
{
  private BaseRaycaster raycaster;

  public void SetStatus(bool status) => this.raycaster.enabled = status;

  private void OnEnable()
  {
    this.raycaster = this.GetComponent<BaseRaycaster>();
    InputManager.inst.RegisterController(this);
  }

  private void OnDisable() => InputManager.inst.UnregisterController(this);
}
