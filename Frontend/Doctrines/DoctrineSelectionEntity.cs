using Backend.Gamedesign;
using Frontend.Interfaces;
using UnityEngine;

#nullable disable
namespace Frontend.Doctrines;

public class DoctrineSelectionEntity : MonoBehaviour
{
  [SerializeField]
  private DoctrineType doctrine;
  [SerializeField]
  private MonoBehaviour controller;

  public void ShowPopUp() => ((IDoctrineEntityController) this.controller).ShowPopUp(this.doctrine);

  public void HidePopUp() => ((IDoctrineEntityController) this.controller).HidePopUp(this.doctrine);

  public void Press() => ((IDoctrineEntityController) this.controller).Press(this.doctrine);

  public void RepaintSelected(DoctrineType doctrineType)
  {
    this.transform.GetChild(0).gameObject.SetActive(doctrineType == this.doctrine);
  }
}
