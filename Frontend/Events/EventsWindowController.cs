using Backend.Gamedesign;
using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using Backend.Gamedesign.EventSystem.DataStructures;
using Backend.Gamedesign.EventSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Gamedesign.Utils.UnitsOfWork;
using Backend.Managers;
using Frontend.ButtonActions;
using Frontend.MapWindow;
using Frontend.SceneLoadManagement;
using Frontend.Tutorial;
using Frontend.UpPanel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Events;

public class EventsWindowController : MonoBehaviour
{
  [SerializeField]
  private TutorialController tutorialController;
  [SerializeField]
  private EventsWindowAdditionalPanelsController additionalPanelsController;
  [SerializeField]
  private Scrollbar paperSlider;
  [SerializeField]
  private RectTransform paperRectView;
  [SerializeField]
  private RectTransform paperRectContent;
  [SerializeField]
  private SimplePopUpShowerWithUpdate paperVariantAltText;
  [SerializeField]
  private Button rotateTextDownButton;
  [SerializeField]
  private UpPanelController upPanelController;
  [SerializeField]
  private TextMeshProUGUI politicName;
  [SerializeField]
  private Sprite[] positions;
  [SerializeField]
  private Image positionImage;
  [SerializeField]
  private SimplePopUpShowerWithUpdate positionName;
  [SerializeField]
  private SimplePopUpShowerWithUpdate phoneVariantPoliticNamePopUp;
  [SerializeField]
  private Scrollbar[] scrollbars;
  [SerializeField]
  private Sprite[] eventImages;
  [SerializeField]
  private Color selectedAnswerColor;
  [SerializeField]
  private Color normalAnswerColor;
  [SerializeField]
  private Color deactivatedAnswerColor;
  [SerializeField]
  private string selectedAnswerTag;
  [SerializeField]
  private string normalAnswerTag;
  [SerializeField]
  private string deactivatedAnswerTag;
  [SerializeField]
  private List<GameObject> dialogAnswers;
  [SerializeField]
  private List<GameObject> folderAnswers;
  [SerializeField]
  private GameObject paperObject;
  [SerializeField]
  private GameObject folderObject;
  [SerializeField]
  private GameObject dialogObject;
  [SerializeField]
  private TextMeshProUGUI paperHeader;
  [SerializeField]
  private TextMeshProUGUI folderHeader;
  [SerializeField]
  private TextMeshProUGUI dialogHeader;
  [SerializeField]
  private TextMeshProUGUI paperText;
  [SerializeField]
  private TextMeshProUGUI folderText;
  [SerializeField]
  private TextMeshProUGUI dialogText;
  [SerializeField]
  private Image paperImage;
  [SerializeField]
  private Image folderImage;
  [SerializeField]
  private Image dialogImage;
  [SerializeField]
  private GameObject folderNextButton;
  [SerializeField]
  private GameObject dialogNextButton;
  private EventType eventType;
  private UnitOfWork[] unitOfWorks;
  private EventDrawInfo eventDrawInfo = new EventDrawInfo();
  private int currentEventId;
  private int selectedAnswer = -1;
  private bool finalTextRead;

  private void Start()
  {
    this.currentEventId = GameStateManager.inst.GameState.currentEventsIds.Pop().id;
    (this.eventType, this.unitOfWorks) = EventManager.inst.StartEvent(this.currentEventId, GameStateManager.inst.GameState, this.eventDrawInfo);
    this.InitRepaint();
  }

  public void OnTextLinkClicked(string linkId)
  {
    Characters? nullable = EventUtils.TryResolveCharacterFromLinkId(linkId);
    if (!nullable.HasValue)
      return;
    this.additionalPanelsController.ShowCharacter(nullable.Value);
  }

  public void OnTextLinkEnter(string linkId)
  {
    (string description, string header) linkText = EventUtils.GetLinkText(GameStateManager.inst.GameState, GameStateManager.inst.GameRules, linkId);
    PopUpWindowManager.inst.Show(linkText.description, linkText.header, (MonoBehaviour) this);
  }

  public void OnTextLinkExit(string linkId) => PopUpWindowManager.inst.Hide((MonoBehaviour) this);

  public void RotatePaperTextDown()
  {
    this.paperSlider.value = 0.0f;
    LayoutRebuilder.ForceRebuildLayoutImmediate(this.paperRectView);
  }

  private void RepaintAdditionalPanels() => this.additionalPanelsController.Repaint();

  private void InitRepaint()
  {
    this.RepaintAdditionalPanels();
    this.folderObject.SetActive(this.eventType == EventType.Default);
    this.dialogObject.SetActive(this.eventType == EventType.Dialog);
    this.paperObject.SetActive(this.eventType == EventType.Message);
    switch (this.eventType)
    {
      case EventType.Default:
        this.InitRepaintFolder();
        break;
      case EventType.Dialog:
        this.InitRepaintDialog();
        break;
      case EventType.Message:
        this.InitRepaintPaper();
        break;
    }
    this.tutorialController.ChangeContext(new Dictionary<string, string>()
    {
      ["eventType"] = this.eventType.ToString()
    });
    this.upPanelController.Repaint();
  }

  private static void ForceRebuildMesh(TextMeshProUGUI textMesh)
  {
    textMesh.ForceMeshUpdate(false, false);
    LayoutRebuilder.ForceRebuildLayoutImmediate(textMesh.transform.parent.GetComponent<RectTransform>());
    textMesh.transform.parent.GetComponent<VerticalLayoutGroup>().CalculateLayoutInputVertical();
    LayoutRebuilder.ForceRebuildLayoutImmediate(textMesh.transform.parent.GetComponent<RectTransform>());
  }

  private void InitRepaintDialog()
  {
    this.dialogNextButton.SetActive(false);
    this.dialogText.fontSize = (float) ResolutionManager.inst.CurrentEventFontSize;
    this.dialogText.text = this.ChangeTextByPattern(this.eventDrawInfo.eventDesc);
    this.dialogHeader.text = this.ChangeTextByPattern(this.eventDrawInfo.eventTitle);
    this.dialogImage.sprite = PortraitsManager.inst.GetPortrait(GameStateManager.inst.GameState, this.eventDrawInfo.character.Value);
    this.politicName.text = PoliticUtils.GetPoliticFullName(GameStateManager.inst.GameState, this.eventDrawInfo.character.Value);
    PoliticPosition? politicPosition = GameStateManager.inst.GameState.politicPositions[this.eventDrawInfo.character.Value];
    if (politicPosition.HasValue)
    {
      this.positionImage.sprite = this.positions[(int) politicPosition.Value];
      this.positionImage.gameObject.SetActive(true);
      this.positionName.ChangeText(PoliticUtils.GetPositionStringName(GameStateManager.inst.GameState, politicPosition.Value, true), string.Empty);
    }
    else
      this.positionImage.gameObject.SetActive(false);
    EventsWindowController.ForceRebuildMesh(this.dialogText);
    this.RepaintAnswers();
    (string description, string header) descriptionForLink = CharacterUtils.GetPoliticDescriptionForLink(GameStateManager.inst.GameState, this.eventDrawInfo.character.Value);
    this.phoneVariantPoliticNamePopUp.ChangeText(descriptionForLink.description, descriptionForLink.header);
  }

  private void InitRepaintFolder()
  {
    this.folderNextButton.SetActive(false);
    this.folderText.fontSize = (float) ResolutionManager.inst.CurrentEventFontSize;
    this.folderText.text = this.ChangeTextByPattern(this.eventDrawInfo.eventDesc);
    this.folderHeader.text = this.ChangeTextByPattern(this.eventDrawInfo.eventTitle);
    this.folderImage.sprite = this.eventImages[this.eventDrawInfo.image];
    EventsWindowController.ForceRebuildMesh(this.folderText);
    this.RepaintAnswers();
  }

  private void InitRepaintPaper()
  {
    this.paperText.fontSize = (float) ResolutionManager.inst.CurrentEventFontSize;
    this.paperText.text = this.ChangeTextByPattern(this.eventDrawInfo.eventDesc);
    this.paperHeader.text = this.ChangeTextByPattern(this.eventDrawInfo.eventTitle);
    this.paperImage.sprite = this.eventImages[this.eventDrawInfo.image];
    EventsWindowController.ForceRebuildMesh(this.paperText);
    LayoutRebuilder.ForceRebuildLayoutImmediate(this.paperRectView);
    GameObject gameObject = this.rotateTextDownButton.gameObject;
    Rect rect = this.paperRectContent.rect;
    double height1 = (double) rect.height;
    rect = this.paperRectView.rect;
    double height2 = (double) rect.height;
    int num = height1 > height2 ? 1 : 0;
    gameObject.SetActive(num != 0);
    this.paperVariantAltText.enabled = !string.IsNullOrEmpty(this.eventDrawInfo.eventNextButtonAltText);
    if (!this.paperVariantAltText.enabled)
      return;
    this.paperVariantAltText.ChangeText(this.eventDrawInfo.eventNextButtonAltText, string.Empty);
  }

  private void RepaintAnswers()
  {
    if (this.eventType == EventType.Message)
      return;
    List<GameObject> list = this.eventType == EventType.Dialog ? this.dialogAnswers : this.folderAnswers;
    Frontend.Utils.Utils.PopulateList(list, this.eventDrawInfo.optionsCount);
    for (int index = 0; index < this.eventDrawInfo.optionsCount; ++index)
    {
      GameObject gameObject = list[index];
      bool isActive = !this.finalTextRead && index < this.eventDrawInfo.optionsCount;
      Color textColor = this.selectedAnswer == -1 ? this.normalAnswerColor : (this.selectedAnswer == index ? this.selectedAnswerColor : this.deactivatedAnswerColor);
      string textTag = this.selectedAnswer == -1 ? this.normalAnswerTag : (this.selectedAnswer == index ? this.selectedAnswerTag : this.deactivatedAnswerTag);
      string text = isActive ? this.ChangeTextByPattern(this.eventDrawInfo.optionsNames[index]) : string.Empty;
      bool displayConditions = !string.IsNullOrEmpty(this.eventDrawInfo.optionsConditions[index]);
      string optionsCondition = this.eventDrawInfo.optionsConditions[index];
      string description = this.eventDrawInfo.optionsNamesAlt[index];
      gameObject.GetComponent<AnswerEntity>().number = index;
      gameObject.GetComponent<AnswerEntity>().Repaint(isActive, textColor, text, textTag, isActive && this.eventDrawInfo.optionsEnabled[index], displayConditions, optionsCondition, description);
    }
  }

  private void FinalRepaint(string text)
  {
    this.RepaintAdditionalPanels();
    this.finalTextRead = true;
    this.RepaintAnswers();
    if (this.eventType == EventType.Dialog)
      this.dialogText.text = this.ChangeTextByPattern(text);
    else if (this.eventType == EventType.Default)
      this.folderText.text = this.ChangeTextByPattern(text);
    foreach (Scrollbar scrollbar in this.scrollbars)
      scrollbar.value = 1f;
    this.upPanelController.Repaint();
  }

  public void OnAnswerPress(int number)
  {
    if (number == this.selectedAnswer)
    {
      this.selectedAnswer = -1;
      (this.eventType == EventType.Dialog ? this.dialogNextButton : this.folderNextButton).SetActive(false);
    }
    else
    {
      GameObject gameObject = this.eventType == EventType.Dialog ? this.dialogNextButton : this.folderNextButton;
      gameObject.SetActive(true);
      this.selectedAnswer = number;
      gameObject.GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(this.eventDrawInfo.optionsNamesAlt[number], string.Empty);
      gameObject.GetComponent<SimplePopUpShowerWithUpdate>().enabled = !string.IsNullOrEmpty(this.eventDrawInfo.optionsNamesAlt[number]);
    }
    this.RepaintAnswers();
    if (this.eventType != EventType.Dialog)
    {
      List<GameObject> folderAnswers = this.folderAnswers;
    }
    else
    {
      List<GameObject> dialogAnswers = this.dialogAnswers;
    }
  }

  public void NextButtonPress()
  {
    if (this.finalTextRead)
      this.LeaveWindow();
    else if (this.eventType == EventType.Message)
    {
      this.LeaveWindow();
    }
    else
    {
      if (this.unitOfWorks[this.selectedAnswer] != null)
        this.unitOfWorks[this.selectedAnswer].Execute(GameStateManager.inst.GameState, GameStateManager.inst.GameRules, GameStateManager.inst.GameScenario);
      this.FinalRepaint(EventManager.inst.FinishEvent(this.currentEventId, GameStateManager.inst.GameState, this.selectedAnswer));
    }
  }

  private string ChangeTextByPattern(string text)
  {
    if (string.IsNullOrEmpty(text))
      return "ТЕКСТ NULL";
    string lng = PlayerPrefs.GetString("language");
    string pattern = "\\[(.*?)\\]";
    return Regex.Replace(text, pattern, (MatchEvaluator) (match =>
    {
      string word = match.Groups[1].Value;
      return !GameStateManager.inst.GameState.characters[GameStateManager.inst.GameState.gameCharacter].isWoman ? word : this.ChangeGenderSurgery(word, lng);
    })) ?? string.Empty;
  }

  private string ChangeGenderSurgery(string word, string lng)
  {
    switch (lng)
    {
      case "ru":
        string str1;
        if (new Dictionary<string, string>()
        {
          {
            "Он",
            "Она"
          },
          {
            "он",
            "она"
          },
          {
            "Его",
            "Ее"
          },
          {
            "его",
            "ее"
          },
          {
            "Ему",
            "Ей"
          },
          {
            "ему",
            "ей"
          },
          {
            "него",
            "нее"
          },
          {
            "нему",
            "ней"
          },
          {
            "ним",
            "нею"
          }
        }.TryGetValue(word, out str1))
          return str1;
        if (word.EndsWith("ел"))
          return word.Substring(0, word.Length - 2) + "ла";
        if (word.EndsWith("с") || word.EndsWith("г"))
          return word.Substring(0, word.Length) + "ла";
        if (word.EndsWith("ен"))
          return word.Substring(0, word.Length - 2) + "на";
        if (word.EndsWith("л") || word.EndsWith("н") || word.EndsWith("м"))
          return word.Substring(0, word.Length) + "а";
        if (word.EndsWith("лся"))
          return word.Substring(0, word.Length - 3) + "лась";
        if (word.EndsWith("ый"))
          return word.Substring(0, word.Length - 2) + "ая";
        if (word.EndsWith("ого") || word.EndsWith("ому"))
          return word.Substring(0, word.Length - 3) + "ой";
        if (word.EndsWith("ого"))
          return word.Substring(0, word.Length - 3) + "ую";
        if (word.EndsWith("ым") || word.EndsWith("ом"))
          return word.Substring(0, word.Length - 2) + "ой";
        break;
      case "en":
        string str2;
        if (new Dictionary<string, string>()
        {
          {
            "He",
            "She"
          },
          {
            "he",
            "she"
          },
          {
            "His",
            "Her"
          },
          {
            "his",
            "her"
          },
          {
            "Him",
            "Her"
          },
          {
            "him",
            "her"
          },
          {
            "Himself",
            "Herself"
          },
          {
            "himself",
            "herself"
          }
        }.TryGetValue(word, out str2))
          return str2;
        break;
    }
    return word;
  }

  public static string DeclinePosition(
    string position,
    int caseNumber,
    string lng,
    params string[] templateValues)
  {
    if (!(lng == "ru"))
      return position;
    Dictionary<string, string[]> dictionary1 = new Dictionary<string, string[]>()
    {
      {
        "Второй",
        new string[6]
        {
          "Второй",
          "Второго",
          "Второму",
          "Второго",
          "Вторым",
          "Втором"
        }
      },
      {
        "секретарь",
        new string[6]
        {
          "секретарь",
          "секретаря",
          "секретарю",
          "секретаря",
          "секретарём",
          "секретаре"
        }
      },
      {
        "Вице-Президент",
        new string[6]
        {
          "Вице-Президент",
          "Вице-Президента",
          "Вице-Президенту",
          "Вице-Президента",
          "Вице-Президентом",
          "Вице-Президенте"
        }
      },
      {
        "Председатель",
        new string[6]
        {
          "Председатель",
          "Председателя",
          "Председателю",
          "Председателя",
          "Председателем",
          "Председателе"
        }
      },
      {
        "Министр",
        new string[6]
        {
          "Министр",
          "Министра",
          "Министру",
          "Министра",
          "Министром",
          "Министре"
        }
      },
      {
        "Спикер",
        new string[6]
        {
          "Спикер",
          "Спикера",
          "Спикеру",
          "Спикера",
          "Спикером",
          "Спикере"
        }
      },
      {
        "Канцлер",
        new string[6]
        {
          "Канцлер",
          "Канцлера",
          "Канцлеру",
          "Канцлера",
          "Канцлером",
          "Канцлере"
        }
      },
      {
        "Генеральный",
        new string[6]
        {
          "Генеральный",
          "Генерального",
          "Генеральному",
          "Генерального",
          "Генеральным",
          "Генеральном"
        }
      },
      {
        "Первый",
        new string[6]
        {
          "Первый",
          "Первого",
          "Первому",
          "Первого",
          "Первым",
          "Первом"
        }
      },
      {
        "Начальник",
        new string[6]
        {
          "Начальник",
          "Начальника",
          "Начальнику",
          "Начальника",
          "Начальником",
          "Начальнике"
        }
      }
    };
    Dictionary<string, string[]> dictionary2 = new Dictionary<string, string[]>()
    {
      {
        "ЦК",
        new string[6]{ "ЦК", "ЦК", "ЦК", "ЦК", "ЦК", "ЦК" }
      },
      {
        "Парламента",
        new string[6]
        {
          "Парламента",
          "Парламента",
          "Парламенту",
          "Парламента",
          "Парламентом",
          "Парламенте"
        }
      },
      {
        "Совета министров",
        new string[6]
        {
          "Совета министров",
          "Совета министров",
          "Совету министров",
          "Совета министров",
          "Советом министров",
          "Совете министров"
        }
      },
      {
        "иностранных дел",
        new string[6]
        {
          "иностранных дел",
          "иностранных дел",
          "иностранным делам",
          "иностранных дел",
          "иностранными делами",
          "иностранных делах"
        }
      },
      {
        "Государственного Совета",
        new string[6]
        {
          "Государственного Совета",
          "Государственного Совета",
          "Государственному Совету",
          "Государственного Совета",
          "Государственным Советом",
          "Государственном Совете"
        }
      }
    };
    if (caseNumber < 1 || caseNumber > 6)
      throw new ArgumentException("Номер падежа должен быть от 1 до 6.");
    for (int index = 0; index < templateValues.Length; ++index)
      position = position.Replace($"{{{index.ToString()}}}", templateValues[index]);
    string[] strArray = position.Split(' ', StringSplitOptions.None);
    StringBuilder stringBuilder = new StringBuilder();
    foreach (string key in strArray)
    {
      if (dictionary1.ContainsKey(key))
        stringBuilder.Append(dictionary1[key][caseNumber - 1] + " ");
      else if (dictionary2.ContainsKey(key))
        stringBuilder.Append(dictionary2[key][caseNumber - 1] + " ");
      else
        stringBuilder.Append(key + " ");
    }
    return stringBuilder.ToString().Trim();
  }

  private static bool IsForeignLastName(string lastName)
  {
    foreach (char ch in lastName)
    {
      if ((ch < 'а' || ch > 'я') && (ch < 'А' || ch > 'Я'))
        return true;
    }
    return false;
  }

  private static bool IsUnchangeableLastName(string lastName)
  {
    if (string.IsNullOrEmpty(lastName))
      return false;
    string[] strArray1 = new string[16 /*0x10*/]
    {
      "ко",
      "енко",
      "их",
      "ых",
      "цкая",
      "ская",
      "ая",
      "яя",
      "го",
      "во",
      "но",
      "ько",
      "цкий",
      "ский",
      "ой",
      "ий"
    };
    foreach (string str in strArray1)
    {
      if (lastName.EndsWith(str, StringComparison.OrdinalIgnoreCase))
        return true;
    }
    if ("еёиоуыэюя".Contains(char.ToLower(lastName[lastName.Length - 1])))
      return true;
    string[] strArray2 = new string[2]{ "а", "я" };
    foreach (string str in strArray2)
    {
      if (lastName.EndsWith(str, StringComparison.OrdinalIgnoreCase) && EventsWindowController.IsForeignLastName(lastName))
        return true;
    }
    return false;
  }

  private static string GetFormattedLastName(string lastName, bool isFemale)
  {
    if (EventsWindowController.IsUnchangeableLastName(lastName))
      return lastName;
    return !isFemale ? (lastName.EndsWith("ий") || lastName.EndsWith("ой") || !lastName.EndsWith("ов") && !lastName.EndsWith("ев") && !lastName.EndsWith("ин") && lastName.EndsWith("ый") ? lastName.Substring(0, lastName.Length - 2) + "ому" : lastName + "у") : (lastName.EndsWith("а") || lastName.EndsWith("я") || lastName.EndsWith("ова") || lastName.EndsWith("ева") || lastName.EndsWith("ина") ? lastName.Substring(0, lastName.Length - 1) + "ой" : lastName);
  }

  private static string GetFirstDescription(GameState gameState, int Id)
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.Append($"<pos=5%>\"<u>{gameState.date.Day}</u>\" <u>{LanguageManager.inst["conditions", $"month{gameState.date.Month}"]}</u> {gameState.date.Year} {LanguageManager.inst["event_document_desc", "year"]}</pos>");
    stringBuilder.Append($"<pos=45%>№<u>{Id}/{11}</u></pos>");
    stringBuilder.Append($"<pos=90%>{LanguageManager.inst["event_document_desc", "town"]} {LanguageManager.inst["event_document_desc", "Moscow"]}</pos>");
    return stringBuilder.ToString();
  }

  private static string GetSecondDescription(GameState gameState)
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.Append($"<pos=44%><u>{LanguageManager.inst["event_document_desc", "personally"]}</u> </pos>");
    stringBuilder.Append($"<pos=88%><u>{LanguageManager.inst["event_document_desc", $"topSecret{(PoliticUtils.GetPositionNameVariant(gameState, new PoliticPosition?(PoliticPosition.President)) == 0 ? 1 : 0)}"]}</u> </pos>");
    return stringBuilder.ToString();
  }

  public static string GetSignatureDescription(GameState gameState)
  {
    string lng = PlayerPrefs.GetString("language");
    StringBuilder stringBuilder = new StringBuilder();
    string str1 = EventsWindowController.DeclinePosition(PoliticUtils.GetPositionStringName(gameState, PoliticPosition.President, true), 1, lng);
    string str2 = CountryUtils.GetPartyName(gameState, gameState.playerCountry, gameState.countries[gameState.playerCountry].rulingPartyName).Item1;
    stringBuilder.AppendLine(string.Format(LanguageManager.inst["event_document_desc", $"position{(PoliticUtils.GetPositionNameVariant(gameState, new PoliticPosition?(PoliticPosition.President)) == 0 ? 0 : 1)}"], (object) str1, (object) str2) ?? "");
    stringBuilder.AppendLine($"<align=right>({LanguageManager.inst["event_document_desc", $"secretaire{UnityEngine.Random.Range(0, 5)}"]})</align>");
    return $"\n<align=right>{stringBuilder.ToString()}</align>";
  }

  public static string FormatDocument(
    GameState gameState,
    PoliticPosition position,
    string lastName,
    string firstName,
    bool isFemale = false,
    int Id = 0)
  {
    string empty = string.Empty;
    Country.GovernmentType? governmentType1 = gameState.countries[gameState.playerCountry].governmentType;
    Country.GovernmentType governmentType2 = Country.GovernmentType.SocialDemocracy;
    if (governmentType1.GetValueOrDefault() < governmentType2 & governmentType1.HasValue)
    {
      Country.GovernmentType? governmentType3 = gameState.countries[gameState.playerCountry].governmentType;
      Country.GovernmentType governmentType4 = Country.GovernmentType.LeftNationalism;
      if (!(governmentType3.GetValueOrDefault() == governmentType4 & governmentType3.HasValue))
        goto label_3;
    }
    string str;
    if (gameState.countries[gameState.playerCountry].rulingPartyName != Country.PartyName.CommunistParty || gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch != AbstractDoctrine.DoctrineBranchType.Top && gameState.doctrines[DoctrineType.AppointmentOfHeadOfState].branch != AbstractDoctrine.DoctrineBranchType.Central)
    {
      str = LanguageManager.inst["event_document_desc", "monsieur"];
      goto label_5;
    }
label_3:
    str = LanguageManager.inst["event_document_desc", "comrade"];
label_5:
    string lng = PlayerPrefs.GetString("language");
    return string.Format("\t{0}\n{1}\n<align=right>{2}\n<u>{4} {3}</u></align>", (object) EventsWindowController.GetFirstDescription(gameState, Id), (object) EventsWindowController.GetSecondDescription(gameState), (object) EventsWindowController.DeclinePosition(PoliticUtils.GetPositionStringName(gameState, position, true), 3, lng), (object) $"{EventsWindowController.GetFormattedLastName(lastName, isFemale).ToUpper()} {firstName.ToUpper().Substring(0, 1) + "."}", (object) str) ?? "";
  }

  private void LeaveWindow()
  {
    if (GamedesignSettingsManager.inst.IsPauseAfterEventEnabled())
      MapWindowController.ResetGameSpeed();
    SceneLoadManager.inst.LoadScene(6, displayAnimation: false);
  }
}
