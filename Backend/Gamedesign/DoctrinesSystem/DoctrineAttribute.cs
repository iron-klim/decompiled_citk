using System;

#nullable disable
namespace Backend.Gamedesign.DoctrinesSystem;

[AttributeUsage(AttributeTargets.Class)]
public class DoctrineAttribute : Attribute
{
  public DoctrineType doctrineType;

  public DoctrineAttribute(DoctrineType doctrineType) => this.doctrineType = doctrineType;
}
