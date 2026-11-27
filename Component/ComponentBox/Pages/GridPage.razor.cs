using GridComponent.Components.Grid.Events;
using GridComponent.Components.Grid.Helper;
using GridComponent.Components.Grid.Models;
using Microsoft.AspNetCore.Components;

namespace GridComponent.Components.Pages
{
    public partial class GridPage : ComponentBase
    {
        private List<Customer>? Customers;

        protected override async Task OnParametersSetAsync()
        {
            await Task.Delay(5000);

            Customers = new List<Customer>
            {
                new Customer { Id = 1, Name = "Jan Jansen", Country = "Nederland", Age = 32 },
                new Customer { Id = 2, Name = "Piet de Vries", Country = "Nederland", Age = 45 },
                new Customer { Id = 3, Name = "Anna Bakker", Country = "Nederland", Age = 28 },
                new Customer { Id = 4, Name = "John Smith", Country = "Engeland", Age = 39 },
                new Customer { Id = 5, Name = "Emma Johnson", Country = "Engeland", Age = 26 },
                new Customer { Id = 6, Name = "Hans Müller", Country = "Duitsland", Age = 51 },
                new Customer { Id = 7, Name = "Sophie Weber", Country = "Duitsland", Age = 34 },
                new Customer { Id = 8, Name = "Jean Dupont", Country = "Frankrijk", Age = 42 },
                new Customer { Id = 9, Name = "Maria Rossi", Country = "Italië", Age = 31 },
                new Customer { Id = 10, Name = "Lucas Silva", Country = "Portugal", Age = 37 }
            };
        }

        private void OnRowClick(GridRowClickEventArgs<Customer> e)
        {
            Console.WriteLine($"Rij aangeklikt: {e.Item.Name}");
        }

        private void OnCellClick(GridCellClickEventArgs<Customer> e)
        {
            Console.WriteLine($"Cel aangeklikt: {e.Item.Name}");
        }

        private void OnExcelClick()
        {
            Console.WriteLine("Clicked on download Excel");
        }
        private void OnPdfClick()
        {
            Console.WriteLine("Clicked on download Pdf");
        }
        public class Customer
        {
            [GridField(Type = GridDataType.Text, Format = "N0", Header = "ID", Sortable = true, Groupable = true, Filterable = true)]
            public int Id { get; set; }

            [GridField(Type = GridDataType.Text, Header = "Naam", Sortable = true, Groupable = true, Filterable = true)]
            public string Name { get; set; } = string.Empty;

            [GridField(Type = GridDataType.Text, Header = "Land", Sortable = true, Groupable = true, Filterable = true)]
            public string Country { get; set; } = string.Empty;

            [GridField(Type = GridDataType.Text, Format = "N0", Header = "Leeftijd", Sortable = true, Groupable = true, Filterable = true)]
            public int Age { get; set; }
        }
    }
}