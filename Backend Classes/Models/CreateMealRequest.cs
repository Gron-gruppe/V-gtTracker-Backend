namespace Backend_Classes.Models;

public sealed class CreateMealRequest
{
    public string Name { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public List<CreateMealItemRequest> MealItems { get; set; } = new();
}

public sealed class CreateMealItemRequest
{
    public string Name { get; set; } = string.Empty;

    public double Grams { get; set; }

    public double Kcal { get; set; }

    public double Protein { get; set; }

    public double Carbs { get; set; }

    public double Fat { get; set; }
}