using Backend.Gamedesign;
using Backend.Managers;
using Frontend.ButtonActions;
using Frontend.SceneLoadManagement;
using Frontend.WarsScene;
using UnityEngine;

#nullable disable
namespace Frontend.MapWindow;

public class WarEntity : MonoBehaviour
{
  [SerializeField]
  private MapWindowController controller;
  [SerializeField]
  private Wars war;

  private void Awake() => this.controller.wars.Add(this);

  public void Repaint()
  {
    bool flag = GameStateManager.inst.GameState.currentWars.ContainsKey(this.war);
    this.gameObject.SetActive(flag);
    if (!flag)
      return;
    this.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(LanguageManager.inst["wars", "war" + this.war.ToString()], string.Empty);
    this.GetComponent<SpriteRenderer>().color = Color.white;
  }

  public void OnPress()
  {
    WarsSceneController.currentWar = this.war;
    SceneLoadManager.inst.LoadScene(18, 0.0f, displayAnimation: false);
  }

  public void OnEnter() => this.GetComponent<SpriteRenderer>().color = new Color(0.0f, 1f, 1f, 1f);

  public void OnExit() => this.GetComponent<SpriteRenderer>().color = Color.white;
}
