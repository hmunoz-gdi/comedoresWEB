namespace Comedores.Web;

/// <summary>Versión visible tomada del ensamblado generado desde el proyecto.</summary>
public static class AppVersion {
 public static string Display {
  get {
   var version=typeof(AppVersion).Assembly.GetName().Version!;
   return version.Build>0?$"{version.Major}.{version.Minor}.{version.Build}":$"{version.Major}.{version.Minor}";
  }
 }
}
