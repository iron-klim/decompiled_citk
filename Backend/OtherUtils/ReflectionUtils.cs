using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

#nullable disable
namespace Backend.OtherUtils;

public static class ReflectionUtils
{
  [MethodImpl(MethodImplOptions.NoInlining)]
  public static IEnumerable<Type> GetTypesByAttributes(Type T)
  {
    return ((IEnumerable<Type>) Assembly.GetAssembly(typeof (ReflectionUtils)).GetTypes()).Where<Type>((Func<Type, bool>) (t => t.IsDefined(T)));
  }
}
