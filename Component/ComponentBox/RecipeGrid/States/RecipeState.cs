namespace GridComponent.Components.RecipeGrid.States
{
    public class RecipeState<TIngredient>
    {
        public List<RecipeColumn<TIngredient>> Columns { get; } = [];

        public TIngredient? EditingItem { get; set; }

        public TimeSpan? RunningTime { get; set; }

        public string? EditingField { get; set; }

        public decimal ActualAmount { get; set; }

        public decimal TotalAmount { get; set; }
        
    }
}
