using System.Runtime.CompilerServices;

// Lets the Windows test project call the internal Orchestrator directly.
[assembly: InternalsVisibleTo("WinInspector.Windows.Tests")]
