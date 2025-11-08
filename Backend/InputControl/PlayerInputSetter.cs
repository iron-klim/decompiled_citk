using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

#nullable disable
namespace Backend.InputControl;

[RequireComponent(typeof (PlayerInput))]
public class PlayerInputSetter : MonoBehaviour
{
  private void Start()
  {
    PlayerInput component = this.GetComponent<PlayerInput>();
    (string str, List<InputDevice> inputDeviceList) = InputTypeManager.inst.GetScheme();
    string controlScheme = str;
    InputDevice[] array = inputDeviceList.ToArray();
    component.SwitchCurrentControlScheme(controlScheme, array);
  }

  public void OnNavigate(InputAction.CallbackContext context)
  {
    Vector2 vector2 = context.ReadValue<Vector2>();
    GamePadMouse.inst.OnNavigate(vector2);
  }
}
