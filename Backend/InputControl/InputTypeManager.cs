using Backend.Interfaces;
using Backend.Managers;
using Backend.Managers.Steam;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

#nullable disable
namespace Backend.InputControl;

public class InputTypeManager : MonoBehaviour, IInitializable
{
  public InputTypeManager.InputType inputType;
  public GamePadMouse gamePadMouseController;
  public static InputTypeManager inst;
  private List<InputDevice> devices = new List<InputDevice>();
  private bool isReady;

  public (string, List<InputDevice>) GetScheme() => (this.inputType.ToString(), this.devices);

  private void Init()
  {
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
    InputTypeManager.inst = this;
    List<InputTypeManager.InputType> possibleTypes = new List<InputTypeManager.InputType>();
    if (SteamManager.Instance.IsSteamDeck)
    {
      possibleTypes.Add(InputTypeManager.InputType.KeyboradMouse);
    }
    else
    {
      bool flag = UnityEngine.InputSystem.InputSystem.devices.Any<InputDevice>((Func<InputDevice, bool>) (device => device.native && device is Mouse));
      int num = UnityEngine.InputSystem.InputSystem.devices.Any<InputDevice>((Func<InputDevice, bool>) (device => device.native && device is Touchscreen)) ? 1 : 0;
      UnityEngine.InputSystem.InputSystem.devices.Any<InputDevice>((Func<InputDevice, bool>) (device => device.native && device is Gamepad));
      if (flag)
        possibleTypes.Add(InputTypeManager.InputType.KeyboradMouse);
      if (num != 0)
        possibleTypes.Add(InputTypeManager.InputType.Touch);
    }
    this.AskUser(possibleTypes);
  }

  public void GetUserAnswer(InputTypeManager.InputType inputType)
  {
    this.gamePadMouseController.Init(inputType == InputTypeManager.InputType.MouseFake);
    this.inputType = inputType;
    foreach (InputDevice device1 in UnityEngine.InputSystem.InputSystem.devices)
    {
      if (device1.name == "VirtualMouse")
      {
        if (inputType == InputTypeManager.InputType.MouseFake)
        {
          UnityEngine.InputSystem.InputSystem.EnableDevice(device1);
          this.devices.Add(device1);
        }
      }
      else
      {
        switch (device1)
        {
          case Mouse device2:
            if (inputType == InputTypeManager.InputType.KeyboradMouse)
            {
              UnityEngine.InputSystem.InputSystem.EnableDevice((InputDevice) device2);
              this.devices.Add((InputDevice) device2);
              continue;
            }
            UnityEngine.InputSystem.InputSystem.DisableDevice((InputDevice) device2);
            continue;
          case Touchscreen device3:
            if (inputType == InputTypeManager.InputType.Touch)
            {
              UnityEngine.InputSystem.InputSystem.EnableDevice((InputDevice) device3);
              this.devices.Add((InputDevice) device3);
              continue;
            }
            continue;
          case Gamepad device4:
            UnityEngine.InputSystem.InputSystem.EnableDevice((InputDevice) device4);
            this.devices.Add((InputDevice) device4);
            continue;
          case Joystick device5:
            if (inputType == InputTypeManager.InputType.MouseFake)
            {
              UnityEngine.InputSystem.InputSystem.EnableDevice((InputDevice) device5);
              this.devices.Add((InputDevice) device5);
              continue;
            }
            continue;
          case Keyboard keyboard:
            this.devices.Add((InputDevice) keyboard);
            continue;
          default:
            continue;
        }
      }
    }
    this.isReady = true;
  }

  private void AskUser(List<InputTypeManager.InputType> possibleTypes)
  {
    if (possibleTypes.Count == 3)
      possibleTypes.Remove(InputTypeManager.InputType.MouseFake);
    if (possibleTypes.Count == 1)
    {
      this.GetUserAnswer(possibleTypes[0]);
    }
    else
    {
      if (possibleTypes.Count != 2)
        return;
      MessageManager.inst.AddMessage(new MessageManager.Message()
      {
        messageText = LanguageManager.inst["input_management", "input_user_question"],
        buttonsNumber = 2,
        firstButtonText = LanguageManager.inst["input_management", possibleTypes[0].ToString()],
        secondButtonText = LanguageManager.inst["input_management", possibleTypes[1].ToString()],
        callBackReceiver = (Action<int>) (result =>
        {
          if (result == 0)
            this.GetUserAnswer(possibleTypes[0]);
          else
            this.GetUserAnswer(possibleTypes[1]);
        })
      });
    }
  }

  private IEnumerator WaitForTheUsersAnswer()
  {
    while (!this.isReady)
      yield return (object) 0;
  }

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    InputTypeManager inputTypeManager = this;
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
    inputTypeManager.Init();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) inputTypeManager.StartCoroutine(inputTypeManager.WaitForTheUsersAnswer());
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  public enum InputType
  {
    KeyboradMouse,
    Touch,
    MouseFake,
  }
}
