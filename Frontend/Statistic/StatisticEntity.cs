using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
using Frontend.UIElement.ProgressBar;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Statistic;

public class StatisticEntity : MonoBehaviour
{
  private StatisticPanelController controller;
  [SerializeField]
  private GameObject separator;
  [SerializeField]
  private TextMeshProUGUI header;
  [SerializeField]
  private TextMeshProUGUI value;
  [SerializeField]
  private ProgressBarWithChangeDisplayer progressBar;
  [SerializeField]
  private Button button;
  [SerializeField]
  private SimplePopUpShowerWithUpdate popUp;
  private string currentStatisticValue = "";

  public void Repaint(
    StatisticPanelController controller,
    bool isActive,
    bool invertColors,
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
      GameState gameState = GameStateManager.inst.GameState;
      this.gameObject.SetActive(true);
      this.currentStatisticValue = statisticValueName;
      string newTitle = LanguageManager.inst["statistic_values_names", statisticValueName];
      this.header.text = newTitle;
      this.popUp.ChangeText(StatisticUtils.GetStatisticValueDesc(statisticValueName, gameState), newTitle);
      float statisticValueByItsName = StatisticUtils.GetStatisticValueByItsName(statisticValueName, gameState);
      float num = gameState.gameStateHistory.lastValuesChange[statisticValueName];
      this.value.text = $"{statisticValueByItsName:F1} ({num:+0.0;-0.0;0.0})";
      this.progressBar.SetValue(statisticValueByItsName / 100f, num / 100f, invertColors);
      this.button.interactable = interactable;
      this.separator.SetActive(separatorEnabled);
    }
  }

  public void Press() => this.controller.ChangeSelectedStatisticValue(this.currentStatisticValue);
}
