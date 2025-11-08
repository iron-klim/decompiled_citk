using Backend.Gamedesign.WarButtonsSystem.WarButtons;

#nullable disable
namespace Backend.Gamedesign.WarButtonsSystem;

public class WarButtonDrawInfo
{
  public string title = string.Empty;
  public bool alreadyChecked;
  public string description = string.Empty;
  public bool canBeActivated;
  public AbstractWarButton.WarButtonType buttonDisplayType = AbstractWarButton.WarButtonType.CheckButton;
  public AbstractWarButton.WarButtonPosition buttonPositionType;
  public AbstractWarButton.WarButtonScope buttonScope;
}
