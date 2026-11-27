using GridComponent.Components.Grid.Context;
using GridComponent.Components.Grid.Helper;
using GridComponent.Components.Grid.Interfaces;
using GridComponent.Components.Grid.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GridComponent.Components.Grid.GridConverters
{
    public class CurrencyConverter : IGridValueConverter
    {
        public object Convert(object value, GridFieldAttribute metadata, GridContext context)
        {
            if (metadata.Type == GridDataType.Currency)
            {

                decimal amount = (decimal)value;
                //decimal rate =ExchangeRateService.GetRate( metadata.BaseCurrency,context.Currency);
                decimal rate = 1.15m;

                 amount*= rate;
                return amount.ToString("c", context.Culture);
            }
            else
                return value;
        }
    }
}
