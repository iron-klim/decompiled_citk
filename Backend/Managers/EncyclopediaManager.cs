using Backend.Interfaces;
using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#nullable disable
namespace Backend.Managers;

public class EncyclopediaManager : MonoBehaviour, IInitializable
{
  public static EncyclopediaManager inst;
  private Dictionary<string, List<string>> sections;
  [SerializeField]
  private GameObject subSectionDropdownList;
  [SerializeField]
  private List<GameObject> sectionsObjs = new List<GameObject>();
  [SerializeField]
  private List<GameObject> subSectionsObjs = new List<GameObject>();
  [SerializeField]
  private TextMeshProUGUI mainText;
  [SerializeField]
  private TextMeshProUGUI sectionName;
  [SerializeField]
  private TextMeshProUGUI subsectionName;
  private string selectedSection = string.Empty;
  private string selectedSubSection = string.Empty;

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    EncyclopediaManager encyclopediaManager = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    EncyclopediaManager.inst = encyclopediaManager;
    Object.DontDestroyOnLoad((Object) encyclopediaManager.gameObject);
    // ISSUE: reference to a compiler-generated method
    SceneManager.activeSceneChanged += new UnityAction<Scene, Scene>(encyclopediaManager.\u003CBackend\u002EInterfaces\u002EIInitializable\u002EInitialize\u003Eb__10_0);
    TextAsset assetToUnload = UnityEngine.Resources.Load("Encyclopedia\\default") as TextAsset;
    encyclopediaManager.sections = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(assetToUnload.text);
    UnityEngine.Resources.UnloadAsset((Object) assetToUnload);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void Hide()
  {
    GlobalTimeManager.inst.RemoveProhibition(GlobalTimeManager.TimeFlowProhibition.EncyclopediaOpen);
    this.gameObject.SetActive(false);
  }

  [ContextMenu("Show")]
  public void ShowWithoutSelection() => this.Show();

  public void Show(string section = "", string subsection = "")
  {
    GlobalTimeManager.inst.AddProhibition(GlobalTimeManager.TimeFlowProhibition.EncyclopediaOpen);
    this.gameObject.SetActive(true);
    this.selectedSection = section;
    this.selectedSubSection = subsection;
    this.Repaint();
  }

  public void ChangeSection(string section)
  {
    this.selectedSection = section;
    this.selectedSubSection = string.Empty;
    this.Repaint();
  }

  public void ChangeSubSection(string subSection)
  {
    this.selectedSubSection = subSection;
    this.Repaint();
  }

  private void Repaint()
  {
    if (string.IsNullOrEmpty(this.selectedSection) || string.IsNullOrEmpty(this.selectedSubSection))
      this.mainText.text = string.Empty;
    else
      this.mainText.text = LanguageManager.inst["encyclopedia_texts", $"{this.selectedSection}_{this.selectedSubSection}"];
    Frontend.Utils.Utils.PopulateList(this.sectionsObjs, this.sections.Count);
    int index1 = 0;
    foreach (KeyValuePair<string, List<string>> section1 in this.sections)
    {
      KeyValuePair<string, List<string>> section = section1;
      GameObject sectionsObj = this.sectionsObjs[index1];
      sectionsObj.SetActive(true);
      sectionsObj.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = LanguageManager.inst["encyclopedia_sections", section.Key];
      sectionsObj.GetComponent<Button>().interactable = section.Key != this.selectedSection;
      sectionsObj.GetComponent<Button>().onClick.RemoveAllListeners();
      sectionsObj.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.ChangeSection(section.Key)));
      ++index1;
    }
    for (; index1 < this.sectionsObjs.Count; ++index1)
      this.sectionsObjs[index1].SetActive(false);
    this.sectionName.text = string.IsNullOrEmpty(this.selectedSection) ? LanguageManager.inst["encyclopedia", "section_selection"] : LanguageManager.inst["encyclopedia_sections", this.selectedSection];
    this.subsectionName.text = string.IsNullOrEmpty(this.selectedSubSection) ? LanguageManager.inst["encyclopedia", "subsection_selection"] : LanguageManager.inst["encyclopedia_subsections", this.selectedSubSection];
    if (string.IsNullOrEmpty(this.selectedSection))
    {
      this.subSectionDropdownList.SetActive(false);
    }
    else
    {
      this.subSectionDropdownList.SetActive(true);
      Frontend.Utils.Utils.PopulateList(this.subSectionsObjs, this.sections[this.selectedSection].Count);
      int index2 = 0;
      foreach (string str in this.sections[this.selectedSection])
      {
        string subSection = str;
        GameObject subSectionsObj = this.subSectionsObjs[index2];
        subSectionsObj.SetActive(true);
        subSectionsObj.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = LanguageManager.inst["encyclopedia_subsections", subSection];
        subSectionsObj.GetComponent<Button>().interactable = subSection != this.selectedSubSection;
        subSectionsObj.GetComponent<Button>().onClick.RemoveAllListeners();
        subSectionsObj.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.ChangeSubSection(subSection)));
        ++index2;
      }
      for (; index2 < this.subSectionsObjs.Count; ++index2)
        this.sectionsObjs[index2].SetActive(false);
    }
  }

  private void ChangeActiveCamera()
  {
    this.GetComponent<Canvas>().worldCamera = Camera.main;
    this.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceCamera;
  }
}
