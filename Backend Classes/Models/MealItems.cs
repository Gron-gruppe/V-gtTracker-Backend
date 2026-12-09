#nullable disable

using System.Text.Json.Serialization;

namespace Backend_Classes.Models;

public partial class MealItems
{
    public int Id { get; set; }

    public int MealId { get; set; }

    public string Name { get; set; }

    public double Grams { get; set; }

    public double Kcal { get; set; }

    public double Protein { get; set; }

    public double Carbs { get; set; }

    public double Fat { get; set; }

    [JsonIgnore]
    public virtual Meal Meal { get; set; }
}