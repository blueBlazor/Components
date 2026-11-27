namespace GridComponent.Components.RecipeGrid.Entities
{
    public class Allergie
    {
        public int Id { get; set; }
        public string Icon { get; set; }//could be an image or svg. prefere svg
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Containing { get; set; } // true = containing, false=traces 

    }
}
