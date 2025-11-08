#nullable disable
namespace Backend.Gamedesign.DecisionsSystem;

public class DecisionDrawInfo
{
  public int Id;
  public int pictureNumber;
  public string title = "";
  public string description = "";
  public string result = "";
  public string conditions = string.Empty;
  public bool conditionsMet;
  public int level;
  public DecisionType decisionType = DecisionType.PoliticalDecision;
}
