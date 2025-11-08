using Frontend.SceneLoadManagement;
using UnityEngine;

#nullable disable
namespace Frontend.ButtonActions;

public class SceneSwitcher : MonoBehaviour
{
  [SerializeField]
  private bool displayAnimation = true;
  public float time = 2f;

  public void SwitchScene(int number)
  {
    SceneLoadManager.inst.LoadScene(number == -1 ? SceneLoadManager.inst.PreviousScene : number, this.time, displayAnimation: this.displayAnimation);
  }
}
