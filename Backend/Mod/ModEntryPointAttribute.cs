using System;

#nullable disable
namespace Backend.Mod;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class ModEntryPointAttribute : Attribute
{
}
