#nullable disable
namespace Backend.Gamedesign;

public class FactionState
{
  public FactionState.FactionBanState factionBanState = FactionState.FactionBanState.Legal;
  public bool isBeingSupported;

  public enum FactionBanState
  {
    Banned,
    Legal,
  }
}
