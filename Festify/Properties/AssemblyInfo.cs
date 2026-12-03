using System.Runtime.CompilerServices;

//expose internal members to the test and layout check assemblies
[assembly: InternalsVisibleTo("Festify.Tests")]
[assembly: InternalsVisibleTo("Festify.LayoutChecks")]
