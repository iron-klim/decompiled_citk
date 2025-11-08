using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Backend.OtherUtils;
using Frontend.ButtonActions;
using Frontend.Tutorial;
using Frontend.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;

#nullable disable
namespace Frontend.Statistic;

public class StatisticController : MonoBehaviour
{
  [SerializeField]
  private TutorialController tutorialController;
  [SerializeField]
  private StatisticPanelController statisticPanelController;
  [SerializeField]
  private FlagDisplayer flagDisplayer;
  [SerializeField]
  private SimplePopUpShowerWithUpdate graphPopUp;
  private const float segmentSizeInLocalCoords = 100f;
  private const float maxYPositionForAxis = 750f;
  [SerializeField]
  private GameObject rightPanel;
  [SerializeField]
  private GraphController[] graphsControllers;
  [SerializeField]
  private RectTransform contentRect;
  [SerializeField]
  private List<GameObject> xAxisPool = new List<GameObject>();
  [SerializeField]
  private List<GameObject> yAxisPool = new List<GameObject>();
  private string selectedStatisticValue;
  private int selectedTimeDisplayType;

  private void RepaintGraph(
    float minimumY,
    float maximumY,
    int segmentsYCount,
    DateTime startDate,
    int dateStepInMonths,
    float[] normalizedPointValues,
    Color color,
    int graphNumber)
  {
    if (normalizedPointValues == null)
    {
      Debug.LogError((object) "NormalizedPointValues is null");
      this.graphsControllers[graphNumber].gameObject.SetActive(false);
    }
    else if (normalizedPointValues.Length < 2)
    {
      Debug.LogError((object) "There must be more than 1 point in normalizedPointValues");
      this.graphsControllers[graphNumber].gameObject.SetActive(false);
    }
    else
    {
      if (normalizedPointValues.Length > 100)
      {
        int count = normalizedPointValues.Length - 100;
        normalizedPointValues = ((IEnumerable<float>) normalizedPointValues).Skip<float>(count).ToArray<float>();
        startDate = startDate.AddMonths(count * dateStepInMonths);
      }
      this.rightPanel.SetActive(true);
      int pointsCount = normalizedPointValues.Length;
      Frontend.Utils.Utils.PopulateList(this.yAxisPool, normalizedPointValues.Length);
      Frontend.Utils.Utils.PopulateList(this.xAxisPool, segmentsYCount + 1);
      int num1 = 0;
      foreach (GameObject gameObject in this.xAxisPool)
      {
        if (num1 <= segmentsYCount)
        {
          gameObject.SetActive(true);
          gameObject.transform.localPosition = new Vector3(0.0f, (float) (750.0 * ((double) num1 / (double) segmentsYCount)), 0.0f);
          float num2 = Mathf.Lerp(minimumY, maximumY, (float) num1 / (float) segmentsYCount);
          gameObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = $"{num2:F1}";
          gameObject.transform.GetChild(1).gameObject.SetActive(num1 != 0);
        }
        else
          gameObject.SetActive(false);
        ++num1;
      }
      Vector2 size = new Vector2(100f * (float) (pointsCount - 1), 750f);
      this.contentRect.sizeDelta = size + Vector2.right * 100f;
      this.graphsControllers[graphNumber].Repaint(Enumerable.Range(0, pointsCount).Select<int, Vector2>((Func<int, Vector2>) (r => new Vector2((float) r / (float) (pointsCount - 1), normalizedPointValues[r]))).ToArray<Vector2>(), size, color);
      int num3 = 0;
      foreach (GameObject gameObject in this.yAxisPool)
      {
        if (num3 < pointsCount)
        {
          gameObject.SetActive(true);
          DateTime dateTime = startDate.AddMonths(dateStepInMonths * num3);
          float x = (float) num3 * 100f;
          gameObject.transform.localPosition = new Vector3(x, 0.0f, 0.0f);
          gameObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = dateTime.ToString("MM.yyy");
        }
        else
          gameObject.SetActive(false);
        ++num3;
      }
    }
  }

  private void Start() => this.Repaint();

  private void Repaint()
  {
    this.flagDisplayer.DisplayFlag(GameStateManager.inst.GameState.countryFlagId);
    this.statisticPanelController.Repaint();
    if (string.IsNullOrEmpty(this.selectedStatisticValue))
    {
      this.tutorialController.ChangeContext((Dictionary<string, string>) null);
      this.rightPanel.SetActive(false);
    }
    else
    {
      this.tutorialController.ChangeContext(new Dictionary<string, string>()
      {
        {
          "selectedStatisticValueType",
          GameStateManager.inst.GameRules.statisticValues[this.selectedStatisticValue].ToString()
        }
      });
      this.rightPanel.SetActive(true);
      if (GameStateManager.inst.GameRules.statisticValues[this.selectedStatisticValue] == StatisticValueType.ZeroToHundred)
      {
        if (GameStateManager.inst.GameState.gameStateHistory.valuesStatisticByDates[this.selectedStatisticValue].Count < 2)
        {
          this.rightPanel.SetActive(false);
          Debug.LogError((object) $"Статистических данных для {this.selectedStatisticValue} недостаточно для отображения");
        }
        else
        {
          foreach (Component graphsController in this.graphsControllers)
            graphsController.gameObject.SetActive(false);
          this.graphsControllers[0].gameObject.SetActive(true);
          this.graphPopUp.enabled = false;
          IEnumerable<KeyValuePair<DateTime, float>> source = GameStateManager.inst.GameState.gameStateHistory.valuesStatisticByDates[this.selectedStatisticValue].Where<KeyValuePair<DateTime, float>>((Func<KeyValuePair<DateTime, float>, bool>) (pair => this.selectedTimeDisplayType == 0 || pair.Key.Month == 1));
          this.RepaintGraph(0.0f, 120f, 8, source.Min<KeyValuePair<DateTime, float>, DateTime>((Func<KeyValuePair<DateTime, float>, DateTime>) (pair => pair.Key)), this.selectedTimeDisplayType == 0 ? 6 : 12, source.OrderBy<KeyValuePair<DateTime, float>, DateTime>((Func<KeyValuePair<DateTime, float>, DateTime>) (pair => pair.Key)).Select<KeyValuePair<DateTime, float>, float>((Func<KeyValuePair<DateTime, float>, float>) (pair => Mathf.InverseLerp(0.0f, 120f, pair.Value))).ToArray<float>(), GameStateManager.inst.GameRules.countriesColors[GameStateManager.inst.GameState.playerCountry].FromTupleToColor(), 0);
        }
      }
      else if (GameStateManager.inst.GameState.gameStateHistory.valuesStatisticByDates[GameStateManager.inst.GameState.playerCountry.ToString() + this.selectedStatisticValue].Count < 2)
      {
        this.rightPanel.SetActive(false);
        Debug.LogError((object) $"Статистических данных для {this.selectedStatisticValue} недостаточно для отображения");
      }
      else
      {
        StringBuilder stringBuilder = new StringBuilder();
        Dictionary<Countries, IEnumerable<KeyValuePair<DateTime, float>>> source = new Dictionary<Countries, IEnumerable<KeyValuePair<DateTime, float>>>();
        int index = 0;
        HashSet<Countries> statisticValuesCountry = GameStateManager.inst.GameRules.statisticValuesCountries[this.selectedStatisticValue];
        foreach (Countries countries in statisticValuesCountry.Union<Countries>((IEnumerable<Countries>) new List<Countries>()
        {
          GameStateManager.inst.GameState.playerCountry
        }))
        {
          this.graphsControllers[index].gameObject.SetActive(true);
          string htmlStringRgba = ColorUtility.ToHtmlStringRGBA(GameStateManager.inst.GameRules.countriesColors[countries].FromTupleToColor());
          stringBuilder.AppendLine($"<color=#{htmlStringRgba}>{CountryUtils.GetCountryName(GameStateManager.inst.GameState, countries)}</color>");
          source.Add(countries, GameStateManager.inst.GameState.gameStateHistory.valuesStatisticByDates[countries.ToString() + this.selectedStatisticValue].Where<KeyValuePair<DateTime, float>>((Func<KeyValuePair<DateTime, float>, bool>) (pair => this.selectedTimeDisplayType == 0 || pair.Key.Month == 1)));
          ++index;
        }
        this.graphPopUp.enabled = source.Count > 1;
        for (; index < this.graphsControllers.Length; ++index)
          this.graphsControllers[index].gameObject.SetActive(false);
        this.graphPopUp.ChangeText(stringBuilder.ToString(), string.Empty);
        float maxValue = source.SelectMany<KeyValuePair<Countries, IEnumerable<KeyValuePair<DateTime, float>>>, KeyValuePair<DateTime, float>>((Func<KeyValuePair<Countries, IEnumerable<KeyValuePair<DateTime, float>>>, IEnumerable<KeyValuePair<DateTime, float>>>) (pair => pair.Value)).Select<KeyValuePair<DateTime, float>, float>((Func<KeyValuePair<DateTime, float>, float>) (pair => pair.Value)).Max();
        float minValue = source.SelectMany<KeyValuePair<Countries, IEnumerable<KeyValuePair<DateTime, float>>>, KeyValuePair<DateTime, float>>((Func<KeyValuePair<Countries, IEnumerable<KeyValuePair<DateTime, float>>>, IEnumerable<KeyValuePair<DateTime, float>>>) (pair => pair.Value)).Select<KeyValuePair<DateTime, float>, float>((Func<KeyValuePair<DateTime, float>, float>) (pair => pair.Value)).Min();
        DateTime startDate = source.SelectMany<KeyValuePair<Countries, IEnumerable<KeyValuePair<DateTime, float>>>, KeyValuePair<DateTime, float>>((Func<KeyValuePair<Countries, IEnumerable<KeyValuePair<DateTime, float>>>, IEnumerable<KeyValuePair<DateTime, float>>>) (pair => pair.Value)).Select<KeyValuePair<DateTime, float>, DateTime>((Func<KeyValuePair<DateTime, float>, DateTime>) (pair => pair.Key)).Min<DateTime>();
        if ((double) maxValue < 0.0)
          maxValue = Mathf.Abs(minValue);
        if ((double) Mathf.Abs(maxValue - minValue) < 1.0)
        {
          float num = maxValue * 0.1f;
          if ((double) num < 1.0)
            num = 1f;
          maxValue += num;
          minValue -= num;
        }
        maxValue *= 1.2f;
        minValue *= (double) minValue > 0.0 ? 0.8f : 1.2f;
        int graphNumber = 0;
        foreach (KeyValuePair<Countries, IEnumerable<KeyValuePair<DateTime, float>>> keyValuePair in source)
        {
          Color color = GameStateManager.inst.GameRules.countriesColors[keyValuePair.Key].FromTupleToColor();
          this.RepaintGraph(minValue, maxValue, 8, startDate, this.selectedTimeDisplayType == 0 ? 6 : 12, keyValuePair.Value.OrderBy<KeyValuePair<DateTime, float>, DateTime>((Func<KeyValuePair<DateTime, float>, DateTime>) (pair => pair.Key)).Select<KeyValuePair<DateTime, float>, float>((Func<KeyValuePair<DateTime, float>, float>) (pair => Mathf.InverseLerp(minValue, maxValue, pair.Value))).ToArray<float>(), color, graphNumber);
          ++graphNumber;
        }
      }
    }
  }

  public void DeselectStatisticValue()
  {
    this.selectedStatisticValue = (string) null;
    this.Repaint();
  }

  public void ChangeSelectedDisplayType(int newValue)
  {
    this.selectedTimeDisplayType = newValue;
    this.Repaint();
  }

  public void ChangeSelectedStatisticValue(string newValue)
  {
    this.selectedStatisticValue = newValue;
    this.Repaint();
  }
}
