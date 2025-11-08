using Backend.Gamedesign;
using Backend.Gamedesign.Utils;
using Backend.Managers;
using Frontend.ButtonActions;
using Frontend.UI;
using Frontend.UpPanel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

#nullable disable
namespace Frontend.Economy;

public class EconomySceneController : MonoBehaviour
{
  [SerializeField]
  private UpPanelController upPanelController;
  [SerializeField]
  private Slider refinancingRateSlider;
  [SerializeField]
  private Slider vatSlider;
  [SerializeField]
  private GameObject refinancingRateSystem;
  [SerializeField]
  private GameObject vatSystem;
  [SerializeField]
  private GameObject vatAll;
  [SerializeField]
  private GameObject vatSpecial;
  [SerializeField]
  private SimplePopUpShowerWithUpdate importRestrictionDesc;
  [SerializeField]
  private SimplePopUpShowerWithUpdate incomeDesc;
  [SerializeField]
  private SimplePopUpShowerWithUpdate inflationDesc;
  public List<EconomyEntity> entities = new List<EconomyEntity>();
  [SerializeField]
  private TextMeshProUGUI[] groupsTotals;
  [SerializeField]
  private DynamicNumber inflation;
  [SerializeField]
  private DynamicNumber export;
  [SerializeField]
  private DynamicNumber reserve;
  [SerializeField]
  private DynamicNumber loanUS;
  [SerializeField]
  private DynamicNumber loanFr;
  [SerializeField]
  private DynamicNumber loanIMF;
  [SerializeField]
  private SimplePopUpShowerWithUpdate loanUSDesc;
  [SerializeField]
  private SimplePopUpShowerWithUpdate loanFrDesc;
  [SerializeField]
  private SimplePopUpShowerWithUpdate loanIMFDesc;
  [SerializeField]
  private TextMeshProUGUI refinancingRateValue;
  [SerializeField]
  private TextMeshProUGUI vatValue;
  [SerializeField]
  private TextMeshProUGUI income;
  [SerializeField]
  private TextMeshProUGUI outcome;
  [SerializeField]
  private TextMeshProUGUI balance;
  [SerializeField]
  private SimplePopUpShowerWithUpdate usaLoanTake;
  [SerializeField]
  private SimplePopUpShowerWithUpdate franceLoanTake;
  [SerializeField]
  private SimplePopUpShowerWithUpdate imfLoanTake;
  [SerializeField]
  private SimplePopUpShowerWithUpdate usaLoanReturn;
  [SerializeField]
  private SimplePopUpShowerWithUpdate franceLoanReturn;
  [SerializeField]
  private SimplePopUpShowerWithUpdate imfLoanReturn;
  [SerializeField]
  private Button rollbackButton;
  [SerializeField]
  private SimplePopUpShowerWithUpdate vatDesc;
  [SerializeField]
  private SimplePopUpShowerWithUpdate vatAllDesc;
  [SerializeField]
  private SimplePopUpShowerWithUpdate vatSpecialDesc;
  private Dictionary<ExpenseGroup, int> expensesByGroups = new Dictionary<ExpenseGroup, int>();
  private bool initialized;
  private bool shiftWasPressedLastFrame;
  private bool ctrlWasPressedLastFrame;
  private Dictionary<ExpenseType, int> expensesOriginal = new Dictionary<ExpenseType, int>();
  private int refinancingRateOriginal;
  private int vatRateOriginal;
  private VATType vatTypeOriginal;
  public static readonly Color defaultColor = Color.white;
  public static readonly Color changedColor = Color.yellow;

  private bool IsShiftPressed => Keyboard.current.shiftKey.isPressed;

  private bool IsCtrlPressed => Keyboard.current.ctrlKey.isPressed;

  public bool IsChanged(ExpenseType expenseType)
  {
    return !GameStateManager.inst.GameRules.expenseGroups[ExpenseGroup.Fixed].Contains(expenseType) && GameStateManager.inst.GameState.expenses[expenseType] != this.expensesOriginal[expenseType];
  }

  private void RepaintRollbackButton()
  {
    this.rollbackButton.interactable = this.WasAnythingChanged();
  }

  private bool WasAnythingChanged()
  {
    GameState gameState = GameStateManager.inst.GameState;
    return gameState.refinancingRate != this.refinancingRateOriginal || gameState.vatRate != this.vatRateOriginal || gameState.vatType != this.vatTypeOriginal || this.expensesOriginal.Any<KeyValuePair<ExpenseType, int>>((Func<KeyValuePair<ExpenseType, int>, bool>) (k => gameState.expenses[k.Key] != k.Value));
  }

  private void RollbackValues()
  {
    GameState gameState = GameStateManager.inst.GameState;
    gameState.refinancingRate = this.refinancingRateOriginal;
    gameState.vatRate = this.vatRateOriginal;
    gameState.vatType = this.vatTypeOriginal;
    foreach (KeyValuePair<ExpenseType, int> keyValuePair in this.expensesOriginal)
      gameState.expenses[keyValuePair.Key] = keyValuePair.Value;
    this.Repaint();
  }

  public void RollbackButtonClicked()
  {
    MessageManager.inst.AddMessage(new MessageManager.Message()
    {
      messageText = LanguageManager.inst["economic_window", "rollback_question"],
      firstButtonText = LanguageManager.inst["economic_window", "yes"],
      secondButtonText = LanguageManager.inst["economic_window", "no"],
      callBackReceiver = (Action<int>) (value =>
      {
        if (value != 0)
          return;
        this.RollbackValues();
      }),
      buttonsNumber = 2
    });
  }

  private void Start()
  {
    GameState gameState = GameStateManager.inst.GameState;
    GameRules gameRules = GameStateManager.inst.GameRules;
    this.refinancingRateOriginal = gameState.refinancingRate;
    this.vatRateOriginal = gameState.vatRate;
    this.vatTypeOriginal = gameState.vatType;
    this.expensesOriginal = gameState.expenses.Where<KeyValuePair<ExpenseType, int>>((Func<KeyValuePair<ExpenseType, int>, bool>) (k => !gameRules.expenseGroups[ExpenseGroup.Fixed].Contains(k.Key))).ToDictionary<KeyValuePair<ExpenseType, int>, ExpenseType, int>((Func<KeyValuePair<ExpenseType, int>, ExpenseType>) (k => k.Key), (Func<KeyValuePair<ExpenseType, int>, int>) (v => v.Value));
    this.Repaint();
  }

  private void Repaint(ExpenseType? expense = null)
  {
    GameState gameState = GameStateManager.inst.GameState;
    GameRules gameRules = GameStateManager.inst.GameRules;
    EconomyUtils.RecalculateFixedExpenses(gameState);
    if (EconomyUtils.IsImportRestrictionSystemEnabled(gameState))
      this.importRestrictionDesc.ChangeText(LanguageManager.inst["economic_window", "import_restrictions_desc"], LanguageManager.inst["economic_window", "export"]);
    else
      this.importRestrictionDesc.ChangeText(LanguageManager.inst["economic_window", "export"], string.Empty);
    EconomyUtils.BalanceImportExpenses(gameState, gameRules, expense);
    EconomyUtils.ClampExpenses(gameState, gameRules);
    foreach (EconomyEntity entity in this.entities)
      entity.Repaint();
    int num1 = gameState.expenses.Sum<KeyValuePair<ExpenseType, int>>((Func<KeyValuePair<ExpenseType, int>, int>) (val => val.Value));
    int num2 = gameState.gameStateHistory.lastIncome.Sum<KeyValuePair<IncomeSource, int>>((Func<KeyValuePair<IncomeSource, int>, int>) (val => val.Value));
    this.income.text = $"{num2:+0;-#}";
    StringBuilder stringBuilder = new StringBuilder();
    foreach (KeyValuePair<IncomeSource, int> keyValuePair in gameState.gameStateHistory.lastIncome)
    {
      stringBuilder.Append(LanguageManager.inst["income_source_names", keyValuePair.Key.ToString()]);
      stringBuilder.Append(": ");
      stringBuilder.Append(keyValuePair.Value.ToString());
      int num3 = gameState.gameStateHistory.lastIncomeChange.ContainsKey(keyValuePair.Key) ? gameState.gameStateHistory.lastIncomeChange[keyValuePair.Key] : 0;
      string str = num3 >= 0 ? "#006400" : "#FF0000";
      stringBuilder.Append($"<color={str}>");
      stringBuilder.AppendFormat(" ({0:+0;-#})", (object) num3);
      stringBuilder.Append("</color>");
      stringBuilder.AppendLine();
    }
    this.incomeDesc.ChangeText(stringBuilder.ToString(), LanguageManager.inst["economic_window", "income"]);
    (string title, string description) inflationText = EconomyUtils.GetInflationText(gameState);
    this.inflationDesc.ChangeText(inflationText.description, inflationText.title);
    this.outcome.text = $"-{num1}";
    this.inflation.ChangeValue(Mathf.RoundToInt((float) (((double) gameState.PriceIndex - 1.0) * 100.0)));
    this.balance.text = $"{num2 - num1:+0;-#}";
    this.reserve.ChangeValue(gameState.Reserve);
    this.export.ChangeValue(EconomyUtils.GetRevenueFromExport(gameState));
    (string description, string title) loanText1 = EconomyUtils.GetLoanText(gameState, LoanType.France);
    this.loanFr.ChangeValue(gameState.FraLoan);
    this.loanFrDesc.ChangeText(loanText1.description, loanText1.title);
    (string description, string title) loanText2 = EconomyUtils.GetLoanText(gameState, LoanType.USA);
    this.loanUS.ChangeValue(gameState.USLoan);
    this.loanUSDesc.ChangeText(loanText2.description, loanText2.title);
    (string description, string title) loanText3 = EconomyUtils.GetLoanText(gameState, LoanType.IMF);
    this.loanIMF.ChangeValue(gameState.IMFLoan);
    this.loanIMFDesc.ChangeText(loanText3.description, loanText3.title);
    EconomyUtils.GetExpensesByGroups(gameState, gameRules, this.expensesByGroups);
    for (int key = 0; key < this.groupsTotals.Length; ++key)
    {
      if ((UnityEngine.Object) this.groupsTotals[key] != (UnityEngine.Object) null)
        this.groupsTotals[key].text = this.expensesByGroups[(ExpenseGroup) key].ToString();
    }
    RepaintRefinancingRateSystem();
    RepaintVATSystem();
    this.initialized = true;
    this.RepaintLoanButtons();
    this.RepaintRollbackButton();
    this.upPanelController.Repaint();

    void RepaintRefinancingRateSystem()
    {
      if (!EconomyUtils.CanChangeRefinancingRate(gameState))
      {
        this.refinancingRateSystem.SetActive(false);
      }
      else
      {
        this.refinancingRateSystem.SetActive(true);
        this.refinancingRateSlider.SetValueWithoutNotify((float) gameState.refinancingRate);
        this.refinancingRateValue.text = string.Format($"{gameState.refinancingRate}%");
        this.refinancingRateValue.color = gameState.refinancingRate != this.refinancingRateOriginal ? EconomySceneController.changedColor : EconomySceneController.defaultColor;
      }
    }

    void RepaintVATSystem()
    {
      if (!EconomyUtils.CanChangeVATRate(gameState))
      {
        this.vatSystem.SetActive(false);
        this.vatAll.SetActive(false);
        this.vatSpecial.SetActive(false);
      }
      else
      {
        this.vatSystem.SetActive(true);
        this.vatSlider.SetValueWithoutNotify((float) gameState.vatRate);
        this.vatValue.text = string.Format($"{gameState.vatRate}%");
        this.vatValue.color = gameState.vatRate != this.vatRateOriginal ? EconomySceneController.changedColor : EconomySceneController.defaultColor;
        if (gameState.vatType == VATType.All)
        {
          this.vatAll.SetActive(true);
          this.vatSpecial.SetActive(false);
          this.vatAllDesc.ChangeText(EconomyUtils.GetVatTypeDesc(gameState), LanguageManager.inst["economic_window", "vat_all"]);
        }
        else
        {
          this.vatAll.SetActive(false);
          this.vatSpecial.SetActive(true);
          this.vatSpecialDesc.ChangeText(EconomyUtils.GetVatTypeDesc(gameState), LanguageManager.inst["economic_window", "vat_special"]);
        }
        this.vatDesc.ChangeText(EconomyUtils.GetVatDesc(gameState), LanguageManager.inst["economic_window", "vat"]);
      }
    }
  }

  private void Update()
  {
    if (this.IsShiftPressed != this.shiftWasPressedLastFrame)
      this.RepaintLoanButtons();
    this.shiftWasPressedLastFrame = this.IsShiftPressed;
    if (this.IsCtrlPressed != this.ctrlWasPressedLastFrame)
      this.RepaintLoanButtons();
    this.ctrlWasPressedLastFrame = this.IsCtrlPressed;
  }

  private void RepaintLoanButtons()
  {
    int loanAmount = 10 * (this.IsCtrlPressed ? 5 : (this.IsShiftPressed ? 10 : 1));
    (bool isActive, string description) loanButtonStatus1 = EconomyUtils.GetLoanButtonStatus(GameStateManager.inst.GameState, LoanType.USA, true, loanAmount);
    this.usaLoanTake.ChangeText(loanButtonStatus1.description, LanguageManager.inst["economic_window", "take_loan"]);
    this.usaLoanTake.GetComponent<Button>().interactable = loanButtonStatus1.isActive;
    this.usaLoanTake.GetComponent<Button>().onClick.RemoveAllListeners();
    this.usaLoanTake.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.TakeDebt(LoanType.USA, loanAmount)));
    (bool isActive, string description) loanButtonStatus2 = EconomyUtils.GetLoanButtonStatus(GameStateManager.inst.GameState, LoanType.USA, false, loanAmount);
    this.usaLoanReturn.ChangeText(loanButtonStatus2.description, LanguageManager.inst["economic_window", "return_loan"]);
    this.usaLoanReturn.GetComponent<Button>().interactable = loanButtonStatus2.isActive;
    this.usaLoanReturn.GetComponent<Button>().onClick.RemoveAllListeners();
    this.usaLoanReturn.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.ReturnDebt(LoanType.USA, loanAmount)));
    (bool isActive, string description) loanButtonStatus3 = EconomyUtils.GetLoanButtonStatus(GameStateManager.inst.GameState, LoanType.France, true, loanAmount);
    this.franceLoanTake.ChangeText(loanButtonStatus3.description, LanguageManager.inst["economic_window", "take_loan"]);
    this.franceLoanTake.GetComponent<Button>().interactable = loanButtonStatus3.isActive;
    this.franceLoanTake.GetComponent<Button>().onClick.RemoveAllListeners();
    this.franceLoanTake.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.TakeDebt(LoanType.France, loanAmount)));
    (bool isActive, string description) loanButtonStatus4 = EconomyUtils.GetLoanButtonStatus(GameStateManager.inst.GameState, LoanType.France, false, loanAmount);
    this.franceLoanReturn.ChangeText(loanButtonStatus4.description, LanguageManager.inst["economic_window", "return_loan"]);
    this.franceLoanReturn.GetComponent<Button>().interactable = loanButtonStatus4.isActive;
    this.franceLoanReturn.GetComponent<Button>().onClick.RemoveAllListeners();
    this.franceLoanReturn.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.ReturnDebt(LoanType.France, loanAmount)));
    (bool isActive, string description) loanButtonStatus5 = EconomyUtils.GetLoanButtonStatus(GameStateManager.inst.GameState, LoanType.IMF, true, loanAmount);
    this.imfLoanTake.ChangeText(loanButtonStatus5.description, LanguageManager.inst["economic_window", "take_loan"]);
    this.imfLoanTake.GetComponent<Button>().interactable = loanButtonStatus5.isActive;
    this.imfLoanTake.GetComponent<Button>().onClick.RemoveAllListeners();
    this.imfLoanTake.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.TakeDebt(LoanType.IMF, loanAmount)));
    (bool isActive, string description) loanButtonStatus6 = EconomyUtils.GetLoanButtonStatus(GameStateManager.inst.GameState, LoanType.IMF, false, loanAmount);
    this.imfLoanReturn.ChangeText(loanButtonStatus6.description, LanguageManager.inst["economic_window", "return_loan"]);
    this.imfLoanReturn.GetComponent<Button>().interactable = loanButtonStatus6.isActive;
    this.imfLoanReturn.GetComponent<Button>().onClick.RemoveAllListeners();
    this.imfLoanReturn.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.ReturnDebt(LoanType.IMF, loanAmount)));
  }

  public void ValueChanged(ExpenseType expense) => this.Repaint(new ExpenseType?(expense));

  public void RefinancingRateAddedValue(int delta)
  {
    if (!this.initialized)
      return;
    GameStateManager.inst.GameState.refinancingRate = Mathf.Clamp(delta + GameStateManager.inst.GameState.refinancingRate, 0, 50);
    this.Repaint();
  }

  public void RefinancingRateChanded(float newValue)
  {
    if (!this.initialized)
      return;
    GameStateManager.inst.GameState.refinancingRate = Mathf.RoundToInt(newValue);
    this.Repaint();
  }

  public void VATAddedValue(int delta)
  {
    if (!this.initialized)
      return;
    GameStateManager.inst.GameState.vatRate = Mathf.Clamp(delta + GameStateManager.inst.GameState.vatRate, 0, 30);
    this.Repaint();
  }

  public void VATChanged(float newValue)
  {
    if (!this.initialized)
      return;
    GameStateManager.inst.GameState.vatRate = Mathf.RoundToInt(newValue);
    this.Repaint();
  }

  public void VATTypeChanged()
  {
    if (!this.initialized)
      return;
    GameStateManager.inst.GameState.vatType = GameStateManager.inst.GameState.vatType == VATType.All ? VATType.HarmfulOnly : VATType.All;
    this.Repaint();
  }

  public void TakeDebt(LoanType loanType, int amount)
  {
    EconomyUtils.ChangeLoan(GameStateManager.inst.GameState, loanType, true, amount);
    this.Repaint();
  }

  public void ReturnDebt(LoanType loanType, int amount)
  {
    EconomyUtils.ChangeLoan(GameStateManager.inst.GameState, loanType, false, amount);
    this.Repaint();
  }
}
