using System.Reflection;

#if SETUP
[assembly: AssemblyTitle("PowerCleaner Setup")]
#elif UNINSTALL
[assembly: AssemblyTitle("PowerCleaner Uninstaller")]
#else
[assembly: AssemblyTitle("PowerCleaner")]
#endif
[assembly: AssemblyDescription("Offline antivirus and cleanup tool for Windows")]
[assembly: AssemblyProduct("PowerCleaner")]
[assembly: AssemblyCompany("X-TRERA")]
[assembly: AssemblyCopyright("Copyright (c) 2026 X-TRERADeveloper")]
[assembly: AssemblyVersion("0.5.0.0")]
[assembly: AssemblyFileVersion("0.5.0.0")]
[assembly: AssemblyInformationalVersion("0.5.0-beta-20261231-NYUP")]
