using Backend.Interfaces;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Backend.Managers;

public class GameMechanicsManager : MonoBehaviour, IInitializable
{
  IEnumerator IInitializable.Initialize()
  {
    GameMechanicsManager mechanicsManager = this;
    Object.DontDestroyOnLoad((Object) mechanicsManager.gameObject);
    foreach (Transform transform in mechanicsManager.transform)
      yield return (object) mechanicsManager.StartCoroutine(transform.GetComponent<IInitializable>().Initialize());
    yield return (object) null;
  }
}
