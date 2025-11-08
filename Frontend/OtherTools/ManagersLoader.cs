using Backend.Interfaces;
using Frontend.SceneLoadManagement;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Frontend.OtherTools;

public class ManagersLoader : MonoBehaviour
{
  public List<MonoBehaviour> managers;

  private void Awake() => this.StartCoroutine("Load");

  private IEnumerator Load()
  {
    ManagersLoader managersLoader = this;
    foreach (MonoBehaviour manager in managersLoader.managers)
      yield return (object) managersLoader.StartCoroutine(((IInitializable) manager).Initialize());
    managersLoader.EndLoading();
  }

  public void EndLoading()
  {
    SceneLoadManager.inst.LoadScene(1, 1f, ignoreUnloadingAnimation: true);
  }
}
