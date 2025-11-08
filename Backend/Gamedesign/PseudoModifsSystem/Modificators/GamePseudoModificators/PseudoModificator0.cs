using UnityEngine;

#nullable disable
namespace Backend.Gamedesign.PseudoModifsSystem.Modificators.GamePseudoModificators;

[PseudoModificator(0)]
public class PseudoModificator0 : AbstractPseudoModificator
{
  public override PseudoModifDrawInfo GetDrawInfo(GameRules gameRules)
  {
    return new PseudoModifDrawInfo()
    {
      title = nameof (PseudoModificator0),
      description = "Description of PseudoModificator0"
    };
  }

  public override void Tick(GameState gameState, GameRules gameRules)
  {
    Debug.Log((object) "PseudoModificator0 tick");
  }

  public override void OnActivated(GameState gameState, GameRules gameRules)
  {
    Debug.Log((object) "PseudoModificator0 activated");
  }

  public override void OnDeactivated(GameState gameState, GameRules gameRules)
  {
    Debug.Log((object) "PseudoModificator0 deactivated");
  }
}
