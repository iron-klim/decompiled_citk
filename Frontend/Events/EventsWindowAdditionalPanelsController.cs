using Backend.Gamedesign;
using Frontend.HighCouncil;
using Frontend.Statistic;
using UnityEngine;

#nullable disable
namespace Frontend.Events;

public class EventsWindowAdditionalPanelsController : MonoBehaviour
{
  [SerializeField]
  private HighCouncilPanelController highCouncilPanelController;
  [SerializeField]
  private StatisticPanelController statisticsPanelController;
  [SerializeField]
  private PoliticsPanelController politicsPanelController;
  private int? currentPanel;

  public void Repaint()
  {
    HighCouncilPanelController councilPanelController = this.highCouncilPanelController;
    int? currentPanel1 = this.currentPanel;
    int num1 = 0;
    int num2 = currentPanel1.GetValueOrDefault() == num1 & currentPanel1.HasValue ? 1 : 0;
    councilPanelController.ChangeDisplayState(num2 != 0);
    StatisticPanelController statisticsPanelController = this.statisticsPanelController;
    int? currentPanel2 = this.currentPanel;
    int num3 = 1;
    int num4 = currentPanel2.GetValueOrDefault() == num3 & currentPanel2.HasValue ? 1 : 0;
    statisticsPanelController.ChangeDisplayState(num4 != 0);
    PoliticsPanelController politicsPanelController = this.politicsPanelController;
    int? currentPanel3 = this.currentPanel;
    int num5 = 2;
    int num6 = currentPanel3.GetValueOrDefault() == num5 & currentPanel3.HasValue ? 1 : 0;
    politicsPanelController.ChangeDisplayState(num6 != 0);
    this.highCouncilPanelController.Repaint();
    this.statisticsPanelController.Repaint();
    this.politicsPanelController.Repaint();
  }

  public void ShowCharacter(Characters character)
  {
    this.currentPanel = new int?(2);
    this.Repaint();
    this.politicsPanelController.OnSelectedPolitician(character);
  }

  public void SwitchPanelByNumber(int panelNumber)
  {
    int? currentPanel = this.currentPanel;
    int num = panelNumber;
    this.currentPanel = !(currentPanel.GetValueOrDefault() == num & currentPanel.HasValue) ? new int?(panelNumber) : new int?();
    this.Repaint();
  }
}
