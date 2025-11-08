using System;
using System.Collections.Generic;
using System.Reflection;

#nullable disable
namespace Backend.Gamedesign.WarButtonsSystem.WarButtons;

public abstract class AbstractWarButton
{
  public abstract AbstractWarButton.WarButtonType ButtonDisplayType { get; }

  public abstract AbstractWarButton.WarButtonPosition ButtonPositionType { get; }

  public abstract AbstractWarButton.WarButtonScope ButtonScope { get; }

  public WarButtonsTypes Type
  {
    get
    {
      return ((WarButtonAttribute) Attribute.GetCustomAttribute((MemberInfo) this.GetType(), typeof (WarButtonAttribute))).Id;
    }
  }

  public virtual WarButtonDrawInfo GetButtonDrawInfo(
    GameState gameState,
    Wars war,
    int sectorNumber)
  {
    WarButtonDrawInfo buttonDrawInfo = new WarButtonDrawInfo()
    {
      buttonDisplayType = this.ButtonDisplayType,
      buttonPositionType = this.ButtonPositionType,
      buttonScope = this.ButtonScope
    };
    if (this.ButtonDisplayType == AbstractWarButton.WarButtonType.CheckButton)
      buttonDrawInfo.alreadyChecked = this.ButtonScope == AbstractWarButton.WarButtonScope.Sector ? gameState.currentWars[war].sectors[sectorNumber].activateButtons.Contains(this.Type) : gameState.currentWars[war].activateButtons.Contains(this.Type);
    return buttonDrawInfo;
  }

  public virtual void DoButtonInfluence(GameState gameState, Wars war, int sectorNumber)
  {
  }

  public virtual bool IsDisplayed(GameState gameState, Wars war, int sectorNumber) => true;

  public virtual void ProcessPress(GameState gameState, Wars war, int sectorNumber)
  {
    if (this.ButtonDisplayType != AbstractWarButton.WarButtonType.CheckButton)
      return;
    if (this.ButtonScope == AbstractWarButton.WarButtonScope.War)
    {
      HashSet<WarButtonsTypes> activateButtons = gameState.currentWars[war].activateButtons;
      if (activateButtons.Contains(this.Type))
        activateButtons.Remove(this.Type);
      else
        activateButtons.Add(this.Type);
    }
    else
    {
      HashSet<WarButtonsTypes> activateButtons = gameState.currentWars[war].sectors[sectorNumber].activateButtons;
      if (activateButtons.Contains(this.Type))
        activateButtons.Remove(this.Type);
      else
        activateButtons.Add(this.Type);
    }
  }

  public enum WarButtonPosition
  {
    AllySide,
    OpponentSide,
  }

  public enum WarButtonType
  {
    OneTimeButton,
    CheckButton,
  }

  public enum WarButtonScope
  {
    War,
    Sector,
  }
}
