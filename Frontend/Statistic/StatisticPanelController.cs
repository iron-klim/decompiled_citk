using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Frontend.Statistic;

public class StatisticPanelController : MonoBehaviour
{
  [SerializeField]
  private List<GameObject> entities = new List<GameObject>();
  [SerializeField]
  private List<GameObject> entitiesSimple = new List<GameObject>();
  private static StatisticValueGroup? currentFilter;
  private static int currentOrder;
  [SerializeField]
  private ButtonsGroup filterGroup;
  [SerializeField]
  private ButtonsGroup orderGroup;
  [SerializeField]
  private UnityEvent<string> onStatisticValueSelected;
  [SerializeField]
  private GameObject statisticPanelSystem;
  private string selectedStatisticValue;
  [SerializeField]
  private bool isDisplayed;

  public void ChangeDisplayState(bool state)
  {
    this.isDisplayed = state;
    this.Repaint();
  }

  public void FilterChanged(int newFilter)
  {
    StatisticPanelController.currentFilter = newFilter != 4 ? new StatisticValueGroup?((StatisticValueGroup) newFilter) : new StatisticValueGroup?();
    this.Repaint();
  }

  public void CurrentOrderChanged(int newOrder)
  {
    StatisticPanelController.currentOrder = newOrder;
    this.Repaint();
  }

  private void RepaintStatisticValuesList()
  {
    GameRules gameRules = GameStateManager.inst.GameRules;
    GameState gameState = GameStateManager.inst.GameState;
    IEnumerable<string> source1 = gameRules.statisticValues.Where<KeyValuePair<string, StatisticValueType>>((Func<KeyValuePair<string, StatisticValueType>, bool>) (pair => !gameRules.statisticValuesExcludedFromStatisticWindow.Contains(pair.Key))).Where<KeyValuePair<string, StatisticValueType>>((Func<KeyValuePair<string, StatisticValueType>, bool>) (pair => pair.Value == StatisticValueType.ZeroToHundred)).Select<KeyValuePair<string, StatisticValueType>, string>((Func<KeyValuePair<string, StatisticValueType>, string>) (pair => pair.Key));
    IEnumerable<string> source2 = gameRules.statisticValues.Where<KeyValuePair<string, StatisticValueType>>((Func<KeyValuePair<string, StatisticValueType>, bool>) (pair => !gameRules.statisticValuesExcludedFromStatisticWindow.Contains(pair.Key))).Where<KeyValuePair<string, StatisticValueType>>((Func<KeyValuePair<string, StatisticValueType>, bool>) (pair => pair.Value == StatisticValueType.ArbitraryPercent)).Select<KeyValuePair<string, StatisticValueType>, string>((Func<KeyValuePair<string, StatisticValueType>, string>) (pair => pair.Key));
    if (StatisticPanelController.currentFilter.HasValue)
    {
      source1 = source1.Where<string>((Func<string, bool>) (key => gameRules.statisticValuesGroups[StatisticPanelController.currentFilter.Value].Contains(key)));
      source2 = source2.Where<string>((Func<string, bool>) (key => gameRules.statisticValuesGroups[StatisticPanelController.currentFilter.Value].Contains(key)));
    }
    switch (StatisticPanelController.currentOrder)
    {
      case 0:
        source1 = (IEnumerable<string>) source1.OrderBy<string, string>((Func<string, string>) (key => LanguageManager.inst["statistic_values_names", key]));
        source2 = (IEnumerable<string>) source2.OrderBy<string, string>((Func<string, string>) (key => LanguageManager.inst["statistic_values_names", key]));
        break;
      case 1:
        source1 = (IEnumerable<string>) source1.OrderByDescending<string, float>((Func<string, float>) (key => StatisticUtils.GetStatisticValueByItsName(key, gameState)));
        source2 = (IEnumerable<string>) source2.OrderByDescending<string, float>((Func<string, float>) (key => StatisticUtils.GetStatisticValueByItsName(key, gameState)));
        break;
      case 2:
        source1 = (IEnumerable<string>) source1.OrderBy<string, float>((Func<string, float>) (key => StatisticUtils.GetStatisticValueByItsName(key, gameState)));
        source2 = (IEnumerable<string>) source2.OrderBy<string, float>((Func<string, float>) (key => StatisticUtils.GetStatisticValueByItsName(key, gameState)));
        break;
    }
    int num1 = source1.Count<string>();
    int num2 = source2.Count<string>();
    Frontend.Utils.Utils.PopulateList(this.entities, num1 + 1);
    Frontend.Utils.Utils.PopulateList(this.entitiesSimple, num2 + 1);
    int index1 = 0;
    foreach (string statisticValueName in source1)
    {
      StatisticEntity component = this.entities[index1].GetComponent<StatisticEntity>();
      component.transform.SetSiblingIndex(index1);
      component.Repaint(this, true, gameRules.statisticValuesWithInvertedColors.Contains(statisticValueName), statisticValueName, this.selectedStatisticValue != statisticValueName, index1 < num1 - 1);
      ++index1;
    }
    for (; index1 < this.entities.Count; ++index1)
      this.entities[index1].GetComponent<StatisticEntity>().Repaint(this, false, false);
    int index2 = 1;
    foreach (string statisticValueName in source2)
    {
      this.entitiesSimple[index2].GetComponent<StatisticEntitySimple>().Repaint(this, true, statisticValueName, this.selectedStatisticValue != statisticValueName, index2 < num2 - 1);
      ++index2;
    }
    for (; index2 < this.entitiesSimple.Count; ++index2)
      this.entitiesSimple[index2].GetComponent<StatisticEntitySimple>().Repaint(this, false);
  }

  public void Repaint()
  {
    if (!this.isDisplayed)
    {
      this.statisticPanelSystem.SetActive(false);
    }
    else
    {
      this.statisticPanelSystem.SetActive(true);
      this.filterGroup.ChangeSelectedButtonNoUpdate(!StatisticPanelController.currentFilter.HasValue ? 4 : (int) StatisticPanelController.currentFilter.Value);
      this.orderGroup.ChangeSelectedButtonNoUpdate(StatisticPanelController.currentOrder);
      this.RepaintStatisticValuesList();
    }
  }

  public void DeselectStatisticValue()
  {
    this.selectedStatisticValue = (string) null;
    this.onStatisticValueSelected?.Invoke((string) null);
  }

  public void ChangeSelectedStatisticValue(string newValue)
  {
    this.selectedStatisticValue = newValue;
    this.onStatisticValueSelected?.Invoke(newValue);
  }
}
