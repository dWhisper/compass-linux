using System.Reflection;
using System.Runtime.InteropServices;

// General Information about an assembly is controlled through the following
// set of attributes. Change these attribute values to modify the information
// associated with an assembly.
[assembly: AssemblyTitle("COMPASS")]
[assembly: AssemblyDescription("A library manager for TTRPG's")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("Paul De Smul")]
[assembly: AssemblyProduct("COMPASS")]
[assembly: AssemblyCopyright("Copyright © Paul De Smul 2024")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

// Setting ComVisible to false makes the types in this assembly not visible
// to COM components.  If you need to access a type in this assembly from
// COM, set the ComVisible attribute to true on that type.
[assembly: ComVisible(false)]

[assembly: log4net.Config.XmlConfigurator(ConfigFile = "log4net.config")]

[assembly: AssemblyVersion("1.8.10")]
