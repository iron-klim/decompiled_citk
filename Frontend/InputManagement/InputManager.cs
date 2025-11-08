using Backend.Interfaces;
using Frontend.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Frontend.InputManagement;

public class InputManager : MonoBehaviour, IInitializable
{
  private HashSet<InputProhibitionType> prohibitions = new HashSet<InputProhibitionType>();
  private List<GraphicRaycasterController> controllers = new List<GraphicRaycasterController>();
  public static InputManager inst;

  public bool CurrentStatus => this.prohibitions.Count == 0;

  public void RegisterController(GraphicRaycasterController controller)
  {
    this.controllers.Add(controller);
    controller.SetStatus(this.CurrentStatus);
  }

  public void UnregisterController(GraphicRaycasterController controller)
  {
    if (!this.controllers.Contains(controller))
      return;
    this.controllers.Remove(controller);
  }

  private void SetControllersStatus()
  {
    foreach (GraphicRaycasterController controller in this.controllers)
      controller.SetStatus(this.CurrentStatus);
  }

  public void AddProhibition(InputProhibitionType type)
  {
    this.prohibitions.Add(type);
    this.SetControllersStatus();
  }

  public void RemoveProhibition(InputProhibitionType type)
  {
    this.prohibitions.Remove(type);
    this.SetControllersStatus();
  }

  public bool CanPerformUI => this.prohibitions.Count == 0;

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    InputManager inputManager = this;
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
    InputManager.inst = inputManager;
    Object.DontDestroyOnLoad((Object) inputManager.gameObject);
    inputManager.SetControllersStatus();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }
}
