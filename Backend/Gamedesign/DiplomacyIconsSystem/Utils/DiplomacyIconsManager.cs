using Backend.Gamedesign.DiplomacyIconsSystem.DiplomacyIcons;
using Backend.Interfaces;
using Backend.OtherUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.DiplomacyIconsSystem.Utils;

public class DiplomacyIconsManager : MonoBehaviour, IInitializable
{
  public static DiplomacyIconsManager inst;
  [SerializeField]
  private Dictionary<int, AbstractDiplomacyIcon> icons = new Dictionary<int, AbstractDiplomacyIcon>();

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    DiplomacyIconsManager diplomacyIconsManager = this;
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
    DiplomacyIconsManager.inst = diplomacyIconsManager;
    diplomacyIconsManager.OrganizeIcons();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void OrganizeIcons()
  {
    foreach (Type typesByAttribute in ReflectionUtils.GetTypesByAttributes(typeof (DiplomacyIconAttribute)))
    {
      AbstractDiplomacyIcon instance = Activator.CreateInstance(typesByAttribute) as AbstractDiplomacyIcon;
      this.icons.Add(instance.Id, instance);
    }
  }

  public List<int> GetActiveIconsForCountry(GameState gameState, Countries country)
  {
    return new List<int>(this.icons.Where<KeyValuePair<int, AbstractDiplomacyIcon>>((Func<KeyValuePair<int, AbstractDiplomacyIcon>, bool>) (Icon => Icon.Value.CheckDisplayConditions(gameState, country))).Select<KeyValuePair<int, AbstractDiplomacyIcon>, int>((Func<KeyValuePair<int, AbstractDiplomacyIcon>, int>) (pair => pair.Key)));
  }

  public void TickIcon(GameState gameState, Countries country, int Id)
  {
    this.icons[Id].Tick(gameState, country);
  }

  public DiplomacyIconDrawInfo GetDrawInfo(GameState gameState, Countries country, int Id)
  {
    return this.icons[Id].GetIconDrawInfo(gameState, country);
  }

  public int GetIconExpenses(GameState gameState, Countries country, int id)
  {
    return this.icons[id].GetExpenses(gameState, country);
  }
}
