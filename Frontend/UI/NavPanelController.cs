using Backend.Managers;
using Frontend.ButtonActions;
using Frontend.SceneLoadManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

#nullable disable
namespace Frontend.UI;

public class NavPanelController : MonoBehaviour
{
  [SerializeField]
  private GameObject[] buttonsObjects;
  [SerializeField]
  private int[] sceneIds;
  private static readonly Dictionary<string, int> hotKeyToButtonNumber = new Dictionary<string, int>()
  {
    ["a"] = 0,
    ["s"] = 1,
    ["d"] = 2,
    ["f"] = 3,
    ["g"] = 7,
    ["h"] = 4,
    ["j"] = 5,
    ["k"] = 6
  };

  private void Start() => this.Repaint();

  private void Repaint()
  {
    for (int i = 0; i < this.buttonsObjects.Length; i++)
    {
      int currentIndex = i;
      this.buttonsObjects[i].GetComponent<Button>().onClick.RemoveAllListeners();
      this.buttonsObjects[i].GetComponent<Button>().interactable = this.sceneIds[i] != SceneLoadManager.inst.CurrentScene;
      this.buttonsObjects[i].GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.ChangeScene(this.sceneIds[currentIndex])));
      string key = NavPanelController.hotKeyToButtonNumber.Single<KeyValuePair<string, int>>((Func<KeyValuePair<string, int>, bool>) (kvp => kvp.Value == i)).Key;
      this.buttonsObjects[i].GetComponent<SimplePopUpShowerWithUpdate>().ChangeText($"{LanguageManager.inst["scenesNames", $"scene{this.sceneIds[i]}"]} - {key}", string.Empty);
    }
  }

  public void OnWindowChangeHotKeyPressed(InputAction.CallbackContext context)
  {
    if (HotkeysManager.IfHotKeysBlocked)
      return;
    this.ChangeScene(this.sceneIds[NavPanelController.hotKeyToButtonNumber[context.control.name]]);
  }

  private void ChangeScene(int sceneId)
  {
    SceneLoadManager.inst.LoadScene(sceneId, 0.0f, displayAnimation: false);
  }
}
