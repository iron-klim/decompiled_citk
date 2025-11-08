using Backend.Gamedesign;
using Backend.Gamedesign.DiplomacyButtonsSystem;
using Backend.Gamedesign.DiplomacyButtonsSystem.Utils;
using Backend.Gamedesign.DiplomacyIconsSystem;
using Backend.Gamedesign.DiplomacyIconsSystem.Utils;
using Backend.Gamedesign.GovernmentTypeSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
using Frontend.Map;
using Frontend.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Frontend.MapWindow;

public class CountryInfoPanelController : MonoBehaviour
{
  [SerializeField]
  private SimplePopUpShowerWithUpdate systemPopUp;
  [SerializeField]
  private List<GameObject> diplomacyButtons;
  [SerializeField]
  private TextMeshProUGUI header;
  [SerializeField]
  private TextMeshProUGUI governmentType;
  [SerializeField]
  private TextMeshProUGUI rulingParty;
  [SerializeField]
  private MapController mapController;
  [SerializeField]
  private MapWindowController windowController;
  [SerializeField]
  private DynamicSlider relationsSlider;
  [SerializeField]
  private DynamicSlider stabilitySlider;
  [SerializeField]
  private DynamicSlider foreignPolicyVectorSlider;
  [SerializeField]
  private DynamicSlider libVectorSlider;
  [SerializeField]
  private SimplePopUpShowerWithUpdate partyPopUp;
  [SerializeField]
  private GameObject relationsSliderSystem;
  [SerializeField]
  private GameObject foreignPolicyVectorSliderSystem;
  [SerializeField]
  private GameObject libVectorSliderSystem;
  [SerializeField]
  private GameObject stabilitySliderSystem;
  private Countries selectedCountry = Countries.Abkhazia;
  private int selectedButtonsType;
  private int selectedButtonsType2;
  [SerializeField]
  private GameObject[] governmentTypeIcons;
  [SerializeField]
  private List<GameObject> diplomacyIcons;
  [SerializeField]
  private Sprite[] diplomacyIconsSprites;
  [SerializeField]
  private Scrollbar diplomacyButtonsScrollbar;
  private List<(int, DiplomacyButtonDrawInfo)> buttonsToDisplay = new List<(int, DiplomacyButtonDrawInfo)>();
  [SerializeField]
  private SimpleWindowHandler leftPanelHandler;

  public void Close()
  {
    this.mapController.OnClick();
    this.leftPanelHandler.Close();
  }

  public void Show(Countries country)
  {
    if (this.selectedCountry != country)
    {
      this.ResetScrollBar();
      this.selectedCountry = country;
    }
    this.leftPanelHandler.Open();
    this.Repaint();
  }

  private void ResetScrollBar() => this.diplomacyButtonsScrollbar.value = 1f;

  public void ChangeSelectedButtonsType(int newType)
  {
    this.selectedButtonsType = newType;
    this.RepaintButtons();
    this.ResetScrollBar();
  }

  public void ChangeSelectedButtonsType2(int newType2)
  {
    this.selectedButtonsType2 = newType2;
    this.RepaintButtons();
    this.ResetScrollBar();
  }

  public void ButtonPress(int id)
  {
    DiplomacyButtonsManager.inst.DoButton(GameStateManager.inst.GameState, this.selectedCountry, id);
    this.windowController.Repaint(true);
  }

  private void RepaintButtons()
  {
    Backend.Gamedesign.DiplomacyButtonType? actionType = new Backend.Gamedesign.DiplomacyButtonType?();
    if (this.selectedButtonsType2 == 1)
      actionType = new Backend.Gamedesign.DiplomacyButtonType?(Backend.Gamedesign.DiplomacyButtonType.OneTimeButton);
    else if (this.selectedButtonsType2 == 2)
      actionType = new Backend.Gamedesign.DiplomacyButtonType?(Backend.Gamedesign.DiplomacyButtonType.CheckButton);
    DiplomacyButtonsManager.inst.GetButtonsForCountry(GameStateManager.inst.GameState, this.selectedCountry, this.buttonsToDisplay, (DiplomacyButtonDrawInfo.DiplomacyButtonType) this.selectedButtonsType, actionType);
    this.buttonsToDisplay = this.buttonsToDisplay.OrderByDescending<(int, DiplomacyButtonDrawInfo), bool>((Func<(int, DiplomacyButtonDrawInfo), bool>) (x => x.Item2.isActive)).OrderByDescending<(int, DiplomacyButtonDrawInfo), bool>((Func<(int, DiplomacyButtonDrawInfo), bool>) (x => string.IsNullOrEmpty(x.Item2.conditionsText))).ThenByDescending<(int, DiplomacyButtonDrawInfo), bool>((Func<(int, DiplomacyButtonDrawInfo), bool>) (x => x.Item2.conditionsMet)).ToList<(int, DiplomacyButtonDrawInfo)>();
    Frontend.Utils.Utils.PopulateList(this.diplomacyButtons, this.buttonsToDisplay.Count);
    int index;
    for (index = 0; index < this.buttonsToDisplay.Count; ++index)
    {
      (int, DiplomacyButtonDrawInfo) currentDrawInfo = this.buttonsToDisplay[index];
      GameObject diplomacyButton = this.diplomacyButtons[index];
      diplomacyButton.transform.localPosition = new Vector3(diplomacyButton.transform.localPosition.x, diplomacyButton.transform.localPosition.y, 0.0f);
      diplomacyButton.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text = currentDrawInfo.Item2.buttonName;
      diplomacyButton.transform.GetChild(0).GetComponent<Image>().color = new Color(currentDrawInfo.Item2.isActive ? 1f : 0.0f, 1f, 1f, 1f);
      diplomacyButton.transform.GetChild(0).GetComponent<Button>().interactable = currentDrawInfo.Item2.isActive;
      diplomacyButton.transform.GetChild(0).GetComponent<Button>().onClick.RemoveAllListeners();
      diplomacyButton.transform.GetChild(0).GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.ButtonPress(currentDrawInfo.Item1)));
      diplomacyButton.transform.GetChild(0).GetComponent<Button>().onClick.AddListener(new UnityAction(diplomacyButton.transform.GetChild(0).GetComponent<SimplePopUpShowerWithUpdate>().Hide));
      diplomacyButton.transform.GetChild(0).GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(currentDrawInfo.Item2.buttonDescription, currentDrawInfo.Item2.buttonName);
      GameObject gameObject1 = diplomacyButton.transform.GetChild(1).gameObject;
      GameObject gameObject2 = diplomacyButton.transform.GetChild(2).gameObject;
      SimplePopUpShowerWithUpdate component1 = gameObject1.GetComponent<SimplePopUpShowerWithUpdate>();
      SimplePopUpShowerWithUpdate component2 = gameObject2.GetComponent<SimplePopUpShowerWithUpdate>();
      if (string.IsNullOrEmpty(currentDrawInfo.Item2.conditionsText))
      {
        gameObject1.SetActive(false);
        gameObject2.SetActive(false);
      }
      else if (currentDrawInfo.Item2.conditionsMet)
      {
        gameObject1.SetActive(true);
        gameObject2.SetActive(false);
        component1.ChangeText(currentDrawInfo.Item2.conditionsText, string.Empty);
      }
      else
      {
        gameObject1.SetActive(false);
        gameObject2.SetActive(true);
        component2.ChangeText(currentDrawInfo.Item2.conditionsText, string.Empty);
      }
      diplomacyButton.SetActive(true);
    }
    for (; index < this.diplomacyButtons.Count; ++index)
      this.diplomacyButtons[index].SetActive(false);
  }

  private void RepaintIcons()
  {
    List<int> activeIconsForCountry = DiplomacyIconsManager.inst.GetActiveIconsForCountry(GameStateManager.inst.GameState, this.selectedCountry);
    Frontend.Utils.Utils.PopulateList(this.diplomacyIcons, activeIconsForCountry.Count);
    int index = 0;
    foreach (int Id in activeIconsForCountry)
    {
      GameObject diplomacyIcon = this.diplomacyIcons[index];
      diplomacyIcon.SetActive(true);
      diplomacyIcon.transform.localPosition = new Vector3(diplomacyIcon.transform.localPosition.x, diplomacyIcon.transform.localPosition.y, 0.0f);
      string str = $"<color=blue>{LanguageManager.inst["icon_desc", "icon_infl"]}</color>\n<color=red>{LanguageManager.inst["icon_desc", "icon26"]}.</color>";
      Image component1 = diplomacyIcon.GetComponent<Image>();
      SimplePopUpShowerWithUpdate component2 = diplomacyIcon.GetComponent<SimplePopUpShowerWithUpdate>();
      DiplomacyIconDrawInfo drawInfo = DiplomacyIconsManager.inst.GetDrawInfo(GameStateManager.inst.GameState, this.selectedCountry, Id);
      Sprite diplomacyIconsSprite = this.diplomacyIconsSprites[drawInfo.iconId];
      component1.sprite = diplomacyIconsSprite;
      component2.ChangeText(!string.IsNullOrEmpty(drawInfo.description) ? drawInfo.description : str, drawInfo.header);
      ++index;
    }
    for (; index < this.diplomacyIcons.Count; ++index)
      this.diplomacyIcons[index].SetActive(false);
  }

  public void Repaint()
  {
    if (!this.gameObject.activeSelf)
      return;
    GameState gameState = GameStateManager.inst.GameState;
    Country country = gameState.countries[this.selectedCountry];
    this.header.text = CountryUtils.GetCountryName(gameState, this.selectedCountry);
    this.systemPopUp.ChangeText(GovernmentTypesManager.inst.GetDescription(this.selectedCountry, gameState), LanguageManager.inst["government_type", country.governmentType.ToString()]);
    CountryUtils.MakeBoundaryForCountry(gameState, this.selectedCountry);
    if (this.selectedCountry == gameState.playerCountry)
    {
      int message = CountryUtils.GetBooleanSliderForPlayerCountry(gameState, gameState.playerCountry) ? 1 : 0;
      this.relationsSliderSystem.SetActive(false);
      this.foreignPolicyVectorSliderSystem.SetActive(false);
      this.libVectorSliderSystem.SetActive(false);
      this.stabilitySliderSystem.SetActive(false);
      Debug.Log((object) (bool) message);
      if (message != 0)
      {
        IEnumerable<KeyValuePair<Countries, Country>> source = gameState.countries.Where<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, bool>) (c =>
        {
          if (!c.Value.activeInGame || c.Value.puppetType >= Country.PuppetType.PuppetOtherState)
            return false;
          Countries? puppetOf = c.Value.puppetOf;
          Countries playerCountry = gameState.playerCountry;
          return puppetOf.GetValueOrDefault() == playerCountry & puppetOf.HasValue;
        }));
        float num1 = source.Average<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, float>) (c => c.Value.RelationshipWithPlayer));
        float num2 = source.Average<KeyValuePair<Countries, Country>>((Func<KeyValuePair<Countries, Country>, float>) (c => c.Value.RelationshipWithPlayer));
        this.relationsSlider.value = num1;
        this.foreignPolicyVectorSlider.value = num2;
        this.relationsSliderSystem.SetActive(true);
        this.foreignPolicyVectorSliderSystem.SetActive(true);
        this.relationsSliderSystem.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText($"{LanguageManager.inst["map_left_panel_ui", "relations"]}: {num1:0.##}", (string) null);
        this.foreignPolicyVectorSliderSystem.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText($"{LanguageManager.inst["map_left_panel_ui", "foreign_vector"]}: {num2:0.##}", (string) null);
      }
    }
    else
    {
      if (CountryUtils.ShouldRelationsBeDisplayed(gameState, this.selectedCountry))
      {
        this.relationsSliderSystem.SetActive(true);
        this.relationsSlider.value = country.RelationshipWithPlayer;
        string relationsDescription = CountryUtils.GetRelationsDescription(gameState, this.selectedCountry);
        float num3 = 0.0f;
        if (gameState.gameStateHistory.lastRelationsValuesChangesSources.ContainsKey(this.selectedCountry))
        {
          foreach (KeyValuePair<StatisticImpactSourceType, float> keyValuePair in gameState.gameStateHistory.lastRelationsValuesChangesSources[this.selectedCountry])
            num3 += (float) Math.Round((double) keyValuePair.Value, 2);
        }
        float num4 = (float) Math.Round((double) num3, 2);
        if (relationsDescription == null)
          this.relationsSliderSystem.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText($"{LanguageManager.inst["map_left_panel_ui", "relations"]}: {gameState.countries[this.selectedCountry].RelationshipWithPlayer:0.##} ({num4:+0.##;-0.##})", (string) null);
        else
          this.relationsSliderSystem.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(relationsDescription, $"{LanguageManager.inst["map_left_panel_ui", "relations"]}: {gameState.countries[this.selectedCountry].RelationshipWithPlayer:0.##} ({num4:+0.##;-0.##})");
      }
      else
        this.relationsSliderSystem.SetActive(false);
      if (CountryUtils.ShouldStabilityBeDisplated(gameState, this.selectedCountry))
      {
        this.stabilitySliderSystem.SetActive(true);
        this.stabilitySlider.value = country.Stability;
        (string header, string text) stabilityDescription = CountryUtils.GetStabilityDescription(gameState, this.selectedCountry);
        this.stabilitySliderSystem.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(stabilityDescription.text, stabilityDescription.header);
      }
      else
        this.stabilitySliderSystem.SetActive(false);
      if (CountryUtils.ShouldLibVectorBeDisplayed(gameState, this.selectedCountry))
      {
        this.foreignPolicyVectorSliderSystem.SetActive(false);
        this.libVectorSliderSystem.SetActive(true);
        this.libVectorSlider.value = country.LiberalizationVector;
        float num5 = 0.0f;
        if (gameState.gameStateHistory.lastLiberalizationVectorValuesChangesSources.ContainsKey(this.selectedCountry))
        {
          foreach (KeyValuePair<StatisticImpactSourceType, float> keyValuePair in gameState.gameStateHistory.lastLiberalizationVectorValuesChangesSources[this.selectedCountry])
            num5 += (float) Math.Round((double) keyValuePair.Value, 2);
        }
        string vectorDescription = CountryUtils.GetLibVectorDescription(gameState, this.selectedCountry);
        float num6 = (float) Math.Round((double) num5, 2);
        if (vectorDescription == null)
          this.libVectorSliderSystem.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText($"{LanguageManager.inst["map_left_panel_ui", "lib_vector"]}: {gameState.countries[this.selectedCountry].LiberalizationVector:0.##} ({num6:+0.##;-0.##})", (string) null);
        else
          this.libVectorSliderSystem.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(vectorDescription, $"{LanguageManager.inst["map_left_panel_ui", "lib_vector"]}: {gameState.countries[this.selectedCountry].LiberalizationVector:0.##} ({num6:+0.##;-0.##})");
      }
      else
      {
        this.foreignPolicyVectorSliderSystem.SetActive(true);
        this.libVectorSliderSystem.SetActive(false);
        this.foreignPolicyVectorSlider.value = country.ForeignPolicyVector;
        float num7 = 0.0f;
        if (gameState.gameStateHistory.lastDiplomacyVectorValuesChangesSources.ContainsKey(this.selectedCountry))
        {
          foreach (KeyValuePair<StatisticImpactSourceType, float> keyValuePair in gameState.gameStateHistory.lastDiplomacyVectorValuesChangesSources[this.selectedCountry])
            num7 += (float) Math.Round((double) keyValuePair.Value, 2);
        }
        float num8 = (float) Math.Round((double) num7, 2);
        string vectorDescription = CountryUtils.GetDiplomacyVectorDescription(gameState, this.selectedCountry);
        if (vectorDescription == null)
          this.foreignPolicyVectorSliderSystem.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText($"{LanguageManager.inst["map_left_panel_ui", "foreign_vector"]}: {gameState.countries[this.selectedCountry].ForeignPolicyVector:0.##} ({num8:+0.##;-0.##})", (string) null);
        else
          this.foreignPolicyVectorSliderSystem.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(vectorDescription, $"{LanguageManager.inst["map_left_panel_ui", "foreign_vector"]}: {gameState.countries[this.selectedCountry].ForeignPolicyVector:0.##} ({num8:+0.##;-0.##})");
      }
    }
    this.RepaintIcons();
    for (int index = 0; index < this.governmentTypeIcons.Length; ++index)
      this.governmentTypeIcons[index].SetActive((Country.GovernmentType) index == country.governmentType.Value);
    this.governmentType.text = LanguageManager.inst["government_type", country.governmentType.Value.ToString()];
    (string, string) partyName = CountryUtils.GetPartyName(gameState, this.selectedCountry, country.rulingPartyName);
    this.rulingParty.text = partyName.Item1;
    this.partyPopUp.ChangeText(partyName.Item2, partyName.Item1);
    this.RepaintButtons();
  }
}
