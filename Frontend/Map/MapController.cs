using Backend.Gamedesign;
using Backend.Gamedesign.MapSystem.Utils;
using Backend.Managers;
using Frontend.MapWindow;
using Frontend.Tutorial;
using Frontend.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Map;

public class MapController : MonoBehaviour
{
  [SerializeField]
  private TutorialController tutorialController;
  [SerializeField]
  private ScrollToSliderController mapSlider;
  [SerializeField]
  private Slider slider;
  [SerializeField]
  private ButtonsGroup mapModes;
  [SerializeField]
  private Camera mainCamera;
  [SerializeField]
  private Camera effectsCamera;
  [SerializeField]
  private Camera effectsCamera2;
  [SerializeField]
  private CountryInfoPanelController countryInfoPanel;
  [SerializeField]
  private Material mapMaterial;
  [SerializeField]
  private Vector2 cameraSizeConstraints;
  [SerializeField]
  private List<RegionController> regions = new List<RegionController>();
  [SerializeField]
  private List<BorderController> borders = new List<BorderController>();
  private List<IMapFeature> mapFeatures = new List<IMapFeature>();
  [SerializeField]
  private Vector2 mapSize = Vector2.one;
  private Vector2 xConstraints;
  private Vector2 yConstraints;
  private Vector2 startMousePos;
  private Vector2 startCameraPos;
  private bool isDrag;
  private Countries? selectedCountry;
  private static int currentMapMode = 0;
  private static Vector2 lastCameraPosition = Vector2.zero;
  private static float lastScale = 0.0f;
  [SerializeField]
  private float scrollScaler = 0.004166667f;
  private HashSet<Countries> highlightedCountries = new HashSet<Countries>();
  private Countries? lastEnteredCountry;

  public void SetHighLightedCountries(HashSet<Countries> countries)
  {
    this.highlightedCountries = countries;
    this.Repaint();
  }

  public void ReceiveMapScroll(float scrollAmount)
  {
    this.mapSlider.ReceiveInput(scrollAmount * this.scrollScaler);
  }

  public void ChangeMapMode(int mapMode)
  {
    MapController.currentMapMode = mapMode;
    this.RepaintRegions();
    this.RepaintBorders();
  }

  private void RecalculateConstraints()
  {
    Vector2 vector2 = new Vector2(Camera.main.orthographicSize * Camera.main.aspect, Camera.main.orthographicSize) * 2f;
    this.xConstraints = new Vector2((float) -((double) this.mapSize.x - (double) vector2.x), this.mapSize.x - vector2.x) * 0.5f;
    this.yConstraints = new Vector2((float) -((double) this.mapSize.y - (double) vector2.y), this.mapSize.y - vector2.y) * 0.5f;
  }

  private float GetPoliticalMapOp()
  {
    switch (ResolutionManager.inst.CurrentMapSetting)
    {
      case ResolutionManager.PoliticalMapSetting.Op90:
        return 0.9f;
      case ResolutionManager.PoliticalMapSetting.Op75:
        return 0.75f;
      case ResolutionManager.PoliticalMapSetting.Op60:
        return 0.6f;
      case ResolutionManager.PoliticalMapSetting.Op50:
        return 0.5f;
      case ResolutionManager.PoliticalMapSetting.Op40:
        return 0.4f;
      default:
        return 1f;
    }
  }

  private void SetMapGraphicSettings()
  {
    this.mapMaterial.SetFloat("_Level", this.GetPoliticalMapOp());
    this.mapMaterial.SetFloat("_GrayScaleLevel", (float) ResolutionManager.inst.CurrentGrayscaleSetting);
  }

  private void RecalculateCameraSizeConstraints()
  {
    float b = Mathf.Min(this.mapSize.x * 0.5f / Camera.main.aspect, this.mapSize.y * 0.5f);
    this.cameraSizeConstraints = new Vector2(Mathf.Min(this.cameraSizeConstraints.x, b), Mathf.Min(this.cameraSizeConstraints.y, b));
  }

  private void Awake()
  {
    this.mapModes.Selected = MapController.currentMapMode;
    this.SetMapGraphicSettings();
    this.RecalculateCameraSizeConstraints();
    this.SetScale(MapController.lastScale, false);
    this.SetPosition(MapController.lastCameraPosition);
    this.SetScaleToSlider(MapController.lastScale);
  }

  private void SetScaleToSlider(float scale) => this.slider.normalizedValue = scale;

  public void RegisterMapFeature(IMapFeature mapFeature) => this.mapFeatures.Add(mapFeature);

  public void RegisterRegion(RegionController controller) => this.regions.Add(controller);

  public void RegisterBorder(BorderController controller) => this.borders.Add(controller);

  public void Repaint()
  {
    this.RepaintRegions();
    this.RepaintBorders();
    this.RepaintMapFeatures();
  }

  private void RepaintMapFeatures()
  {
    foreach (IMapFeature mapFeature in this.mapFeatures)
      mapFeature.Repaint(GameStateManager.inst.GameState);
  }

  private void RepaintRegions()
  {
    foreach (RegionController region in this.regions)
    {
      GameState gameState = GameStateManager.inst.GameState;
      GameRules gameRules = GameStateManager.inst.GameRules;
      Countries country = gameState.regionsStorage[region.CurrentRegion];
      Color countryRegionsColor = MapUtils.inst.GetCountryRegionsColor(MapController.currentMapMode, country, region.CurrentRegion, gameState, gameRules);
      Countries countries1 = gameState.regionsStorage[region.CurrentRegion];
      int num;
      if (!this.highlightedCountries.Contains(countries1))
      {
        Countries? selectedCountry = this.selectedCountry;
        Countries countries2 = countries1;
        num = selectedCountry.GetValueOrDefault() == countries2 & selectedCountry.HasValue ? 1 : 0;
      }
      else
        num = 1;
      bool isSelected = num != 0;
      region.Repaint((double) this.GetPoliticalMapOp() > 0.5 ? Color.Lerp(countryRegionsColor, Color.white, this.GetPoliticalMapOp() * 0.35f) : countryRegionsColor, isSelected);
    }
  }

  private void RepaintBorders()
  {
    GameState gameState = GameStateManager.inst.GameState;
    GameRules gameRules = GameStateManager.inst.GameRules;
    foreach (BorderController border in this.borders)
      border.Repaint(MapUtils.inst.GetBorderType(MapController.currentMapMode, border.Region1, border.Region2, gameState, gameRules));
  }

  private Vector3 CalcConstrainedPos(Vector3 resultPos)
  {
    return new Vector3(Mathf.Clamp(resultPos.x, this.xConstraints.x, this.xConstraints.y), Mathf.Clamp(resultPos.y, this.yConstraints.x, this.yConstraints.y), -10f);
  }

  private void SetScale(float scale, bool needToSave = true)
  {
    if (!Mathf.Approximately(MapController.lastScale, scale))
      PopUpWindowManager.inst.Hide((MonoBehaviour) this);
    MapController.lastScale = scale;
    this.mainCamera.orthographicSize = this.effectsCamera.orthographicSize = this.effectsCamera2.orthographicSize = Mathf.Lerp(this.cameraSizeConstraints.x, this.cameraSizeConstraints.y, scale);
    this.SetPosition((Vector2) this.mainCamera.transform.position, needToSave);
  }

  private void SetPosition(Vector2 newPos, bool needToSave = true)
  {
    this.RecalculateConstraints();
    this.mainCamera.transform.position = this.CalcConstrainedPos((Vector3) newPos);
    if (!needToSave)
      return;
    MapController.lastCameraPosition = (Vector2) this.mainCamera.transform.position;
  }

  public void OnScaleInput(float value) => this.SetScale(value);

  public void OnBeginDrag(Vector2 pointerScreenPos)
  {
    this.isDrag = true;
    this.startCameraPos = (Vector2) this.mainCamera.transform.position;
    this.startMousePos = pointerScreenPos;
    PopUpWindowManager.inst.Hide((MonoBehaviour) this);
  }

  public void OnDrag(Vector2 pointerScreenPos)
  {
    this.SetPosition(this.startCameraPos + (Vector2) (this.mainCamera.ScreenToWorldPoint((Vector3) this.startMousePos) - this.mainCamera.ScreenToWorldPoint((Vector3) pointerScreenPos)));
  }

  public void OnEndDrag() => this.isDrag = false;

  public void OnMouseEnter(Regions? region)
  {
    if (this.isDrag)
      return;
    if (region.HasValue)
    {
      GameState gameState = GameStateManager.inst.GameState;
      GameRules gameRules = GameStateManager.inst.GameRules;
      Countries country = gameState.regionsStorage[region.Value];
      int num = (int) country;
      Countries? lastEnteredCountry = this.lastEnteredCountry;
      int valueOrDefault = (int) lastEnteredCountry.GetValueOrDefault();
      if (num == valueOrDefault & lastEnteredCountry.HasValue)
        return;
      this.lastEnteredCountry = new Countries?(country);
      (string desc, string title)? countryPopUp = MapUtils.inst.GetCountryPopUp(MapController.currentMapMode, country, gameState, gameRules);
      if (!countryPopUp.HasValue)
        return;
      PopUpWindowManager.inst.Show(countryPopUp.Value.title, countryPopUp.Value.desc, (MonoBehaviour) this, isGluedToCursor: true);
    }
    else
      this.lastEnteredCountry = new Countries?();
  }

  public void OnMouseExit(Regions? region)
  {
    this.lastEnteredCountry = new Countries?();
    PopUpWindowManager.inst.Hide((MonoBehaviour) this);
  }

  public void OnClick(Regions? region = null)
  {
    PopUpWindowManager.inst.Hide((MonoBehaviour) this);
    if (this.isDrag)
      return;
    if (!region.HasValue)
    {
      if (this.selectedCountry.HasValue)
      {
        this.selectedCountry = new Countries?();
        this.countryInfoPanel.Close();
      }
    }
    else
    {
      Countries? selectedCountry = this.selectedCountry;
      Countries countries = GameStateManager.inst.GameState.regionsStorage[region.Value];
      if (selectedCountry.GetValueOrDefault() == countries & selectedCountry.HasValue)
        return;
      this.selectedCountry = new Countries?(GameStateManager.inst.GameState.regionsStorage[region.Value]);
      this.countryInfoPanel.Show(this.selectedCountry.Value);
    }
    this.RepaintRegions();
    TutorialController tutorialController = this.tutorialController;
    Dictionary<string, string> newContext;
    if (!this.selectedCountry.HasValue)
    {
      newContext = (Dictionary<string, string>) null;
    }
    else
    {
      newContext = new Dictionary<string, string>();
      newContext.Add("selectedCountry", this.selectedCountry.Value.ToString());
    }
    tutorialController.ChangeContext(newContext);
  }
}
