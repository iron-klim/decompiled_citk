#nullable disable
namespace Backend.Gamedesign.DiplomacyButtonsSystem;

public class DiplomacyButtonDrawInfo
{
  public bool isActive;
  public string buttonName = "";
  public string buttonDescription = "";
  public string conditionsText = string.Empty;
  public bool conditionsMet;
  public DiplomacyButtonDrawInfo.DiplomacyButtonType diplomacyButtonType = DiplomacyButtonDrawInfo.DiplomacyButtonType.Diplomatic;

  public enum DiplomacyButtonType
  {
    Military,
    Economic,
    Diplomatic,
  }
}
