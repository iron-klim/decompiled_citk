using Backend.Gamedesign.TutorialSystem.TutorialParts;
using Backend.Interfaces;
using Backend.OtherUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.TutorialSystem.Utils;

public class TutorialManager : MonoBehaviour, IInitializable
{
  public static TutorialManager inst;
  [SerializeField]
  private Dictionary<int, AbstractTutorialPart> tutorialParts = new Dictionary<int, AbstractTutorialPart>();

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    TutorialManager tutorialManager = this;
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
    TutorialManager.inst = tutorialManager;
    tutorialManager.OrganizeTutorialParts();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public void CloseTutorialPart(int tutorialPartId, GameState gameState)
  {
    gameState.tutorialPartsDone.Add(tutorialPartId);
  }

  public void OrganizeTutorialParts()
  {
    foreach (Type typesByAttribute in ReflectionUtils.GetTypesByAttributes(typeof (TutorialPartAttribute)))
    {
      AbstractTutorialPart instance = Activator.CreateInstance(typesByAttribute) as AbstractTutorialPart;
      this.tutorialParts.Add(instance.TutorialPartNumber, instance);
    }
  }

  public AbstractTutorialPart.TutorialPartPlace GetTutorialPartPlace(int tutorialPartId)
  {
    return this.tutorialParts[tutorialPartId].ThisTutorialPartPlace;
  }

  public bool IfPartBlocksTime(int tutorialPartId) => this.tutorialParts[tutorialPartId].BlocksTime;

  public string GetTutorialText(
    int tutorialPartId,
    int openedSceneIndex,
    GameState gameState,
    Dictionary<string, string> context)
  {
    return this.tutorialParts[tutorialPartId].GetTutorialTextWithContext(openedSceneIndex, gameState, context);
  }

  public List<int> GetDisplayedTutorialParts(
    int openedSceneIndex,
    GameState gameState,
    Dictionary<string, string> context)
  {
    return !gameState.tutorialEnabled.HasValue || !gameState.tutorialEnabled.Value ? new List<int>() : this.tutorialParts.Where<KeyValuePair<int, AbstractTutorialPart>>((Func<KeyValuePair<int, AbstractTutorialPart>, bool>) (kvp => !gameState.tutorialPartsDone.Contains(kvp.Key))).Where<KeyValuePair<int, AbstractTutorialPart>>((Func<KeyValuePair<int, AbstractTutorialPart>, bool>) (kvp => kvp.Value.CanStartTutorialPartWithContext(openedSceneIndex, gameState, context))).OrderBy<KeyValuePair<int, AbstractTutorialPart>, int>((Func<KeyValuePair<int, AbstractTutorialPart>, int>) (kvp => kvp.Key)).Select<KeyValuePair<int, AbstractTutorialPart>, int>((Func<KeyValuePair<int, AbstractTutorialPart>, int>) (kvp => kvp.Key)).ToList<int>();
  }
}
