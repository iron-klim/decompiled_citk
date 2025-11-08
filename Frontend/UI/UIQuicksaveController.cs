using Backend.Gamedesign;
using Backend.Managers;
using Frontend.MapWindow;
using Frontend.SceneLoadManagement;
using UnityEngine;
using UnityEngine.InputSystem;

#nullable disable
namespace Frontend.UI;

public class UIQuicksaveController : MonoBehaviour
{
  public void QuickSave(InputAction.CallbackContext context)
  {
    if (!context.performed)
      return;
    SaveLoadManager.inst.QuickSave(GameStateManager.inst.GameState);
    MessageManager.inst.AddMessage(new MessageManager.Message()
    {
      messageText = LanguageManager.inst["ui", "quicksave_done"],
      firstButtonText = LanguageManager.inst["system", "OK"]
    });
  }

  public void QuickLoad(InputAction.CallbackContext context)
  {
    if (!context.performed)
      return;
    GameState gameState = SaveLoadManager.inst.QuickLoad(GameStateManager.inst.GameState);
    if (gameState != null)
    {
      MapWindowController.ResetGameSpeed();
      GameStateManager.inst.SetGameState(gameState);
      SceneLoadManager.inst.LoadScene(6, shouldWaitCallBack: true);
      MessageManager.inst.AddMessage(new MessageManager.Message()
      {
        messageText = LanguageManager.inst["ui", "quickload_done"],
        firstButtonText = LanguageManager.inst["system", "OK"]
      });
    }
    else
      MessageManager.inst.AddMessage(new MessageManager.Message()
      {
        messageText = LanguageManager.inst["ui", "quickload_no_save"],
        firstButtonText = LanguageManager.inst["system", "OK"]
      });
  }
}
