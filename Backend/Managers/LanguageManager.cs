using Backend.Interfaces;
using System;
using System.Collections;
using System.Linq;
using System.Xml.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Managers;

public class LanguageManager : MonoBehaviour, IInitializable
{
  public SystemLanguage tempLanguage = SystemLanguage.English;
  public SystemLanguage language = SystemLanguage.English;
  public static LanguageManager inst;
  private XDocument gameText;

  public string this[string category, string item]
  {
    get
    {
      if (this.gameText.Root.Element((XName) category) == null)
      {
        Debug.LogWarning((object) ("Can't find category " + category));
        return item;
      }
      if (this.gameText.Root.Element((XName) category).Element((XName) item) == null)
      {
        Debug.LogWarning((object) ("Can't find item " + item));
        return item;
      }
      string str = this.gameText.Root.Element((XName) category).Element((XName) item).Value;
      if (this.gameText.Root.Element((XName) category).Element((XName) item).HasAttributes)
      {
        XAttribute xattribute1 = this.gameText.Root.Element((XName) category).Element((XName) item).Attributes().Where<XAttribute>((Func<XAttribute, bool>) (atr => atr.Name == (XName) "autoNewLine")).FirstOrDefault<XAttribute>();
        XAttribute xattribute2 = this.gameText.Root.Element((XName) category).Element((XName) item).Attributes().Where<XAttribute>((Func<XAttribute, bool>) (atr => atr.Name == (XName) "newLineChar")).FirstOrDefault<XAttribute>();
        XAttribute xattribute3 = this.gameText.Root.Element((XName) category).Element((XName) item).Attributes().Where<XAttribute>((Func<XAttribute, bool>) (atr => atr.Name == (XName) "newLineParagraph")).FirstOrDefault<XAttribute>();
        if (xattribute1 != null && xattribute1.Value == "true")
        {
          string oldValue = "|";
          if (xattribute2 != null)
            oldValue = xattribute2.Value;
          str = str.Replace(oldValue, "\n");
        }
        if (xattribute3 != null && xattribute3.Value == "true")
        {
          string oldValue = "@";
          str = str.Replace(oldValue, "\t");
        }
      }
      return str;
    }
  }

  public bool CheckItemAvailabilityInCategory(string category, string item)
  {
    if (this.gameText.Root.Element((XName) category) == null)
      throw new Exception("Can't find category " + category);
    return this.gameText.Root.Element((XName) category).Element((XName) item) != null;
  }

  public string GetRandomItem(string category)
  {
    if (this.gameText.Root.Element((XName) category) == null)
    {
      Debug.LogWarning((object) ("Can't find category " + category));
      return category;
    }
    int maxExclusive = this.gameText.Root.Element((XName) category).Elements().Count<XElement>();
    XElement xelement = this.gameText.Root.Element((XName) category).Elements().Skip<XElement>(UnityEngine.Random.Range(0, maxExclusive)).First<XElement>();
    string randomItem = xelement.Value;
    if (xelement.HasAttributes)
    {
      XAttribute xattribute1 = xelement.Attributes().Where<XAttribute>((Func<XAttribute, bool>) (atr => atr.Name == (XName) "autoNewLine")).FirstOrDefault<XAttribute>();
      XAttribute xattribute2 = xelement.Attributes().Where<XAttribute>((Func<XAttribute, bool>) (atr => atr.Name == (XName) "newLineChar")).FirstOrDefault<XAttribute>();
      XAttribute xattribute3 = xelement.Attributes().Where<XAttribute>((Func<XAttribute, bool>) (atr => atr.Name == (XName) "newLineParagraph")).FirstOrDefault<XAttribute>();
      if (xattribute1 != null && xattribute1.Value == "true")
      {
        string oldValue = "|";
        if (xattribute2 != null)
          oldValue = xattribute2.Value;
        randomItem = randomItem.Replace(oldValue, "\n");
      }
      if (xattribute3 != null && xattribute3.Value == "true")
      {
        string oldValue = "@";
        randomItem = randomItem.Replace(oldValue, "\t");
      }
    }
    return randomItem;
  }

  public void SetLanguge(SystemLanguage newLang) => this.tempLanguage = newLang;

  public void ApplyNewLanguage()
  {
    if (this.language == this.tempLanguage)
      return;
    this.language = this.tempLanguage;
    this.Switch(this.language);
    MessageManager.inst.AddMessage(new MessageManager.Message()
    {
      firstButtonText = LanguageManager.inst["system", "OK"],
      messageText = LanguageManager.inst["system", "changes_will_be_made_after_restart"],
      buttonsNumber = 1
    });
  }

  public void GoBackToPrevLanguage() => this.tempLanguage = this.language;

  private void Switch(string language) => PlayerPrefs.SetString(nameof (language), language);

  private void Switch(SystemLanguage newLang)
  {
    if (newLang == SystemLanguage.English)
    {
      this.Switch("en");
    }
    else
    {
      if (newLang != SystemLanguage.Russian)
        return;
      this.Switch("ru");
    }
  }

  public void ParseGameTextFromXMLString(string xmlString)
  {
    this.gameText = XDocument.Parse(xmlString, LoadOptions.SetLineInfo);
  }

  IEnumerator IInitializable.Initialize()
  {
    LanguageManager languageManager = this;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) languageManager.gameObject);
    LanguageManager.inst = languageManager;
    languageManager.language = SystemLanguage.English;
    string str = "en";
    if (PlayerPrefs.HasKey("language"))
    {
      str = PlayerPrefs.GetString("language");
      languageManager.language = !(str == "ru") ? SystemLanguage.English : SystemLanguage.Russian;
    }
    else
    {
      switch (Application.systemLanguage)
      {
        case SystemLanguage.English:
          PlayerPrefs.SetString("language", "en");
          break;
        case SystemLanguage.Russian:
          PlayerPrefs.SetString("language", "ru");
          str = "ru";
          languageManager.language = SystemLanguage.Russian;
          break;
        default:
          PlayerPrefs.SetString("language", "en");
          break;
      }
    }
    TextAsset assetToUnload = Resources.Load($"{str}_text/text") as TextAsset;
    languageManager.ParseGameTextFromXMLString(assetToUnload.text);
    Resources.UnloadAsset((UnityEngine.Object) assetToUnload);
    languageManager.tempLanguage = languageManager.language;
    yield return (object) null;
  }
}
