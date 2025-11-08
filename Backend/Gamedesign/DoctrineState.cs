using Backend.Gamedesign.DoctrinesSystem.Doctrines;
using System;

#nullable disable
namespace Backend.Gamedesign;

[Serializable]
public class DoctrineState : IEquatable<DoctrineState>
{
  public AbstractDoctrine.DoctrineBranchType branch;
  public int number;

  public DoctrineState(DoctrineState doctrineState)
  {
    this.branch = doctrineState.branch;
    this.number = doctrineState.number;
  }

  public DoctrineState()
  {
  }

  public DoctrineState(AbstractDoctrine.DoctrineBranchType branch, int number)
  {
    this.branch = branch;
    this.number = number;
  }

  public static bool operator ==(DoctrineState a, DoctrineState b) => a.Equals((object) b);

  public static bool operator !=(DoctrineState a, DoctrineState b) => !a.Equals((object) b);

  public override string ToString() => $"Branch: {this.branch}; number: {this.number}";

  public override bool Equals(object obj)
  {
    DoctrineState doctrineState = obj as DoctrineState;
    return (object) doctrineState != null && doctrineState.branch == this.branch && doctrineState.number == this.number;
  }

  public override int GetHashCode() => (int) this.branch * 100 + this.number;

  bool IEquatable<DoctrineState>.Equals(DoctrineState other) => this.Equals((object) other);
}
