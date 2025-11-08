using Backend.Managers;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Frontend.UI;

[RequireComponent(typeof (TMP_InputField))]
public class InputFieldHotkeysBlocker : MonoBehaviour
{
  private void Awake()
  {
    this.GetComponent<TMP_InputField>().onSelect.AddListener((UnityAction<string>) (args => this.StartedEditing()));
    this.GetComponent<TMP_InputField>().onDeselect.AddListener((UnityAction<string>) (args => this.EndedEditing()));
  }

  private void StartedEditing() => HotkeysManager.StartHotKeysBlocking();

  private void EndedEditing() => HotkeysManager.StopHotKeysBlocking();
}
