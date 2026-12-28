#if !NET9_0_OR_GREATER
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace OpenTicker.Utilities.Instrumentation;

/// <summary>Stands in for System.Diagnostics.DiagnosticMethodInfo, which .NET 8 doesn't have.</summary>
internal sealed class DiagnosticMethodInfo
{
  private DiagnosticMethodInfo(string name, string declaringTypeName)
  {
    Name = name;
    DeclaringTypeName = declaringTypeName;
  }

  public string Name { get; }

  public string DeclaringTypeName { get; }

  [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Only the names are read, and a missing method gives null.")]
  public static DiagnosticMethodInfo Create(StackFrame frame) =>
    frame.GetMethod() is { } method ? new DiagnosticMethodInfo(method.Name, method.DeclaringType?.FullName) : null;
}
#endif
