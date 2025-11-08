using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Backend.Gamedesign;

[SerializeField]
public class PoliticPositionsState
{
  [JsonProperty]
  private Dictionary<PoliticPosition, Characters?> positionToCharacter = new Dictionary<PoliticPosition, Characters?>();
  [JsonProperty]
  private Dictionary<Characters, PoliticPosition?> characterToPosition = new Dictionary<Characters, PoliticPosition?>();

  private void FreeCharacter(Characters character)
  {
    PoliticPosition? nullable = this.characterToPosition[character];
    if (!nullable.HasValue)
      return;
    this.characterToPosition[character] = new PoliticPosition?();
    this.positionToCharacter[nullable.Value] = new Characters?();
  }

  private void FreePosition(PoliticPosition position)
  {
    Characters? nullable = this.positionToCharacter[position];
    if (!nullable.HasValue)
      return;
    this.characterToPosition[nullable.Value] = new PoliticPosition?();
    this.positionToCharacter[position] = new Characters?();
  }

  private void AssociatePositionAndCharacter(Characters character, PoliticPosition position)
  {
    this.characterToPosition[character] = new PoliticPosition?(position);
    this.positionToCharacter[position] = new Characters?(character);
  }

  private void ChangeValue(Characters? character, PoliticPosition? position)
  {
    if (character.HasValue)
      this.FreeCharacter(character.Value);
    if (position.HasValue)
      this.FreePosition(position.Value);
    if (!position.HasValue || !character.HasValue)
      return;
    this.AssociatePositionAndCharacter(character.Value, position.Value);
  }

  public Characters? this[PoliticPosition position]
  {
    get
    {
      if (!this.positionToCharacter.ContainsKey(position))
        this.positionToCharacter.Add(position, new Characters?());
      return this.positionToCharacter[position];
    }
    set => this.ChangeValue(value, new PoliticPosition?(position));
  }

  public PoliticPosition? this[Characters character]
  {
    get
    {
      if (!this.characterToPosition.ContainsKey(character))
        this.characterToPosition.Add(character, new PoliticPosition?());
      return this.characterToPosition[character];
    }
    set => this.ChangeValue(new Characters?(character), value);
  }
}
