using Backend.Interfaces;
using Frontend.InputManagement;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
namespace Backend.Managers;

public class MessageManager : MonoBehaviour, IInitializable
{
  private MessageManager.Message currentlyDisplayed;
  public static MessageManager inst;
  private Queue<MessageManager.Message> messages = new Queue<MessageManager.Message>();
  [SerializeField]
  private TextMeshProUGUI[] buttonsTexts;
  [SerializeField]
  private GameObject[] buttons;
  [SerializeField]
  private TextMeshProUGUI mainText;
  [SerializeField]
  private TextMeshProUGUI headerText;
  private float timeLeft;

  IEnumerator IInitializable.Initialize()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    MessageManager messageManager = this;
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
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) messageManager.gameObject);
    MessageManager.inst = messageManager;
    // ISSUE: reference to a compiler-generated method
    SceneManager.activeSceneChanged += new UnityAction<Scene, Scene>(messageManager.\u003CBackend\u002EInterfaces\u002EIInitializable\u002EInitialize\u003Eb__8_0);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private void ChangeActiveCamera()
  {
    this.GetComponent<Canvas>().worldCamera = Camera.main;
    this.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceCamera;
  }

  public void AddMessage(MessageManager.Message message)
  {
    if (this.currentlyDisplayed != null)
      this.messages.Enqueue(message);
    else
      this.DisplayMessage(message);
  }

  private void DisplayMessage(MessageManager.Message message)
  {
    InputManager.inst.AddProhibition(InputProhibitionType.MessageManagerActive);
    GlobalTimeManager.inst.AddProhibition(GlobalTimeManager.TimeFlowProhibition.MessageManagerOpen);
    this.gameObject.SetActive(true);
    this.currentlyDisplayed = message;
    this.buttons[0].SetActive(this.currentlyDisplayed.buttonsNumber == 2);
    this.buttons[1].SetActive(this.currentlyDisplayed.buttonsNumber == 2);
    this.buttons[2].SetActive(this.currentlyDisplayed.buttonsNumber == 1);
    this.mainText.SetText(message.messageText);
    this.headerText.SetText(message.headerText);
    if (this.currentlyDisplayed.isTimer)
      this.timeLeft = (float) this.currentlyDisplayed.timerSeconds;
    if (this.currentlyDisplayed.buttonsNumber == 2)
    {
      this.buttonsTexts[1].SetText(message.secondButtonText);
      if (this.currentlyDisplayed.isTimer)
        this.buttonsTexts[0].SetText($"{message.firstButtonText} ({this.currentlyDisplayed.timerSeconds})");
      else
        this.buttonsTexts[0].SetText(message.firstButtonText);
    }
    else if (this.currentlyDisplayed.isTimer)
      this.buttonsTexts[2].SetText($"{message.firstButtonText} ({this.currentlyDisplayed.timerSeconds})");
    else
      this.buttonsTexts[2].SetText(message.firstButtonText);
  }

  private void Update()
  {
    if (this.currentlyDisplayed == null || !this.currentlyDisplayed.isTimer)
      return;
    this.timeLeft -= Time.deltaTime;
    if ((double) this.timeLeft <= 0.0)
      this.NextMessage(this.currentlyDisplayed.buttonsNumber == 2 ? 0 : 2);
    else
      this.buttonsTexts[this.currentlyDisplayed.buttonsNumber == 2 ? 0 : 2].SetText($"{this.currentlyDisplayed.firstButtonText} ({Mathf.RoundToInt(this.timeLeft)})");
  }

  public void NextMessage(int number)
  {
    if (this.currentlyDisplayed.callBackReceiver != null)
      this.currentlyDisplayed.callBackReceiver(number);
    this.currentlyDisplayed = (MessageManager.Message) null;
    if (this.messages.Count > 0)
    {
      this.DisplayMessage(this.messages.Dequeue());
    }
    else
    {
      InputManager.inst.RemoveProhibition(InputProhibitionType.MessageManagerActive);
      GlobalTimeManager.inst.RemoveProhibition(GlobalTimeManager.TimeFlowProhibition.MessageManagerOpen);
      this.gameObject.SetActive(false);
    }
  }

  public class Message
  {
    public Action<int> callBackReceiver;
    public bool isTimer;
    public int timerSeconds;
    public int buttonsNumber = 1;
    public string firstButtonText = "";
    public string secondButtonText = "";
    public string messageText = "";
    public string headerText = "";

    public Message(string messageText = "", string headerText = "", string firstButtonText = "OK")
    {
      this.messageText = messageText;
      this.headerText = headerText;
      this.firstButtonText = firstButtonText;
    }

    public Message()
    {
    }
  }
}
