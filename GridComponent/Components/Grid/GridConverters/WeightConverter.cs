using GridComponent.Components.Grid.Context;
using GridComponent.Components.Grid.Helper;
using GridComponent.Components.Grid.Interfaces;
using GridComponent.Components.Grid.Models;

namespace GridComponent.Components.Grid.GridConverters
{
    public class WeightConverter : IGridValueConverter
    {
        public object Convert( object value,GridFieldAttribute metadata,GridContext context)
        {
            if (metadata.Type == GridDataType.Weight)
            {
                double weight = (double)value;

                if (metadata.BaseUnit == "kg" && context.MeasurementSystem == "Imperial")
                {
                    return weight * 9 / 5 + 32;
                }

                return weight;
            }
            else
                return value;
        }
    }
}
