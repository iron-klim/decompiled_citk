using Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons;
using Backend.Interfaces;
using Backend.OtherUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.Utils;

public class DiplomacyButtonsManager : MonoBehaviour, IInitializable
{
  public static DiplomacyButtonsManager inst;
  [SerializeField]
  private Dictionary<int, AbstractDiplomacyButton> buttons = new Dictionary<int, AbstractDiplomacyButton>();

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    DiplomacyButtonsManager diplomacyButtonsManager = this;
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
    DiplomacyButtonsManager.inst = diplomacyButtonsManager;
    diplomacyButtonsManager.OrganizeButtons();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void OrganizeButtons()
  {
    foreach (Type typesByAttribute in ReflectionUtils.GetTypesByAttributes(typeof (DiplomacyButtonAttribute)))
    {
      AbstractDiplomacyButton instance = Activator.CreateInstance(typesByAttribute) as AbstractDiplomacyButton;
      this.buttons.Add(instance.Id, instance);
    }
  }

  public void GetButtonsForCountry(
    GameState gameState,
    Countries country,
    List<(int, DiplomacyButtonDrawInfo)> buttonsToDisplay,
    DiplomacyButtonDrawInfo.DiplomacyButtonType buttonType,
    Backend.Gamedesign.DiplomacyButtonType? actionType)
  {
    buttonsToDisplay.Clear();
    buttonsToDisplay.AddRange(this.buttons.Where<KeyValuePair<int, AbstractDiplomacyButton>>((Func<KeyValuePair<int, AbstractDiplomacyButton>, bool>) (button => button.Value.CheckDisplayConditions(gameState, country))).Where<KeyValuePair<int, AbstractDiplomacyButton>>((Func<KeyValuePair<int, AbstractDiplomacyButton>, bool>) (b =>
    {
      if (!actionType.HasValue)
        return true;
      int buttonType1 = (int) b.Value.ButtonType;
      Backend.Gamedesign.DiplomacyButtonType? nullable = actionType;
      int valueOrDefault = (int) nullable.GetValueOrDefault();
      return buttonType1 == valueOrDefault & nullable.HasValue;
    })).OrderByDescending<KeyValuePair<int, AbstractDiplomacyButton>, int>((Func<KeyValuePair<int, AbstractDiplomacyButton>, int>) (b => b.Value.Order)).Select<KeyValuePair<int, AbstractDiplomacyButton>, (int, DiplomacyButtonDrawInfo)>((Func<KeyValuePair<int, AbstractDiplomacyButton>, (int, DiplomacyButtonDrawInfo)>) (button => (button.Key, button.Value.GetButtonDrawInfo(gameState, country)))).Where<(int, DiplomacyButtonDrawInfo)>((Func<(int, DiplomacyButtonDrawInfo), bool>) (pair => pair.Item2.diplomacyButtonType == buttonType)));
  }

  public void DoButton(GameState gameState, Countries country, int Id)
  {
    this.buttons[Id].DoButton(gameState, country);
  }

  public void TickButton(GameState gameState, Countries country, int Id)
  {
    this.buttons[Id].DoInfluence(gameState, country);
  }

  public int GetButtonExpenses(GameState gameState, Countries country, int Id)
  {
    return this.buttons[Id].GetExpenses(gameState, country);
  }
}
