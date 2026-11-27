using GridComponent.Components.RecipeGrid.Models;

namespace GridComponent.Components.RecipeGrid.Entities
{
    public class Ingredient
    {
        public int IngredientId { get; set; }
        public string Name { get; set; } = "";

        public string Image { get; set; }
        public string Description { get; set; }
        public decimal SetpointAmount { get; set; }
        public decimal ActualAmount { get; set; }
        public decimal OvershootAmount { get; set; }

        public IngredientUnit Unit { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public IngredientStatus Status { get; set; }
        public List<Allergie> Allergies { get; set; }

    }
}
