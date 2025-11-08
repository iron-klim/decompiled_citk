using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.MapWindow;
using Frontend.PoliticalCoordinates;
using Frontend.SceneLoadManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Frontend.SaveLoad;

public class SaveLoadWindowManager : MonoBehaviour
{
  [SerializeField]
  private PoliticalCoordinatesController politicalCoordinatesController;
  [SerializeField]
  private GameObject confirmationWindow;
  [SerializeField]
  private TextMeshProUGUI confirmationText;
  [SerializeField]
  private GameObject confirmationInputField;
  [SerializeField]
  private Button confirmationButton;
  [SerializeField]
  private TextMeshProUGUI desc;
  [SerializeField]
  private TextMeshProUGUI header;
  [SerializeField]
  private GameObject lastHeroIcon;
  [SerializeField]
  private GameObject LoadButton;
  [SerializeField]
  private GameObject SaveButton;
  [SerializeField]
  private GameObject RewriteButton;
  [SerializeField]
  private GameObject DeleteAllButton;
  [SerializeField]
  private GameObject RenameButton;
  [SerializeField]
  private List<GameObject> saveObjectsPool = new List<GameObject>();
  private Guid selectedSave = Guid.Empty;

  private bool CanCreateSaves => SceneLoadManager.inst.PreviousScene != 1;

  private bool CurrentGameIsLastHero
  {
    get => this.CanCreateSaves && GameStateManager.inst.GameState.lastHeroMode;
  }

  private void Awake() => this.Repaint();

  private void PopulateObjectsPool(int count)
  {
    if (this.saveObjectsPool.Count >= count)
      return;
    while (count > this.saveObjectsPool.Count)
      this.saveObjectsPool.Add(UnityEngine.Object.Instantiate<GameObject>(this.saveObjectsPool[0], this.saveObjectsPool[0].transform.parent));
  }

  private void Repaint()
  {
    List<SaveLoadManager.SaveMeta> list = SaveLoadManager.inst.Saves.OrderByDescending<SaveLoadManager.SaveMeta, DateTime>((Func<SaveLoadManager.SaveMeta, DateTime>) (x => x.saveTime)).ToList<SaveLoadManager.SaveMeta>();
    this.politicalCoordinatesController.HidePlayerIcon();
    if (this.CanCreateSaves)
      this.politicalCoordinatesController.PlacePlayerIcon(CountryUtils.GetPlayersLeftism(GameStateManager.inst.GameState, GameStateManager.inst.GameRules), CountryUtils.GetPlayersAuthism(GameStateManager.inst.GameState, GameStateManager.inst.GameRules));
    this.LoadButton.SetActive(this.selectedSave != Guid.Empty && VersionManager.inst.IsCompatibleVersion(SaveLoadManager.inst.GetMetaData(this.selectedSave).gameVersion));
    this.SaveButton.SetActive(this.selectedSave == Guid.Empty && this.CanCreateSaves);
    this.RewriteButton.SetActive(this.selectedSave != Guid.Empty && this.CanCreateSaves && (!this.CurrentGameIsLastHero && !SaveLoadManager.inst.GetMetaData(this.selectedSave).lastHeroMode || SaveLoadManager.inst.GetMetaData(this.selectedSave).lastHeroMode && SaveLoadManager.inst.GetMetaData(this.selectedSave).guid == GameStateManager.inst.GameState.guid));
    this.RenameButton.SetActive(this.selectedSave != Guid.Empty);
    this.DeleteAllButton.SetActive(this.selectedSave == Guid.Empty);
    this.PopulateObjectsPool(list.Count);
    int index = 0;
    foreach (SaveLoadManager.SaveMeta saveMeta in list)
    {
      GameObject gameObject = this.saveObjectsPool[index];
      gameObject.SetActive(true);
      gameObject.GetComponent<SaveLocalManager>().guid = saveMeta.guid;
      gameObject.GetComponent<Button>().interactable = saveMeta.guid != this.selectedSave;
      gameObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = saveMeta.name;
      gameObject.transform.GetChild(1).gameObject.SetActive(saveMeta.lastHeroMode);
      ++index;
    }
    for (; index < this.saveObjectsPool.Count; ++index)
      this.saveObjectsPool[index].SetActive(false);
    if (Guid.Empty == this.selectedSave)
    {
      this.header.text = string.Empty;
      this.desc.text = string.Empty;
      this.lastHeroIcon.SetActive(false);
    }
    else
    {
      SaveLoadManager.SaveMeta metaData = SaveLoadManager.inst.GetMetaData(this.selectedSave);
      this.header.text = metaData.name;
      StringBuilder stringBuilder = new StringBuilder();
      stringBuilder.Append(LanguageManager.inst["ui", "version"]);
      stringBuilder.Append(": ");
      if (VersionManager.inst.IsCompatibleVersion(metaData.gameVersion))
        stringBuilder.AppendLine($"<color=#006400>{metaData.gameVersion}</color>");
      else
        stringBuilder.AppendLine($"<color=#EA6144>{metaData.gameVersion}</color>");
      stringBuilder.Append(LanguageManager.inst["ui", "ruler_name"]);
      stringBuilder.Append(": ");
      if (metaData.character == Characters.CustomCharacter && metaData.customCharacterName != null)
        stringBuilder.AppendLine(metaData.customCharacterName);
      else
        stringBuilder.AppendLine(LanguageManager.inst["politics_names", $"pol{(int) metaData.character}"]);
      stringBuilder.Append(LanguageManager.inst["ui", "date"]);
      stringBuilder.Append(": ");
      stringBuilder.AppendLine(metaData.gameTime.ToShortDateString());
      stringBuilder.Append(LanguageManager.inst["ui", "real_date"]);
      stringBuilder.Append(": ");
      stringBuilder.AppendLine(metaData.saveTime.ToString());
      stringBuilder.Append(LanguageManager.inst["ui", "difficulty"]);
      stringBuilder.Append(": ");
      stringBuilder.AppendLine(LanguageManager.inst["gamestart", $"diff{(int) metaData.difficulty}m"]);
      if (metaData.lastHeroMode)
        stringBuilder.Append(LanguageManager.inst["gamestart", "last_hero"]);
      this.desc.text = stringBuilder.ToString();
      this.lastHeroIcon.SetActive(metaData.lastHeroMode);
      this.politicalCoordinatesController.PlacePlayerIcon(metaData.leftism, metaData.authoritarianism);
    }
  }

  public void ConfirmSaveDeletion()
  {
    SaveLoadManager.inst.Delete(this.selectedSave);
    this.selectedSave = Guid.Empty;
    this.Repaint();
    this.confirmationWindow.SetActive(false);
  }

  public void ConfirmAllSavesDeletion()
  {
    SaveLoadManager.inst.DeleteAll();
    this.selectedSave = Guid.Empty;
    this.Repaint();
    this.confirmationWindow.SetActive(false);
  }

  public void ConfirmSaveRename()
  {
    string text = this.confirmationInputField.GetComponent<TMP_InputField>().text;
    if (SaveLoadManager.inst.CheckNameAvaliability(text))
    {
      SaveLoadManager.inst.Rename(this.selectedSave, text);
      this.selectedSave = Guid.Empty;
      this.Repaint();
      this.confirmationWindow.SetActive(false);
    }
    else
      MessageManager.inst.AddMessage(new MessageManager.Message(LanguageManager.inst["system", "save_already_exists"]));
  }

  public void ConfirmSaveCreation()
  {
    string text = this.confirmationInputField.GetComponent<TMP_InputField>().text;
    if (!SaveLoadManager.inst.CheckNameAvaliability(text))
      MessageManager.inst.AddMessage(new MessageManager.Message(LanguageManager.inst["system", "save_already_exists"], LanguageManager.inst["system", "save_error"]));
    else if (!SaveLoadManager.inst.CheckNameCorrectness(text))
    {
      MessageManager.inst.AddMessage(new MessageManager.Message(LanguageManager.inst["system", "save_name_not_correct"], LanguageManager.inst["system", "save_error"]));
    }
    else
    {
      if (this.CurrentGameIsLastHero)
        SaveLoadManager.inst.Delete(GameStateManager.inst.GameState.guid);
      SaveLoadManager.inst.Save(GameStateManager.inst.GameState, text);
      this.selectedSave = Guid.Empty;
      this.Repaint();
      this.confirmationWindow.SetActive(false);
    }
  }

  public void ConfirmSaveRewrite()
  {
    SaveLoadManager.inst.Rewrite(this.selectedSave, GameStateManager.inst.GameState);
    this.selectedSave = Guid.Empty;
    this.Repaint();
    this.confirmationWindow.SetActive(false);
  }

  public void CloseConfirmationWindow()
  {
    this.confirmationWindow.SetActive(false);
    this.selectedSave = Guid.Empty;
    this.Repaint();
  }

  public void Rename()
  {
    SaveLoadManager.SaveMeta metaData = SaveLoadManager.inst.GetMetaData(this.selectedSave);
    this.confirmationInputField.SetActive(true);
    this.confirmationInputField.GetComponent<TMP_InputField>().text = metaData.name;
    this.confirmationText.text = string.Format(LanguageManager.inst["ui", "enter_save_new_name"], (object) metaData.name);
    this.confirmationButton.onClick.RemoveAllListeners();
    this.confirmationButton.onClick.AddListener(new UnityAction(this.ConfirmSaveRename));
    this.confirmationWindow.SetActive(true);
  }

  public void DeleteAll()
  {
    this.confirmationInputField.SetActive(false);
    this.confirmationText.text = LanguageManager.inst["ui", "delete_all_confirmation"];
    this.confirmationButton.onClick.RemoveAllListeners();
    this.confirmationButton.onClick.AddListener(new UnityAction(this.ConfirmAllSavesDeletion));
    this.confirmationWindow.SetActive(true);
  }

  public void Create()
  {
    this.confirmationInputField.SetActive(true);
    this.confirmationInputField.GetComponent<TMP_InputField>().text = string.Empty;
    this.confirmationText.text = LanguageManager.inst["ui", "enter_save_name"];
    this.confirmationButton.onClick.RemoveAllListeners();
    this.confirmationButton.onClick.AddListener(new UnityAction(this.ConfirmSaveCreation));
    this.confirmationWindow.SetActive(true);
  }

  public void Rewrite()
  {
    SaveLoadManager.SaveMeta metaData = SaveLoadManager.inst.GetMetaData(this.selectedSave);
    this.confirmationInputField.SetActive(false);
    this.confirmationText.text = string.Format(LanguageManager.inst["ui", "rewrite_confirmation"], (object) metaData.name);
    this.confirmationButton.onClick.RemoveAllListeners();
    this.confirmationButton.onClick.AddListener(new UnityAction(this.ConfirmSaveRewrite));
    this.confirmationWindow.SetActive(true);
  }

  public void LoadSave()
  {
    GameState gameState = SaveLoadManager.inst.LoadSave(this.selectedSave);
    if (gameState == null)
      return;
    MapWindowController.ResetGameSpeed();
    GameStateManager.inst.SetGameState(gameState);
    SceneLoadManager.inst.LoadScene(6, shouldWaitCallBack: true);
  }

  public void DeleteSave(Guid guid)
  {
    this.selectedSave = guid;
    SaveLoadManager.SaveMeta metaData = SaveLoadManager.inst.GetMetaData(this.selectedSave);
    this.confirmationInputField.SetActive(false);
    this.confirmationText.text = string.Format(LanguageManager.inst["ui", "delete_confirmation"], (object) metaData.name);
    this.confirmationButton.onClick.RemoveAllListeners();
    this.confirmationButton.onClick.AddListener(new UnityAction(this.ConfirmSaveDeletion));
    this.confirmationWindow.SetActive(true);
  }

  public void SelectSave(Guid guid)
  {
    this.selectedSave = guid;
    this.Repaint();
  }

  public void DeselectSave() => this.SelectSave(Guid.Empty);
}
