#nullable disable
namespace Backend.Gamedesign.ModifsSystem;

public class ModifDrawInfo
{
  public string title = string.Empty;
  public string descriptionOfEffectsFromModif = string.Empty;
  public string descriptionOfEffectsOnModif = string.Empty;
  public bool isActive;
  public int Id;
  public ModificatorStateType type;
  public ModificatorType modificatorType;
  public int level;
  public float progressToNextLevel;
}
