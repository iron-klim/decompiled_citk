using Backend.Gamedesign;
using Backend.Gamedesign.TraitsSystem.Utils;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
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
namespace Frontend.CharacterCreation;

public class CharacterCreationController : MonoBehaviour
{
  [SerializeField]
  private SimplePopUpShowerWithUpdate[] characteristicsDescription;
  [SerializeField]
  private GameObject traitsAttentionIcon;
  [SerializeField]
  private GameObject pointsNegativeAttentionIcon;
  [SerializeField]
  private GameObject nameAttentionIcon;
  [SerializeField]
  private GameObject notEnoughTraitsAttentionIcon;
  [SerializeField]
  private int age = 50;
  [SerializeField]
  private int pointsAllowed = 5;
  private int[] featuresStatus = new int[3];
  public Sprite[] featuresStatusSprites;
  [SerializeField]
  private Image[] featuresStatusRenderers;
  [SerializeField]
  private Image portraitRenderer;
  private int currentPortrait;
  [SerializeField]
  private TextMeshProUGUI pointsField;
  [SerializeField]
  private TextMeshProUGUI ageField;
  [SerializeField]
  private TextMeshProUGUI homelandField;
  [SerializeField]
  private TextMeshProUGUI genderField;
  [SerializeField]
  private Sprite[] traits;
  [SerializeField]
  private List<GameObject> selectedTraitsObjs;
  [SerializeField]
  private List<GameObject> potentialTraitsObjs;
  [SerializeField]
  private Button nextButton;
  [SerializeField]
  private Button createAnotherButton;
  private HashSet<Traits> potentailTraits = new HashSet<Traits>();
  private HashSet<Traits> selectedTraits = new HashSet<Traits>();
  private List<int> availablePortraitsIds;
  private string charName;
  private string charSurname;
  private bool isWoman;
  public static Characters characterBeingCreated = Characters.CustomCharacter;
  private int currentHomeland;
  private List<Countries> possibleHomelands;

  private int BasicAge
  {
    get
    {
      return CharacterCreationController.characterBeingCreated != Characters.CustomCharacter ? 57 : 62;
    }
  }

  private float CurrentPoints
  {
    get
    {
      return (float) (this.pointsAllowed - ((IEnumerable<int>) this.featuresStatus).Sum() * 3) + (float) (this.age - this.BasicAge) * (CharacterCreationController.characterBeingCreated == Characters.CustomCharacter ? 1f : 0.5f) + (float) this.selectedTraits.Select<Traits, int>((Func<Traits, int>) (trait => GameStateManager.inst.GameRules.traitsPrices[trait])).Sum();
    }
  }

  public void ChangeName(TMP_InputField field)
  {
    this.charName = field.text;
    this.RepaintOther();
  }

  public void ChangeSurname(TMP_InputField field)
  {
    this.charSurname = field.text;
    this.RepaintOther();
  }

  private void RepaintOther()
  {
    this.RepaintGender();
    this.portraitRenderer.sprite = PlayerCustomImagesManager.inst.GetSpriteByNumber(this.availablePortraitsIds[this.currentPortrait]);
    for (int index = 0; index < this.featuresStatus.Length; ++index)
      this.featuresStatusRenderers[index].sprite = this.featuresStatusSprites[this.featuresStatus[index]];
    this.pointsField.SetText(string.Format(LanguageManager.inst["character_creation", "points"], (object) this.CurrentPoints));
    this.ageField.SetText(this.age.ToString());
    this.pointsNegativeAttentionIcon.SetActive((double) this.CurrentPoints < 0.0);
    this.nextButton.interactable = this.CanProceed();
    this.createAnotherButton.gameObject.SetActive(this.CanCreateAnother());
    this.createAnotherButton.interactable = this.CanProceed();
    (string description, string header) characteristicsDescription1 = CharacterUtils.GetCharacteristicsDescription(CharacterInfo.PoliticCharacteristic.Diplomacy);
    this.characteristicsDescription[0].ChangeText(characteristicsDescription1.description, characteristicsDescription1.header);
    (string description, string header) characteristicsDescription2 = CharacterUtils.GetCharacteristicsDescription(CharacterInfo.PoliticCharacteristic.Intrigue);
    this.characteristicsDescription[1].ChangeText(characteristicsDescription2.description, characteristicsDescription2.header);
    (string description, string header) characteristicsDescription3 = CharacterUtils.GetCharacteristicsDescription(CharacterInfo.PoliticCharacteristic.Thrift);
    this.characteristicsDescription[2].ChangeText(characteristicsDescription3.description, characteristicsDescription3.header);
    this.nameAttentionIcon.SetActive(!this.NameSpecified());
  }

  private void RepaintTraits()
  {
    for (int index = 0; index < this.traits.Length; ++index)
    {
      this.selectedTraitsObjs[index].SetActive(this.selectedTraits.Contains((Traits) index));
      this.potentialTraitsObjs[index].SetActive(!this.selectedTraits.Contains((Traits) index));
      if (!this.selectedTraits.Contains((Traits) index))
        this.potentialTraitsObjs[index].GetComponent<Button>().interactable = CharacterUtils.CheckTraitAvaliability((Traits) index, this.selectedTraits);
    }
    this.traitsAttentionIcon.SetActive(!this.FactionTraitSelected());
    this.notEnoughTraitsAttentionIcon.SetActive(!this.AllTraitsSelected());
    this.RepaintTraitsDesc();
  }

  public void ChangeGender()
  {
    this.isWoman = !this.isWoman;
    this.RepaintGender();
  }

  private void RepaintGender()
  {
    this.genderField.text = LanguageManager.inst["gender", this.isWoman ? "Female" : "Male"];
  }

  private void RepaintTraitsDesc()
  {
    GameState gameState = GameStateManager.inst.GameState;
    GameRules gameRules = GameStateManager.inst.GameRules;
    for (int index1 = 0; index1 < this.traits.Length; ++index1)
    {
      Traits traits = (Traits) index1;
      string newTitle = LanguageManager.inst["trait_titles", $"trait{index1}"];
      string str = string.Format(LanguageManager.inst["character_creation", "points_cost"], (object) gameRules.traitsPrices[traits]);
      Factions factionTrait = this.selectedTraits.Any<Traits>((Func<Traits, bool>) (trait => trait >= Traits.ProSocialPatriot && trait <= Traits.ProNationalDemocrat)) ? PoliticUtils.GetFactionFromTrait(this.selectedTraits.First<Traits>((Func<Traits, bool>) (trait => trait >= Traits.ProSocialPatriot && trait <= Traits.ProNationalDemocrat))) : Factions.Conservative;
      StringBuilder stringBuilder = new StringBuilder();
      if (CharacterCreationController.characterBeingCreated == Characters.CustomCharacter)
      {
        string description = TraitsManager.inst.GetTrait(traits).GetDescription(gameState, this.featuresStatus[2], this.featuresStatus[1], this.featuresStatus[0], new PoliticPosition?(PoliticPosition.President), this.possibleHomelands[this.currentHomeland], factionTrait);
        stringBuilder.Append($"{str}\n{description}");
      }
      else
        stringBuilder.Append(str);
      List<Traits> list = gameRules.traitsMutualExclusion[traits].ToList<Traits>();
      if (list.Count > 0)
      {
        stringBuilder.AppendLine();
        stringBuilder.Append(LanguageManager.inst["character_creation", "traits_exclusion"]);
        for (int index2 = 0; index2 < list.Count; ++index2)
        {
          stringBuilder.Append(LanguageManager.inst["trait_titles", $"trait{(int) list[index2]}"]);
          if (index2 != list.Count - 1)
            stringBuilder.Append(", ");
        }
      }
      stringBuilder.AppendLine();
      stringBuilder.Append(LanguageManager.inst["character_creation", "additional_traits_label"]);
      string newText = stringBuilder.ToString();
      this.potentialTraitsObjs[index1].GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(newText, newTitle);
      this.selectedTraitsObjs[index1].GetComponent<SimplePopUpShowerWithUpdate>().ChangeText(newText, newTitle);
    }
  }

  private void PrepareTraits()
  {
    Frontend.Utils.Utils.PopulateList(this.selectedTraitsObjs, this.traits.Length);
    Frontend.Utils.Utils.PopulateList(this.potentialTraitsObjs, this.traits.Length);
    for (int index = 0; index < this.traits.Length; ++index)
    {
      int j = index;
      this.potentialTraitsObjs[index].GetComponent<Image>().sprite = this.selectedTraitsObjs[index].GetComponent<Image>().sprite = this.traits[index];
      this.selectedTraitsObjs[index].GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.OnMouseTraitDown((Traits) j)));
      this.potentialTraitsObjs[index].GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.OnMouseTraitDown((Traits) j)));
      this.selectedTraitsObjs[index].SetActive(false);
      this.potentialTraitsObjs[index].SetActive(true);
      this.potentailTraits.Add((Traits) j);
    }
  }

  private void RepaintHomeland()
  {
    this.homelandField.text = CountryUtils.GetCountryName(GameStateManager.inst.GameState, this.possibleHomelands[this.currentHomeland], true);
  }

  public void ChangeHomeland(int delta)
  {
    this.currentHomeland += delta;
    if (this.currentHomeland <= -1)
      this.currentHomeland = this.possibleHomelands.Count - 1;
    else if (this.currentHomeland >= this.possibleHomelands.Count)
      this.currentHomeland = 0;
    this.RepaintHomeland();
    this.RepaintTraitsDesc();
  }

  private void Start()
  {
    this.age = this.BasicAge;
    this.availablePortraitsIds = PlayerCustomImagesManager.inst.GetAvailableIds.ToList<int>();
    this.possibleHomelands = CharacterUtils.GetPossibleHomeLands(GameStateManager.inst.GameState.scenarioType);
    this.RepaintHomeland();
    this.RepaintOther();
    this.PrepareTraits();
    this.RepaintTraits();
    MessageManager.inst.AddMessage(new MessageManager.Message()
    {
      buttonsNumber = 1,
      headerText = string.Empty,
      messageText = string.Format(LanguageManager.inst["custom_images", "custom_images_notification"], (object) PlayerCustomImagesManager.CustomCharsPath),
      firstButtonText = "OK"
    });
  }

  public void ChangeAge(int delta)
  {
    this.age = Mathf.Clamp(this.age + delta, 35, 70);
    this.RepaintOther();
  }

  public void ChangePortrait(int delta)
  {
    this.currentPortrait = (this.currentPortrait + delta) % this.availablePortraitsIds.Count;
    if (this.currentPortrait < 0)
      this.currentPortrait = this.availablePortraitsIds.Count - 1;
    this.RepaintOther();
  }

  private bool NameSpecified()
  {
    return !string.IsNullOrWhiteSpace(this.charName) && !string.IsNullOrWhiteSpace(this.charSurname);
  }

  private bool FactionTraitSelected()
  {
    return this.selectedTraits.Any<Traits>((Func<Traits, bool>) (trait => trait <= Traits.ProNationalDemocrat && trait >= Traits.ProSocialPatriot));
  }

  private bool AllTraitsSelected() => this.selectedTraits.Count == 4;

  private bool CanCreateAnother()
  {
    return CharacterCreationController.characterBeingCreated != Characters.CustomCharacter2;
  }

  private bool CanProceed()
  {
    return this.FactionTraitSelected() && this.AllTraitsSelected() && this.NameSpecified();
  }

  private void FillInfoAboutCurrentCharacter()
  {
    bool flag1 = CharacterCreationController.characterBeingCreated == Characters.CustomCharacter;
    bool flag2 = (double) this.CurrentPoints >= 0.0;
    int characterBeingCreated = (int) CharacterCreationController.characterBeingCreated;
    int num1 = this.isWoman ? 1 : 0;
    int status = flag1 ? 1 : 0;
    string charName = this.charName;
    string charSurname = this.charSurname;
    int availablePortraitsId = this.availablePortraitsIds[this.currentPortrait];
    HashSet<Traits> selectedTraits = this.selectedTraits;
    Dictionary<CharacterInfo.PoliticCharacteristic, int> characteristics = new Dictionary<CharacterInfo.PoliticCharacteristic, int>();
    characteristics[CharacterInfo.PoliticCharacteristic.Diplomacy] = this.featuresStatus[0];
    characteristics[CharacterInfo.PoliticCharacteristic.Intrigue] = this.featuresStatus[1];
    characteristics[CharacterInfo.PoliticCharacteristic.Thrift] = this.featuresStatus[2];
    int age = this.age;
    int num2 = flag2 ? 1 : 0;
    int possibleHomeland = (int) this.possibleHomelands[this.currentHomeland];
    GameStartUtils.FillInfoAboutCustomCharacter((Characters) characterBeingCreated, num1 != 0, (CharacterInfo.PoliticStatus) status, charName, charSurname, availablePortraitsId, selectedTraits, characteristics, age, num2 != 0, (Countries) possibleHomeland);
  }

  public void CreateAnother()
  {
    if (!this.CanCreateAnother())
      return;
    this.FillInfoAboutCurrentCharacter();
    --CharacterCreationController.characterBeingCreated;
    SceneLoadManager.inst.LoadScene(5);
  }

  public void NextScene()
  {
    if (!this.CanProceed())
      return;
    this.FillInfoAboutCurrentCharacter();
    GameStartUtils.MakeFinalScenarioPreparations();
    SceneLoadManager.inst.LoadScene(6);
  }

  public void ChangeFeature(int featureChange)
  {
    int index = featureChange / 10;
    int num = featureChange % 10 == 0 ? -1 : 1;
    this.featuresStatus[index] = Mathf.Clamp(this.featuresStatus[index] + num, 0, 5);
    this.RepaintOther();
    this.RepaintTraitsDesc();
  }

  public void OnMouseTraitDown(Traits trait)
  {
    if (this.potentailTraits.Contains(trait))
    {
      this.potentailTraits.Remove(trait);
      this.selectedTraits.Add(trait);
    }
    else
    {
      this.potentailTraits.Add(trait);
      this.selectedTraits.Remove(trait);
    }
    this.RepaintTraits();
    this.RepaintOther();
  }
}
