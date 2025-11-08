using Backend.Gamedesign.WarButtonsSystem.WarButtons;
using Backend.Interfaces;
using Backend.OtherUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.WarButtonsSystem.Utils;

public class WarButtonsManager : MonoBehaviour, IInitializable
{
  public static WarButtonsManager inst;
  private Dictionary<WarButtonsTypes, AbstractWarButton> buttons = new Dictionary<WarButtonsTypes, AbstractWarButton>();

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    WarButtonsManager warButtonsManager = this;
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
    WarButtonsManager.inst = warButtonsManager;
    warButtonsManager.OrganizeButtons();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void OrganizeButtons()
  {
    foreach (Type typesByAttribute in ReflectionUtils.GetTypesByAttributes(typeof (WarButtonAttribute)))
    {
      AbstractWarButton instance = Activator.CreateInstance(typesByAttribute) as AbstractWarButton;
      this.buttons.Add(instance.Type, instance);
    }
  }

  public AbstractWarButton GetButton(WarButtonsTypes type) => this.buttons[type];

  public List<(WarButtonsTypes type, WarButtonDrawInfo drawInfo)> GetDisplayableButtons(
    GameState gameState,
    Wars war,
    int sectorNumber)
  {
    return this.buttons.Where<KeyValuePair<WarButtonsTypes, AbstractWarButton>>((Func<KeyValuePair<WarButtonsTypes, AbstractWarButton>, bool>) (button => button.Value.IsDisplayed(gameState, war, sectorNumber))).Select<KeyValuePair<WarButtonsTypes, AbstractWarButton>, (WarButtonsTypes, WarButtonDrawInfo)>((Func<KeyValuePair<WarButtonsTypes, AbstractWarButton>, (WarButtonsTypes, WarButtonDrawInfo)>) (button => (button.Key, button.Value.GetButtonDrawInfo(gameState, war, sectorNumber)))).ToList<(WarButtonsTypes, WarButtonDrawInfo)>();
  }
}
