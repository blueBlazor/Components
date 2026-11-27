using System.Globalization;

namespace GridComponent.Components.RecipeGrid.Helper
{
    public class RecipeContext
    {
        public CultureInfo Culture { get; set; } = CultureInfo.GetCultureInfo("nl-BE");

        public string MeasurementSystem { get; set; } = "Metric";  //choose between "Metric" and "Imperial"
    }
}
