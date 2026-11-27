using GridComponent.Components.Grid.Context;
using GridComponent.Components.Grid.Helper;
using GridComponent.Components.Grid.Interfaces;
using GridComponent.Components.Grid.Models;

namespace GridComponent.Components.Grid.GridConverters
{
    public class DateTimeConverter: IGridValueConverter
    {
        public object Convert(object value, GridFieldAttribute metadata, GridContext context)
        {
            if (metadata.Type == GridDataType.Date)
            {
                if (value is not DateTime date)
                    return string.Empty;

                return date.ToString("g", context.Culture);
            }
            else
                return value;
        }
    }
}
