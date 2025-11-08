using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Frontend.PoliticalCoordinates;

public class PoliticalCoordinatesController : MonoBehaviour
{
  [SerializeField]
  private GameObject[] govermentTypes;
  [SerializeField]
  private float sideSize = 370f;
  [SerializeField]
  private GameObject playerIcon;

  public void HidePlayerIcon() => this.playerIcon.SetActive(false);

  public void PlacePlayerIcon(int leftism, int authoritarianism)
  {
    Vector2 vector2_1 = new Vector2(CountryUtils.GetNormalizedLeftism((float) leftism), CountryUtils.GetNormalizedAuthism((float) authoritarianism));
    this.playerIcon.SetActive(true);
    double sideSize = (double) this.sideSize;
    Vector2 vector2_2 = vector2_1 * (float) sideSize;
    this.playerIcon.GetComponent<RectTransform>().localPosition = new Vector3(vector2_2.x, vector2_2.y, 0.0f);
    string positionDescription = CountryUtils.GetFormattedPoliticalPositionDescription(leftism, authoritarianism);
    this.playerIcon.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(positionDescription, string.Empty);
  }

  private void Start() => this.RepaintGovermentTypes();

  private void RepaintGovermentTypes()
  {
    foreach (Country.GovernmentType key in (Country.GovernmentType[]) Enum.GetValues(typeof (Country.GovernmentType)))
    {
      if (GameStateManager.inst.GameRules.governmentTypePoints.ContainsKey(key))
      {
        this.govermentTypes[(int) key].SetActive(true);
        (int, int) governmentTypePoint = GameStateManager.inst.GameRules.governmentTypePoints[key];
        Vector2 vector2 = new Vector2(CountryUtils.GetNormalizedLeftism((float) governmentTypePoint.Item1), CountryUtils.GetNormalizedAuthism((float) governmentTypePoint.Item2)) * this.sideSize;
        this.govermentTypes[(int) key].GetComponent<RectTransform>().localPosition = new Vector3(vector2.x, vector2.y, 0.0f);
      }
      else
        this.govermentTypes[(int) key].SetActive(false);
    }
  }

  private static Country.GovernmentType GetTestCountryGovernmentType(
    GameState gameState,
    int leftism,
    int autorism)
  {
    Country.GovernmentType countryGovernmentType;
    if (gameState.eventsDone.ContainsKey(66))
    {
      countryGovernmentType = Country.GovernmentType.ConstructingCommunism;
    }
    else
    {
      IEnumerable<KeyValuePair<Country.GovernmentType, GameRules.GovernmentTypeArea>> source = GameStateManager.inst.GameRules.governmentTypeArea.Where<KeyValuePair<Country.GovernmentType, GameRules.GovernmentTypeArea>>((Func<KeyValuePair<Country.GovernmentType, GameRules.GovernmentTypeArea>, bool>) (s => (double) leftism <= (double) s.Value.topX && (double) leftism >= (double) s.Value.bottomX && (double) autorism <= (double) s.Value.topY && (double) autorism >= (double) s.Value.bottomY));
      countryGovernmentType = !source.Any<KeyValuePair<Country.GovernmentType, GameRules.GovernmentTypeArea>>() ? Country.GovernmentType.LiberalCorporativism : source.First<KeyValuePair<Country.GovernmentType, GameRules.GovernmentTypeArea>>().Key;
    }
    return countryGovernmentType;
  }
}
