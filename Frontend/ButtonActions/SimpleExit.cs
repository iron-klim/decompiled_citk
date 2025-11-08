using UnityEngine;

#nullable disable
namespace Frontend.ButtonActions;

public class SimpleExit : MonoBehaviour
{
  public void Exit()
  {
    Debug.Log((object) "Shutting down the game...");
    Application.Quit();
  }
}
