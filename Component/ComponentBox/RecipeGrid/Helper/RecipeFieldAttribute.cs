namespace GridComponent.Components.RecipeGrid.Helper
{
    public class RecipeFieldAttribute
    {
        public string Header { get; set; }


        // database basiswaarde

        public string BaseUnit { get; set; } = string.Empty;

        public string Format { get; set; } = "N2";
    }
}
