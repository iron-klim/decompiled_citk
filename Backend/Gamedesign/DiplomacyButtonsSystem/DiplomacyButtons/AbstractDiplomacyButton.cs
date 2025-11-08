using Backend.Gamedesign.Utils;
using System;
using System.Collections.Generic;
using System.Reflection;

#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem.DiplomacyButtons;

public abstract class AbstractDiplomacyButton
{
  public int Id
  {
    get
    {
      return ((DiplomacyButtonAttribute) Attribute.GetCustomAttribute((MemberInfo) this.GetType(), typeof (DiplomacyButtonAttribute))).Id;
    }
  }

  public virtual int Order => 0;

  public abstract Backend.Gamedesign.DiplomacyButtonType ButtonType { get; }

  public abstract bool CheckDisplayConditions(GameState gameState, Countries country);

  public abstract DiplomacyButtonDrawInfo GetButtonDrawInfo(GameState gameState, Countries country);

  public virtual void DoButton(GameState gameState, Countries country)
  {
    CountryUtils.MakeBoundaryForCountry(gameState, country);
  }

  public virtual void DoInfluence(GameState gameState, Countries country)
  {
  }

  public virtual int GetExpenses(GameState gameState, Countries country) => 0;

  protected void ToggleButton(GameState gameState, Countries country)
  {
    if (this.ButtonType != Backend.Gamedesign.DiplomacyButtonType.CheckButton)
      throw new InvalidOperationException("Wrong button type, this method can only be called for buttons with type CheckButton");
    if (this.IsButtonActive(gameState, country))
      this.DeactivateButton(gameState, country);
    else
      this.ActivateButton(gameState, country);
  }

  protected bool IsButtonAccepted(GameState gameState, Countries country)
  {
    if (this.ButtonType != Backend.Gamedesign.DiplomacyButtonType.OneTimeButton)
      throw new InvalidOperationException("Wrong button type, this method can only be called for buttons with type OneTimeButton");
    return gameState.acceptedDiplomacyButtons.ContainsKey(this.Id) && gameState.acceptedDiplomacyButtons[this.Id].ContainsKey(country);
  }

  protected bool IsButtonActive(GameState gameState, Countries country)
  {
    if (this.ButtonType != Backend.Gamedesign.DiplomacyButtonType.CheckButton)
      throw new InvalidOperationException("Wrong button type, this method can only be called for buttons with type CheckButton");
    return gameState.activeDiplomacyButtons.ContainsKey(this.Id) && gameState.activeDiplomacyButtons[this.Id].ContainsKey(country);
  }

  protected void ActivateButton(GameState gameState, Countries country)
  {
    if (this.ButtonType != Backend.Gamedesign.DiplomacyButtonType.CheckButton)
      throw new InvalidOperationException("Wrong button type, this method can only be called for buttons with type CheckButton");
    if (!gameState.activeDiplomacyButtons.ContainsKey(this.Id))
      gameState.activeDiplomacyButtons.Add(this.Id, new Dictionary<Countries, DiplomacyButtonState>());
    gameState.activeDiplomacyButtons[this.Id].Add(country, new DiplomacyButtonState());
  }

  protected void AccepteButton(GameState gameState, Countries country)
  {
    if (this.ButtonType != Backend.Gamedesign.DiplomacyButtonType.OneTimeButton)
      throw new InvalidOperationException("Wrong button type, this method can only be called for buttons with type OnceTimeButton");
    if (gameState?.acceptedDiplomacyButtons == null)
      throw new ArgumentNullException("acceptedDiplomacyButtons");
    Dictionary<Countries, DiplomacyAcceptedButtonState> dictionary;
    if (!gameState.acceptedDiplomacyButtons.TryGetValue(this.Id, out dictionary))
    {
      dictionary = new Dictionary<Countries, DiplomacyAcceptedButtonState>();
      gameState.acceptedDiplomacyButtons[this.Id] = dictionary;
    }
    if (dictionary.ContainsKey(country))
      return;
    dictionary.Add(country, new DiplomacyAcceptedButtonState());
  }

  protected void DeactivateButton(GameState gameState, Countries country)
  {
    if (this.ButtonType != Backend.Gamedesign.DiplomacyButtonType.CheckButton)
      throw new InvalidOperationException("Wrong button type, this method can only be called for buttons with type CheckButton");
    if (!gameState.activeDiplomacyButtons.ContainsKey(this.Id))
      gameState.activeDiplomacyButtons.Add(this.Id, new Dictionary<Countries, DiplomacyButtonState>());
    gameState.activeDiplomacyButtons[this.Id].Remove(country);
    if (gameState.activeDiplomacyButtons[this.Id].Count > 0)
      return;
    gameState.activeDiplomacyButtons.Remove(this.Id);
  }

  protected void SetTimeout(GameState gameState, Countries country, DateTime timeout)
  {
    DateTime dateTime = timeout.AddDays((double) (1 - timeout.Day));
    Dictionary<Countries, DiplomacyAcceptedButtonState> dictionary;
    if (!gameState.acceptedDiplomacyButtons.TryGetValue(this.Id, out dictionary))
    {
      dictionary = new Dictionary<Countries, DiplomacyAcceptedButtonState>();
      gameState.acceptedDiplomacyButtons.Add(this.Id, dictionary);
    }
    DiplomacyAcceptedButtonState acceptedButtonState;
    if (!dictionary.TryGetValue(country, out acceptedButtonState))
    {
      acceptedButtonState = new DiplomacyAcceptedButtonState();
      dictionary[country] = acceptedButtonState;
    }
    acceptedButtonState.endingDate = new DateTime?(dateTime);
  }

  protected DateTime? GetTimeout(GameState gameState, Countries country)
  {
    if (!gameState.acceptedDiplomacyButtons.ContainsKey(this.Id))
      gameState.acceptedDiplomacyButtons.Add(this.Id, new Dictionary<Countries, DiplomacyAcceptedButtonState>());
    return gameState.acceptedDiplomacyButtons[this.Id].ContainsKey(country) ? gameState.acceptedDiplomacyButtons[this.Id][country].endingDate : new DateTime?();
  }
}
