using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// La informaci&eacute;n general de un ensamblado se controla mediante el siguiente 
// conjunto de atributos. Cambie estos valores de atributo para modificar la informaci&eacute;n
// asociada con un ensamblado.
[assembly: AssemblyTitle("WindowsService")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("")]
[assembly: AssemblyProduct("WindowsService")]
[assembly: AssemblyCopyright("Copyright ©  2020")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]

// Si establece ComVisible en false, los tipos de este ensamblado no estarán visibles 
// para los componentes COM.  Si es necesario obtener acceso a un tipo en este ensamblado desde 
// COM, establezca el atributo ComVisible en true en este tipo.
[assembly: ComVisible(false)]

// El siguiente GUID sirve como id. de typelib si este proyecto se expone a COM.
[assembly: Guid("defb7ce2-d81a-4cd7-adc7-7f43a049e3d3")]

// La informaci&eacute;n de versi&eacute;n de un ensamblado consta de los cuatro valores siguientes:
//
//      Versi&eacute;n principal
//      Versi&eacute;n secundaria
//      Número de compilaci&eacute;n
//      Revisi&eacute;n
//
// Puede especificar todos los valores o usar los valores predeterminados de número de compilaci&eacute;n y de revisi&eacute;n
// utilizando el carácter "*", como se muestra a continuaci&eacute;n:
// [assembly: AssemblyVersion("1.0.*")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: log4net.Config.XmlConfigurator(ConfigFile = "log4net.config")]

