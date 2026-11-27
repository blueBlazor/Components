using GridComponent.Components.Grid.Context;
using GridComponent.Components.Grid.Helper;
using GridComponent.Components.Grid.Interfaces;
using GridComponent.Components.Grid.Models;

namespace GridComponent.Components.Grid.GridConverters
{
    public class TemperatureConverter : IGridValueConverter
    {
        public object Convert( object value,GridFieldAttribute metadata,GridContext context)
        {
            if (metadata.Type == GridDataType.Temperature)
            {
                double temperature = (double)value;

                if (metadata.BaseUnit == "C"
                   && context.MeasurementSystem == "Imperial")
                {
                    return temperature * 9 / 5 + 32;
                }


                return temperature;
            }
            else
                return value;
        }
    }
}
