using Backend.Gamedesign;
using Backend.Managers;
using Frontend.Interfaces;
using Frontend.SceneLoadManagement;
using UnityEngine;

#nullable disable
namespace Frontend.Doctrines;

public class DoctrineSelectionSceneLocalController : MonoBehaviour, IDoctrineEntityController
{
  public void ShowPopUp(DoctrineType doctrine)
  {
    PopUpWindowManager.inst.Show(LanguageManager.inst["doctrine_type_names", $"doctrine{(int) doctrine}"], "", (MonoBehaviour) this);
  }

  public void HidePopUp(DoctrineType doctrine)
  {
    PopUpWindowManager.inst.Hide((MonoBehaviour) this);
  }

  public void Press(DoctrineType doctrine)
  {
    PopUpWindowManager.inst.Hide((MonoBehaviour) this);
    DoctrineSceneLocalController.currentDoctrine = doctrine;
    SceneLoadManager.inst.LoadScene(10, 0.0f, displayAnimation: false);
  }
}
