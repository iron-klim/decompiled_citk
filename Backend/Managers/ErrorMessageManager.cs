using Backend.Interfaces;
using Frontend.SceneLoadManagement;
using System;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Backend.Managers;

public class ErrorMessageManager : MonoBehaviour, IInitializable
{
  public IEnumerator Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    ErrorMessageManager errorMessageManager = this;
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
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) errorMessageManager.gameObject);
    Application.logMessageReceived += new Application.LogCallback(errorMessageManager.HandleLog);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private void OpenLogFolderInExplorer()
  {
    Application.OpenURL("file://" + Application.consoleLogPath);
  }

  private void HandleLog(string logString, string stackTrace, LogType type)
  {
    if (type != LogType.Error && type != LogType.Exception)
      return;
    MessageManager.inst.AddMessage(new MessageManager.Message()
    {
      messageText = $"{LanguageManager.inst["system", "error_occured"]}\n{logString}\n{stackTrace}",
      buttonsNumber = 2,
      firstButtonText = LanguageManager.inst["system", "open_log_file"],
      secondButtonText = LanguageManager.inst["system", "OK"],
      callBackReceiver = (Action<int>) (buttonIndex =>
      {
        if (buttonIndex != 0)
          return;
        this.OpenLogFolderInExplorer();
        SceneLoadManager.inst.LoadScene(1);
      })
    });
  }
}
