using Backend.Gamedesign;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Frontend.Map;

public class AralController : MonoBehaviour, IMapFeature
{
  [SerializeField]
  private MapController mapController;
  [SerializeField]
  private AralController.AralEntity[] aralTypes = new AralController.AralEntity[3];

  private void Awake() => this.mapController.RegisterMapFeature((IMapFeature) this);

  void IMapFeature.Repaint(GameState gameState)
  {
    int num = !gameState.activeModificators.ContainsKey(11) ? 1 : (!gameState.eventsDone.ContainsKey(251) ? (!gameState.eventsDone.ContainsKey(252) ? 1 : 2) : 0);
    for (int index = 0; index < this.aralTypes.Length; ++index)
    {
      foreach (GameObject aralObject in this.aralTypes[index].aralObjects)
        aralObject.SetActive(num == index);
    }
  }

  [Serializable]
  public class AralEntity
  {
    public List<GameObject> aralObjects = new List<GameObject>();
  }
}
