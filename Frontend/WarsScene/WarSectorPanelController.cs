using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.WarButtonsSystem;
using Backend.Gamedesign.WarButtonsSystem.Utils;
using Backend.Gamedesign.WarButtonsSystem.WarButtons;
using Backend.Managers;
using Frontend.ButtonActions;
using Frontend.UIElement.Output;
using Frontend.UpPanel;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Frontend.WarsScene;

public class WarSectorPanelController : MonoBehaviour
{
  [SerializeField]
  private List<GameObject> allyActionButtons;
  [SerializeField]
  private List<GameObject> opponentRegionalActionButtons;
  [SerializeField]
  private List<GameObject> opponentCommonActionButtons;
  [SerializeField]
  private List<GameObject> allyCheckButtons;
  [SerializeField]
  private List<GameObject> opponentRegionalCheckButtons;
  [SerializeField]
  private List<GameObject> opponentCommonCheckButtons;
  [SerializeField]
  private List<GameObject> potentialAdvisors = new List<GameObject>();
  [SerializeField]
  private Image advisorPortrait;
  [SerializeField]
  private TextMeshProUGUI advisorTitle;
  [SerializeField]
  private SimplePopUpShowerWithUpdate advisorDescription;
  [SerializeField]
  private StarsIndicator starsIndicator;
  [SerializeField]
  private UpPanelController upPanelController;
  [SerializeField]
  private WarsSceneController controller;
  [SerializeField]
  private TextMeshProUGUI sectorHeader;
  [SerializeField]
  private TextMeshProUGUI allySideHeader;
  [SerializeField]
  private TextMeshProUGUI opponentSideHeader;
  [SerializeField]
  private GameObject advisorsPanel;
  [SerializeField]
  private GameObject removeAdvisorButton;
  [SerializeField]
  private TextMeshProUGUI allySideMorale;
  [SerializeField]
  private TextMeshProUGUI allySideControl;
  [SerializeField]
  private TextMeshProUGUI allySideSupply;
  [SerializeField]
  private GameObject allySideDirectSupply;
  [SerializeField]
  private GameObject allySideIndustrial;
  [SerializeField]
  private GameObject allySideAgricultural;
  [SerializeField]
  private SimplePopUpShowerWithUpdate allySideSupplyDesc;
  [SerializeField]
  private SimplePopUpShowerWithUpdate allySideMoraleDesc;
  [SerializeField]
  private SimplePopUpShowerWithUpdate allySideControlDesc;
  [SerializeField]
  private TextMeshProUGUI opponentSideMorale;
  [SerializeField]
  private TextMeshProUGUI opponentSideControl;
  [SerializeField]
  private TextMeshProUGUI opponentSideSupply;
  [SerializeField]
  private GameObject opponentSideDirectSupply;
  [SerializeField]
  private GameObject opponentSideIndustrial;
  [SerializeField]
  private GameObject opponentSideAgricultural;
  [SerializeField]
  private SimplePopUpShowerWithUpdate opponentSideSupplyDesc;
  [SerializeField]
  private SimplePopUpShowerWithUpdate opponentSideMoraleDesc;
  [SerializeField]
  private SimplePopUpShowerWithUpdate opponentSideControlDesc;
  private int sectorNumber;

  public void ChangeAdvisor(Characters character)
  {
    WarsUtils.SetWarAdvisor(GameStateManager.inst.GameState, WarsSceneController.currentWar, new Characters?(character));
    this.SwitchAdvisorsPanel(false);
  }

  public void RemoveAdvisor()
  {
    WarsUtils.SetWarAdvisor(GameStateManager.inst.GameState, WarsSceneController.currentWar, new Characters?());
    this.SwitchAdvisorsPanel(false);
  }

  private void RepaintAdvisorsPanel()
  {
    if (!this.advisorsPanel.activeSelf)
      return;
    GameState gameState = GameStateManager.inst.GameState;
    IEnumerable<(bool canBeAppointed, string description, Characters character)> avalibleAdvisors = WarsUtils.GetAvalibleAdvisors(gameState, WarsSceneController.currentWar);
    Frontend.Utils.Utils.PopulateList(this.potentialAdvisors, avalibleAdvisors.Count<(bool, string, Characters)>());
    int index = 0;
    foreach ((bool canBeAppointed, string description, Characters character) tuple in avalibleAdvisors)
    {
      this.potentialAdvisors[index].GetComponent<AdvisorEntity>().Repaint(tuple.character, WarsUtils.GetAdvisorsLevel(gameState, tuple.character), tuple.description, tuple.canBeAppointed, true);
      ++index;
    }
    for (; index < this.potentialAdvisors.Count; ++index)
      this.potentialAdvisors[index].GetComponent<AdvisorEntity>().Repaint(Characters.CustomCharacter, 0, "", false, false);
  }

  private void RepaintAdvisor()
  {
    GameState gameState = GameStateManager.inst.GameState;
    if (gameState.currentWars[WarsSceneController.currentWar].playersAdvisor.HasValue)
    {
      Characters characters = gameState.currentWars[WarsSceneController.currentWar].playersAdvisor.Value;
      this.advisorPortrait.gameObject.SetActive(true);
      this.starsIndicator.gameObject.SetActive(true);
      this.advisorPortrait.sprite = PortraitsManager.inst.GetPortrait(gameState, characters);
      this.advisorTitle.text = $"{LanguageManager.inst["wars_window", "current_advisor"]} : {PoliticUtils.GetPoliticFullName(GameStateManager.inst.GameState, characters)}";
      this.starsIndicator.ChangeValue(WarsUtils.GetAdvisorsLevel(gameState, characters));
      this.removeAdvisorButton.SetActive(true);
      this.advisorDescription.enabled = true;
      this.advisorDescription.ChangeText(WarsUtils.GetAdvisorDescription(gameState, WarsSceneController.currentWar, characters), string.Empty);
    }
    else
    {
      this.advisorPortrait.gameObject.SetActive(false);
      this.starsIndicator.gameObject.SetActive(false);
      this.advisorTitle.text = LanguageManager.inst["wars_window", "no_advisor"];
      this.advisorDescription.enabled = false;
      this.removeAdvisorButton.SetActive(false);
    }
  }

  public void SwitchAdvisorsPanel(bool isActive)
  {
    this.advisorsPanel.SetActive(isActive);
    this.Repaint();
  }

  public void SwitchSector(int sectorNumber)
  {
    this.sectorNumber = sectorNumber;
    this.advisorsPanel.SetActive(false);
    this.Repaint();
  }

  private void RepaintInfo()
  {
    GameState gameState = GameStateManager.inst.GameState;
    GameRules gameRules = GameStateManager.inst.GameRules;
    WarInfo currentWar = gameState.currentWars[WarsSceneController.currentWar];
    WarPhysicalRegionInfo warRegion = gameRules.warRegions[currentWar.region];
    int side1 = currentWar.PlayersSide(gameState).Value;
    int side2 = currentWar.OpponentSide(gameState).Value;
    int controlledBy = currentWar.sectors[this.sectorNumber].ControlledBy;
    this.allySideHeader.text = LanguageManager.inst["war_sides_names", $"war_{WarsSceneController.currentWar.ToString()}_side{side1}"];
    this.allySideAgricultural.SetActive(!currentWar.sectors[this.sectorNumber].wasDestroyed && warRegion.sectorsTypes[this.sectorNumber] == WarPhysicalRegionInfo.RegionType.AgriculturalCenter && WarsUtils.CanReceiveBonusesFromBuildings(gameState, gameRules, side1, WarsSceneController.currentWar, this.sectorNumber));
    (string title, string description) typeIconDescription1 = WarsUtils.GetRegionTypeIconDescription(gameState, WarsSceneController.currentWar, this.sectorNumber, warRegion.sectorsTypes[this.sectorNumber], side1);
    this.allySideAgricultural.transform.GetChild(0).GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(typeIconDescription1.description, typeIconDescription1.title);
    this.allySideIndustrial.SetActive(!currentWar.sectors[this.sectorNumber].wasDestroyed && warRegion.sectorsTypes[this.sectorNumber] == WarPhysicalRegionInfo.RegionType.IndustrialCenter && WarsUtils.CanReceiveBonusesFromBuildings(gameState, gameRules, side1, WarsSceneController.currentWar, this.sectorNumber));
    (string title, string description) typeIconDescription2 = WarsUtils.GetRegionTypeIconDescription(gameState, WarsSceneController.currentWar, this.sectorNumber, warRegion.sectorsTypes[this.sectorNumber], side1);
    this.allySideIndustrial.transform.GetChild(0).GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(typeIconDescription2.description, typeIconDescription2.title);
    float sectorControlChange1 = StatisticUtils.GetLastWarSectorControlChange(gameState, gameRules, WarsSceneController.currentWar, this.sectorNumber, side1);
    float sectorMoraleChange1 = StatisticUtils.GetLastWarSectorMoraleChange(gameState, gameRules, WarsSceneController.currentWar, this.sectorNumber, side1);
    float sectorSupplyChange1 = StatisticUtils.GetLastWarSectorSupplyChange(gameState, gameRules, WarsSceneController.currentWar, this.sectorNumber, side1);
    if ((double) sectorControlChange1 != 0.0)
      this.allySideControlDesc.ChangeText($"{LanguageManager.inst["wars_window", "control"]} ({sectorControlChange1:+#;-#;0})", string.Empty);
    else
      this.allySideControlDesc.ChangeText(LanguageManager.inst["wars_window", "control"], string.Empty);
    if ((double) sectorMoraleChange1 != 0.0)
      this.allySideMoraleDesc.ChangeText($"{LanguageManager.inst["wars_window", "morale"]} ({sectorMoraleChange1:+#;-#;0})", string.Empty);
    else
      this.allySideMoraleDesc.ChangeText(LanguageManager.inst["wars_window", "morale"], string.Empty);
    this.allySideControl.text = $"{currentWar.sectors[this.sectorNumber].ControlBySide(side1)}%";
    this.allySideMorale.text = $"{currentWar.sectors[this.sectorNumber].MoraleBySide(side1)}%";
    (int supplyLevel, string description) supplyAndDescription1 = WarsUtils.GetRegionSupplyAndDescription(gameState, gameRules, side1, WarsSceneController.currentWar, this.sectorNumber);
    this.allySideSupply.text = $"{supplyAndDescription1.supplyLevel}%";
    if ((double) sectorSupplyChange1 != 0.0)
      this.allySideSupplyDesc.ChangeText(supplyAndDescription1.description, $"{LanguageManager.inst["wars_window", "supply_level"]} {sectorSupplyChange1:+#;-#;0}");
    else
      this.allySideSupplyDesc.ChangeText(supplyAndDescription1.description, LanguageManager.inst["wars_window", "supply_level"]);
    this.allySideDirectSupply.SetActive(WarsUtils.HasDirectSupplyForSector(gameState, gameRules, side1, WarsSceneController.currentWar, this.sectorNumber));
    (string title, string description) supplyIconDescription1 = WarsUtils.GetDirectSupplyIconDescription(gameState, WarsSceneController.currentWar, this.sectorNumber, side1);
    this.allySideDirectSupply.transform.GetChild(0).GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(supplyIconDescription1.description, supplyIconDescription1.title);
    this.opponentSideHeader.text = LanguageManager.inst["war_sides_names", $"war_{WarsSceneController.currentWar.ToString()}_side{side2}"];
    this.opponentSideAgricultural.SetActive(!currentWar.sectors[this.sectorNumber].wasDestroyed && warRegion.sectorsTypes[this.sectorNumber] == WarPhysicalRegionInfo.RegionType.AgriculturalCenter && WarsUtils.CanReceiveBonusesFromBuildings(gameState, gameRules, side2, WarsSceneController.currentWar, this.sectorNumber));
    (string title, string description) typeIconDescription3 = WarsUtils.GetRegionTypeIconDescription(gameState, WarsSceneController.currentWar, this.sectorNumber, warRegion.sectorsTypes[this.sectorNumber], side2);
    this.opponentSideAgricultural.transform.GetChild(0).GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(typeIconDescription3.description, typeIconDescription3.title);
    this.opponentSideIndustrial.SetActive(!currentWar.sectors[this.sectorNumber].wasDestroyed && warRegion.sectorsTypes[this.sectorNumber] == WarPhysicalRegionInfo.RegionType.IndustrialCenter && WarsUtils.CanReceiveBonusesFromBuildings(gameState, gameRules, side2, WarsSceneController.currentWar, this.sectorNumber));
    (string title, string description) typeIconDescription4 = WarsUtils.GetRegionTypeIconDescription(gameState, WarsSceneController.currentWar, this.sectorNumber, warRegion.sectorsTypes[this.sectorNumber], side2);
    this.opponentSideIndustrial.transform.GetChild(0).GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(typeIconDescription4.description, typeIconDescription4.title);
    float sectorControlChange2 = StatisticUtils.GetLastWarSectorControlChange(gameState, gameRules, WarsSceneController.currentWar, this.sectorNumber, side2);
    float sectorMoraleChange2 = StatisticUtils.GetLastWarSectorMoraleChange(gameState, gameRules, WarsSceneController.currentWar, this.sectorNumber, side2);
    float sectorSupplyChange2 = StatisticUtils.GetLastWarSectorSupplyChange(gameState, gameRules, WarsSceneController.currentWar, this.sectorNumber, side2);
    if ((double) sectorControlChange2 != 0.0)
      this.opponentSideControlDesc.ChangeText($"{LanguageManager.inst["wars_window", "control"]} ({sectorControlChange2:+#;-#;0})", string.Empty);
    else
      this.opponentSideControlDesc.ChangeText(LanguageManager.inst["wars_window", "control"], string.Empty);
    if ((double) sectorMoraleChange2 != 0.0)
      this.opponentSideMoraleDesc.ChangeText($"{LanguageManager.inst["wars_window", "morale"]} ({sectorMoraleChange2:+#;-#;0})", string.Empty);
    else
      this.opponentSideMoraleDesc.ChangeText(LanguageManager.inst["wars_window", "morale"], string.Empty);
    this.opponentSideControl.text = $"{currentWar.sectors[this.sectorNumber].ControlBySide(side2)}%";
    this.opponentSideMorale.text = $"{currentWar.sectors[this.sectorNumber].MoraleBySide(side2)}%";
    (int supplyLevel, string description) supplyAndDescription2 = WarsUtils.GetRegionSupplyAndDescription(gameState, gameRules, side2, WarsSceneController.currentWar, this.sectorNumber);
    this.opponentSideSupply.text = $"{supplyAndDescription2.supplyLevel}%";
    if ((double) sectorSupplyChange2 != 0.0)
      this.opponentSideSupplyDesc.ChangeText(supplyAndDescription2.description, $"{LanguageManager.inst["wars_window", "supply_level"]} {sectorSupplyChange2:+#;-#;0}");
    else
      this.opponentSideSupplyDesc.ChangeText(supplyAndDescription2.description, LanguageManager.inst["wars_window", "supply_level"]);
    this.opponentSideDirectSupply.SetActive(WarsUtils.HasDirectSupplyForSector(gameState, gameRules, side2, WarsSceneController.currentWar, this.sectorNumber));
    (string title, string description) supplyIconDescription2 = WarsUtils.GetDirectSupplyIconDescription(gameState, WarsSceneController.currentWar, this.sectorNumber, side2);
    this.opponentSideDirectSupply.transform.GetChild(0).GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(supplyIconDescription2.description, supplyIconDescription2.title);
  }

  private void RepaintActionButton(
    GameObject button,
    WarButtonDrawInfo drawInfo,
    WarButtonsTypes warButtonType)
  {
    button.GetComponent<Button>().interactable = drawInfo.canBeActivated;
    button.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(drawInfo.description, drawInfo.title);
    button.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = drawInfo.title;
    button.GetComponent<Button>().onClick.RemoveAllListeners();
    button.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.OnButtonClick(warButtonType)));
  }

  private void RepaintCheckButton(
    GameObject button,
    WarButtonDrawInfo drawInfo,
    WarButtonsTypes warButtonType)
  {
    button.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(drawInfo.description, drawInfo.title);
    button.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = drawInfo.title;
    button.transform.GetChild(0).gameObject.SetActive(!drawInfo.alreadyChecked);
    button.transform.GetChild(1).gameObject.SetActive(drawInfo.alreadyChecked);
    button.transform.GetChild(0).GetComponent<Button>().interactable = drawInfo.canBeActivated;
    button.transform.GetChild(0).GetComponent<Button>().onClick.RemoveAllListeners();
    button.transform.GetChild(0).GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.OnButtonClick(warButtonType)));
    button.transform.GetChild(1).GetComponent<Button>().interactable = drawInfo.canBeActivated;
    button.transform.GetChild(1).GetComponent<Button>().onClick.RemoveAllListeners();
    button.transform.GetChild(1).GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.OnButtonClick(warButtonType)));
  }

  private void RepaintAllyButtons()
  {
    List<(WarButtonsTypes type, WarButtonDrawInfo drawInfo)> displayableButtons = WarButtonsManager.inst.GetDisplayableButtons(GameStateManager.inst.GameState, WarsSceneController.currentWar, this.sectorNumber);
    IOrderedEnumerable<(WarButtonsTypes, WarButtonDrawInfo)> source1 = displayableButtons.Where<(WarButtonsTypes, WarButtonDrawInfo)>((Func<(WarButtonsTypes, WarButtonDrawInfo), bool>) (button => button.drawInfo.buttonPositionType == AbstractWarButton.WarButtonPosition.AllySide && button.drawInfo.buttonDisplayType == AbstractWarButton.WarButtonType.OneTimeButton)).OrderByDescending<(WarButtonsTypes, WarButtonDrawInfo), WarButtonsTypes>((Func<(WarButtonsTypes, WarButtonDrawInfo), WarButtonsTypes>) (button => button.type));
    IOrderedEnumerable<(WarButtonsTypes, WarButtonDrawInfo)> source2 = displayableButtons.Where<(WarButtonsTypes, WarButtonDrawInfo)>((Func<(WarButtonsTypes, WarButtonDrawInfo), bool>) (button => button.drawInfo.buttonPositionType == AbstractWarButton.WarButtonPosition.AllySide && button.drawInfo.buttonDisplayType == AbstractWarButton.WarButtonType.CheckButton)).OrderByDescending<(WarButtonsTypes, WarButtonDrawInfo), WarButtonsTypes>((Func<(WarButtonsTypes, WarButtonDrawInfo), WarButtonsTypes>) (button => button.type));
    int count1 = source1.Count<(WarButtonsTypes, WarButtonDrawInfo)>();
    int count2 = source2.Count<(WarButtonsTypes, WarButtonDrawInfo)>();
    Frontend.Utils.Utils.PopulateList(this.allyActionButtons, count1);
    Frontend.Utils.Utils.PopulateList(this.allyCheckButtons, count2);
    int index1 = this.allyActionButtons.Min<GameObject>((Func<GameObject, int>) (button => button.transform.GetSiblingIndex()));
    int index2 = 0;
    foreach ((WarButtonsTypes, WarButtonDrawInfo) tuple in (IEnumerable<(WarButtonsTypes, WarButtonDrawInfo)>) source1)
    {
      this.allyActionButtons[index2].SetActive(true);
      this.allyActionButtons[index2].transform.SetSiblingIndex(index1);
      this.RepaintActionButton(this.allyActionButtons[index2], tuple.Item2, tuple.Item1);
      ++index2;
    }
    for (; index2 < this.allyActionButtons.Count; ++index2)
      this.allyActionButtons[index2].SetActive(false);
    int index3 = this.allyCheckButtons.Min<GameObject>((Func<GameObject, int>) (button => button.transform.GetSiblingIndex()));
    int index4 = 0;
    foreach ((WarButtonsTypes, WarButtonDrawInfo) tuple in (IEnumerable<(WarButtonsTypes, WarButtonDrawInfo)>) source2)
    {
      this.allyCheckButtons[index4].SetActive(true);
      this.allyCheckButtons[index4].transform.SetSiblingIndex(index3);
      this.RepaintCheckButton(this.allyCheckButtons[index4], tuple.Item2, tuple.Item1);
      ++index4;
    }
    for (; index4 < this.allyCheckButtons.Count; ++index4)
      this.allyCheckButtons[index4].SetActive(false);
  }

  private void RepaintOpponentButtons()
  {
    List<(WarButtonsTypes type, WarButtonDrawInfo drawInfo)> displayableButtons = WarButtonsManager.inst.GetDisplayableButtons(GameStateManager.inst.GameState, WarsSceneController.currentWar, this.sectorNumber);
    IOrderedEnumerable<(WarButtonsTypes, WarButtonDrawInfo)> source1 = displayableButtons.Where<(WarButtonsTypes, WarButtonDrawInfo)>((Func<(WarButtonsTypes, WarButtonDrawInfo), bool>) (button => button.drawInfo.buttonPositionType == AbstractWarButton.WarButtonPosition.OpponentSide && button.drawInfo.buttonDisplayType == AbstractWarButton.WarButtonType.OneTimeButton)).OrderByDescending<(WarButtonsTypes, WarButtonDrawInfo), WarButtonsTypes>((Func<(WarButtonsTypes, WarButtonDrawInfo), WarButtonsTypes>) (button => button.type));
    IOrderedEnumerable<(WarButtonsTypes, WarButtonDrawInfo)> source2 = displayableButtons.Where<(WarButtonsTypes, WarButtonDrawInfo)>((Func<(WarButtonsTypes, WarButtonDrawInfo), bool>) (button => button.drawInfo.buttonPositionType == AbstractWarButton.WarButtonPosition.OpponentSide && button.drawInfo.buttonDisplayType == AbstractWarButton.WarButtonType.CheckButton)).OrderByDescending<(WarButtonsTypes, WarButtonDrawInfo), WarButtonsTypes>((Func<(WarButtonsTypes, WarButtonDrawInfo), WarButtonsTypes>) (button => button.type));
    IEnumerable<(WarButtonsTypes, WarButtonDrawInfo)> source3 = source1.Where<(WarButtonsTypes, WarButtonDrawInfo)>((Func<(WarButtonsTypes, WarButtonDrawInfo), bool>) (b => b.drawInfo.buttonScope == AbstractWarButton.WarButtonScope.Sector));
    IEnumerable<(WarButtonsTypes, WarButtonDrawInfo)> source4 = source1.Where<(WarButtonsTypes, WarButtonDrawInfo)>((Func<(WarButtonsTypes, WarButtonDrawInfo), bool>) (b => b.drawInfo.buttonScope == AbstractWarButton.WarButtonScope.War));
    IEnumerable<(WarButtonsTypes, WarButtonDrawInfo)> source5 = source2.Where<(WarButtonsTypes, WarButtonDrawInfo)>((Func<(WarButtonsTypes, WarButtonDrawInfo), bool>) (b => b.drawInfo.buttonScope == AbstractWarButton.WarButtonScope.Sector));
    IEnumerable<(WarButtonsTypes, WarButtonDrawInfo)> source6 = source2.Where<(WarButtonsTypes, WarButtonDrawInfo)>((Func<(WarButtonsTypes, WarButtonDrawInfo), bool>) (b => b.drawInfo.buttonScope == AbstractWarButton.WarButtonScope.War));
    Frontend.Utils.Utils.PopulateList(this.opponentRegionalActionButtons, source3.Count<(WarButtonsTypes, WarButtonDrawInfo)>());
    Frontend.Utils.Utils.PopulateList(this.opponentCommonActionButtons, source4.Count<(WarButtonsTypes, WarButtonDrawInfo)>());
    Frontend.Utils.Utils.PopulateList(this.opponentRegionalCheckButtons, source5.Count<(WarButtonsTypes, WarButtonDrawInfo)>());
    Frontend.Utils.Utils.PopulateList(this.opponentCommonCheckButtons, source6.Count<(WarButtonsTypes, WarButtonDrawInfo)>());
    int index1 = this.opponentRegionalActionButtons.Min<GameObject>((Func<GameObject, int>) (button => button.transform.GetSiblingIndex()));
    int index2 = 0;
    foreach ((WarButtonsTypes, WarButtonDrawInfo) tuple in source3)
    {
      this.opponentRegionalActionButtons[index2].SetActive(true);
      this.opponentRegionalActionButtons[index2].transform.SetSiblingIndex(index1);
      this.RepaintActionButton(this.opponentRegionalActionButtons[index2], tuple.Item2, tuple.Item1);
      ++index2;
    }
    for (; index2 < this.opponentRegionalActionButtons.Count; ++index2)
      this.opponentRegionalActionButtons[index2].SetActive(false);
    int index3 = this.opponentCommonActionButtons.Min<GameObject>((Func<GameObject, int>) (button => button.transform.GetSiblingIndex()));
    int index4 = 0;
    foreach ((WarButtonsTypes, WarButtonDrawInfo) tuple in source4)
    {
      this.opponentCommonActionButtons[index4].SetActive(true);
      this.opponentCommonActionButtons[index4].transform.SetSiblingIndex(index3);
      this.RepaintActionButton(this.opponentCommonActionButtons[index4], tuple.Item2, tuple.Item1);
      ++index4;
    }
    for (; index4 < this.opponentCommonActionButtons.Count; ++index4)
      this.opponentCommonActionButtons[index4].SetActive(false);
    int index5 = this.opponentRegionalCheckButtons.Min<GameObject>((Func<GameObject, int>) (button => button.transform.GetSiblingIndex()));
    int index6 = 0;
    foreach ((WarButtonsTypes, WarButtonDrawInfo) tuple in source5)
    {
      this.opponentRegionalCheckButtons[index6].SetActive(true);
      this.opponentRegionalCheckButtons[index6].transform.SetSiblingIndex(index5);
      this.RepaintCheckButton(this.opponentRegionalCheckButtons[index6], tuple.Item2, tuple.Item1);
      ++index6;
    }
    for (; index6 < this.opponentRegionalCheckButtons.Count; ++index6)
      this.opponentRegionalCheckButtons[index6].SetActive(false);
    int index7 = this.opponentCommonCheckButtons.Min<GameObject>((Func<GameObject, int>) (button => button.transform.GetSiblingIndex()));
    int index8 = 0;
    foreach ((WarButtonsTypes, WarButtonDrawInfo) tuple in source6)
    {
      this.opponentCommonCheckButtons[index8].SetActive(true);
      this.opponentCommonCheckButtons[index8].transform.SetSiblingIndex(index7);
      this.RepaintCheckButton(this.opponentCommonCheckButtons[index8], tuple.Item2, tuple.Item1);
      ++index8;
    }
    for (; index8 < this.opponentCommonCheckButtons.Count; ++index8)
      this.opponentCommonCheckButtons[index8].SetActive(false);
  }

  public void OnButtonClick(WarButtonsTypes warButtonType)
  {
    WarButtonsManager.inst.GetButton(warButtonType).ProcessPress(GameStateManager.inst.GameState, WarsSceneController.currentWar, this.sectorNumber);
    this.Repaint();
  }

  private void Repaint()
  {
    this.RepaintInfo();
    this.RepaintAdvisor();
    this.RepaintAdvisorsPanel();
    this.RepaintAllyButtons();
    this.RepaintOpponentButtons();
    this.sectorHeader.text = LanguageManager.inst["warSectorNames", $"War{WarsSceneController.currentWar.ToString()}Sector{this.sectorNumber}"];
    this.upPanelController.Repaint();
  }
}
