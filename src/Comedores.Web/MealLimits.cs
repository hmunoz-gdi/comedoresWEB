namespace Comedores.Web;
public static class MealLimits {
 public const int DailyMaximum=4;
 public static int Maximum(string type)=>type switch{"DYN"=>1,"COM"=>1,"CEN"=>2,_=>0};
 public static string? Error(string type,int segmentCount,int dailyCount,int quantity=1){
  if(quantity<1||Maximum(type)==0)return "Cantidad o servicio inválido.";
  if(segmentCount+quantity>Maximum(type))return $"Límite alcanzado: máximo {Maximum(type)} de {MealTypes.Name(type).ToLowerInvariant()} por empleado y fecha, sumando todos los comedores. Ya tiene {segmentCount}; se solicitan {quantity}.";
  return dailyCount+quantity>DailyMaximum?"Límite alcanzado: máximo cuatro servicios por empleado y fecha (un desayuno, una comida y dos cenas), sumando todos los comedores.":null;
 }
}
