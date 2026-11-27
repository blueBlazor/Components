using System.Globalization;

namespace GridComponent.Components.Grid.Context
{
    public class GridContext
    {
        public CultureInfo Culture { get; set; } = CultureInfo.GetCultureInfo("nl-BE");

        public string MeasurementSystem { get; set; } = "Metric";  //choose between "Metric" and "Imperial" and "SI-Unit"
    }
}
