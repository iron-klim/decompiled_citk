using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Statistic;

public class StatisticEntitySimple : MonoBehaviour
{
  private StatisticPanelController controller;
  [SerializeField]
  private GameObject separator;
  [SerializeField]
  private TextMeshProUGUI header;
  [SerializeField]
  private TextMeshProUGUI value;
  [SerializeField]
  private Button button;
  [SerializeField]
  private SimplePopUpShowerWithUpdate popUp;
  private string currentStatisticValue = "";

  public void Repaint(
    StatisticPanelController controller,
    bool isActive,
    string statisticValueName = "",
    bool interactable = true,
    bool separatorEnabled = true)
  {
    this.controller = controller;
    if (!isActive)
    {
      this.gameObject.SetActive(false);
    }
    else
    {
      this.gameObject.SetActive(true);
      GameState gameState = GameStateManager.inst.GameState;
      this.currentStatisticValue = statisticValueName;
      string newTitle = LanguageManager.inst["statistic_values_names", statisticValueName];
      this.header.text = newTitle;
      this.popUp.ChangeText(StatisticUtils.GetStatisticValueDesc(statisticValueName, gameState), newTitle);
      this.value.text = $"{StatisticUtils.GetStatisticValueByItsName(statisticValueName, gameState):F1} ({gameState.gameStateHistory.lastValuesChange[statisticValueName]:+0.0;-0.0;0.0})";
      this.button.interactable = interactable;
      this.separator.SetActive(separatorEnabled);
    }
  }

  public void Press() => this.controller.ChangeSelectedStatisticValue(this.currentStatisticValue);
}
