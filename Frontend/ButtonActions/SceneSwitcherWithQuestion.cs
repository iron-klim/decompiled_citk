using Backend.Managers;
using Frontend.SceneLoadManagement;
using System;
using UnityEngine;

#nullable disable
namespace Frontend.ButtonActions;

public class SceneSwitcherWithQuestion : MonoBehaviour
{
  [SerializeField]
  private bool displayAnimation = true;
  public float time = 2f;
  private int newScene = -1;
  public string askText = "";
  public string askCategory = "";
  public string yesButtonText = "";
  public string noButtonText = "";
  public string buttonTextCategory = "";

  public void AskToSwitchScene(int number)
  {
    this.newScene = number;
    MessageManager.inst.AddMessage(new MessageManager.Message()
    {
      messageText = LanguageManager.inst[this.askCategory, this.askText],
      buttonsNumber = 2,
      firstButtonText = LanguageManager.inst[this.buttonTextCategory, this.yesButtonText],
      secondButtonText = LanguageManager.inst[this.buttonTextCategory, this.noButtonText],
      callBackReceiver = (Action<int>) (num =>
      {
        if (num != 0)
          return;
        this.SwitchScene();
      })
    });
  }

  public void SwitchScene()
  {
    SceneLoadManager.inst.LoadScene(this.newScene == -1 ? SceneLoadManager.inst.PreviousScene : this.newScene, this.time, displayAnimation: this.displayAnimation);
  }
}
