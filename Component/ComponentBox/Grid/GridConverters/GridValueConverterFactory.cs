using GridComponent.Components.Grid.Interfaces;
using GridComponent.Components.Grid.Models;

namespace GridComponent.Components.Grid.GridConverters
{
    public class GridValueConverterFactory
    {
        private readonly Dictionary<GridDataType, IGridValueConverter> converters =
            new()
            {
            { GridDataType.Currency, new CurrencyConverter() },
            { GridDataType.Temperature, new TemperatureConverter() },
            { GridDataType.Weight, new WeightConverter() },
            { GridDataType.Pressure, new PressureConverter() },
            { GridDataType.Surface, new SurfaceConverter() },
            { GridDataType.Distance, new DistanceConverter() },
            { GridDataType.Volume, new VolumeConverter() },
            { GridDataType.Text, new TextConverter() }
            };

        public IGridValueConverter Get(GridDataType type)
        {
            return converters[type];
        }
    }
}
