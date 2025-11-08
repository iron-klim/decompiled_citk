using Backend.Managers;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Settings;

public class SettingsModController : MonoBehaviour
{
  [SerializeField]
  private GameObject currentModSystem;
  [SerializeField]
  private TextMeshProUGUI currentTitle;
  [SerializeField]
  private TextMeshProUGUI currentDesc;
  [SerializeField]
  private Image currentImage;
  [SerializeField]
  private List<GameObject> modsList = new List<GameObject>();
  private string highlightedModId = string.Empty;

  private void Repaint()
  {
    if (ModsManager.inst.ModsList.Count<ModsManager.ListedMod>() == 0)
      this.modsList.First<GameObject>().SetActive(false);
    foreach (var data in this.modsList.Zip(ModsManager.inst.ModsList, (obj, info) => new
    {
      obj = obj,
      info = ModsManager.inst.GetModInfo(info.id),
      isLoaded = info.isLoaded
    }))
    {
      var pair = data;
      pair.obj.GetComponent<Button>().onClick.RemoveAllListeners();
      pair.obj.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.HighlightMod(pair.info.modInfo.id)));
      pair.obj.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = pair.info.modInfo.displayedName;
      pair.obj.transform.GetChild(1).gameObject.SetActive(!pair.isLoaded);
      pair.obj.transform.GetChild(2).gameObject.SetActive(pair.isLoaded);
      pair.obj.transform.GetChild(1).GetComponent<Button>().onClick.RemoveAllListeners();
      pair.obj.transform.GetChild(1).GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.EnableMod(pair.info.modInfo.id)));
      pair.obj.transform.GetChild(2).GetComponent<Button>().onClick.RemoveAllListeners();
      pair.obj.transform.GetChild(2).GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.DisableMod(pair.info.modInfo.id)));
      pair.obj.transform.GetChild(3).GetComponent<Button>().onClick.RemoveAllListeners();
      pair.obj.transform.GetChild(3).GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.ModDown(pair.info.modInfo.id)));
      pair.obj.transform.GetChild(4).GetComponent<Button>().onClick.RemoveAllListeners();
      pair.obj.transform.GetChild(4).GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.ModUp(pair.info.modInfo.id)));
    }
    if (string.IsNullOrEmpty(this.highlightedModId))
    {
      this.currentModSystem.SetActive(false);
    }
    else
    {
      this.currentModSystem.SetActive(true);
      ModsManager.ModEntry modInfo = ModsManager.inst.GetModInfo(this.highlightedModId);
      this.currentTitle.text = modInfo.modInfo.displayedName;
      this.currentDesc.text = modInfo.modInfo.description;
      this.currentImage.sprite = modInfo.icon;
    }
  }

  private void ModUp(string id)
  {
    ModsManager.inst.ChangeModPosition(id, true);
    this.Repaint();
  }

  private void ModDown(string id)
  {
    ModsManager.inst.ChangeModPosition(id, false);
    this.Repaint();
  }

  public void HighlightMod(string id)
  {
    this.highlightedModId = id;
    this.Repaint();
  }

  public void DisableMod(string id)
  {
    ModsManager.inst.ChangeModStatus(id, false);
    this.Repaint();
  }

  public void EnableMod(string id)
  {
    ModsManager.inst.ChangeModStatus(id, true);
    this.Repaint();
  }

  private void Start()
  {
    Frontend.Utils.Utils.PopulateList(this.modsList, ModsManager.inst.ModsList.Count<ModsManager.ListedMod>());
    this.Repaint();
  }
}
