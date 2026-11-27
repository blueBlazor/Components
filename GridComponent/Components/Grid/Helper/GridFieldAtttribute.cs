using GridComponent.Components.Grid.Models;

namespace GridComponent.Components.Grid.Helper
{
    [AttributeUsage(AttributeTargets.Property)]
    public class GridFieldAttribute : Attribute
    {
        public GridDataType Type { get; set; }

        public string Header { get; set; }


        // database basiswaarde
        public string BaseCurrency { get; set; } = "EUR";

        public string BaseUnit { get; set; } = string.Empty;


        // grid mogelijkheden
        public bool Filterable { get; set; } = true;

        public bool Sortable { get; set; } = true;

        public bool Groupable { get; set; } = true;


        public string Format { get; set; } = "N0";
    }
}
