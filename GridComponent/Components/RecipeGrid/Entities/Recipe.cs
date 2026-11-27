using GridComponent.Components.RecipeGrid.Entities;
using GridComponent.Components.RecipeGrid.Models;

namespace GridComponent.Components.RecipeGrid.Entities
{
    public class Recipe
    {
        public int RecipeId { get; set; }
        public string RecipeName { get; set; } = "";
        public int RecipeBatchNr { get; set; }

        public List<Ingredient> Ingredients { get; set; } = new();

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public decimal CurrentAmount { get; set; }
        public decimal TotalAmount { get; set; }

        public UnitSystem UnitSystem { get; set; }
    }


  
}
