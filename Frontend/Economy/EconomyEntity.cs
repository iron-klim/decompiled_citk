using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Economy;

public class EconomyEntity : MonoBehaviour
{
  [SerializeField]
  private EconomySceneController controller;
  [SerializeField]
  private Slider slider;
  [SerializeField]
  private TextMeshProUGUI value;
  [SerializeField]
  private TextMeshProUGUI header;
  [SerializeField]
  private ExpenseType expenseType;
  [SerializeField]
  private GameObject popUpPlace;
  [SerializeField]
  private bool isRightSidedPopUp = true;
  private bool initialized;

  private bool IsShiftPressed => Keyboard.current.shiftKey.isPressed;

  private bool IsCtrlPressed => Keyboard.current.ctrlKey.isPressed;

  public void MouseEnter()
  {
    PopUpWindowManager.inst.Show(LanguageManager.inst["expense_desc", $"expense_type{(int) this.expenseType}"], LanguageManager.inst["expense_type", $"expense_type{(int) this.expenseType}"], (MonoBehaviour) this, new Vector3?(this.popUpPlace.transform.position), this.isRightSidedPopUp);
  }

  public void MouseExit() => PopUpWindowManager.inst.Hide((MonoBehaviour) this);

  private void Awake() => this.Init();

  private void Init()
  {
    this.header.text = LanguageManager.inst["expense_type", $"expense_type{(int) this.expenseType}"];
    this.controller.entities.Add(this);
  }

  public void Repaint()
  {
    this.slider.wholeNumbers = false;
    this.slider.minValue = 0.0f;
    this.slider.maxValue = 1f;
    this.slider.SetValueWithoutNotify(Mathf.InverseLerp((float) EconomyUtils.GetMinInvestment(GameStateManager.inst.GameState, GameStateManager.inst.GameRules, this.expenseType), (float) EconomyUtils.GetMaxInvestment(GameStateManager.inst.GameState, GameStateManager.inst.GameRules, this.expenseType), (float) GameStateManager.inst.GameState.expenses[this.expenseType]));
    this.slider.interactable = !GameStateManager.inst.GameRules.expenseGroups[ExpenseGroup.Fixed].Contains(this.expenseType);
    this.value.text = GameStateManager.inst.GameState.expenses[this.expenseType].ToString();
    this.value.color = this.controller.IsChanged(this.expenseType) ? EconomySceneController.changedColor : EconomySceneController.defaultColor;
    this.initialized = true;
  }

  public void SliderValueChanged()
  {
    if (!this.initialized)
      return;
    int num = Mathf.RoundToInt(Mathf.Lerp((float) (EconomyUtils.GetMinInvestment(GameStateManager.inst.GameState, GameStateManager.inst.GameRules, this.expenseType) / 10), (float) (EconomyUtils.GetMaxInvestment(GameStateManager.inst.GameState, GameStateManager.inst.GameRules, this.expenseType) / 10), this.slider.value)) * 10;
    GameStateManager.inst.GameState.expenses[this.expenseType] = num;
    this.value.text = num.ToString();
    this.controller.ValueChanged(this.expenseType);
  }

  public void AddTenToCurrentValue(bool isMinus)
  {
    int num1 = this.IsCtrlPressed ? 5 : (this.IsShiftPressed ? 10 : 1);
    int num2 = Mathf.Clamp(GameStateManager.inst.GameState.expenses[this.expenseType] + (isMinus ? -10 : 10) * num1, EconomyUtils.GetMinInvestment(GameStateManager.inst.GameState, GameStateManager.inst.GameRules, this.expenseType), EconomyUtils.GetMaxInvestment(GameStateManager.inst.GameState, GameStateManager.inst.GameRules, this.expenseType));
    GameStateManager.inst.GameState.expenses[this.expenseType] = num2;
    this.Repaint();
    this.controller.ValueChanged(this.expenseType);
  }
}
