using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

#nullable disable
namespace Backend.InputControl;

public class GamePadMouse : MonoBehaviour
{
  public static GamePadMouse inst;
  private bool activated;
  private PlayerInput inputManager;
  [SerializeField]
  private RectTransform cursor;
  private Mouse virtualMouse;
  [SerializeField]
  private float speed = 1f;
  private Vector2 lastDelta = Vector2.zero;

  public void Init(bool status)
  {
    Object.DontDestroyOnLoad((Object) this.gameObject);
    this.activated = status;
    this.gameObject.SetActive(status);
    GamePadMouse.inst = this;
    if (!this.activated)
      return;
    this.inputManager = this.GetComponent<PlayerInput>();
    InputDevice device = UnityEngine.InputSystem.InputSystem.GetDevice("VirtualMouse");
    if (device != null)
      UnityEngine.InputSystem.InputSystem.RemoveDevice(device);
    this.virtualMouse = (Mouse) UnityEngine.InputSystem.InputSystem.AddDevice("VirtualMouse");
    InputState.Change<Vector2>((UnityEngine.InputSystem.InputControl) this.virtualMouse.position, Vector2.zero);
  }

  private void OnDisable()
  {
    if (this.virtualMouse == null || !this.virtualMouse.added)
      return;
    UnityEngine.InputSystem.InputSystem.RemoveDevice((InputDevice) this.virtualMouse);
  }

  public void OnNavigate(Vector2 value)
  {
    if (!this.activated)
      return;
    this.lastDelta = value;
  }

  private void Update()
  {
    if (!this.activated || Mathf.Approximately(0.0f, this.lastDelta.x) && Mathf.Approximately(0.0f, this.lastDelta.y))
      return;
    Vector2 vector2_1 = this.virtualMouse.position.ReadValue();
    Vector2 state1 = this.lastDelta * this.speed * Time.deltaTime;
    Vector2 vector2_2 = vector2_1 + state1;
    vector2_2 = new Vector2(Mathf.Clamp(vector2_2.x, 0.0f, (float) Screen.width), Mathf.Clamp(vector2_2.y, 0.0f, (float) Screen.height));
    Vector2 state2 = vector2_2;
    this.cursor.anchoredPosition = state2;
    InputState.Change<Vector2>((UnityEngine.InputSystem.InputControl) this.virtualMouse.delta, state1);
    InputState.Change<Vector2>((UnityEngine.InputSystem.InputControl) this.virtualMouse.position, state2);
  }
}
