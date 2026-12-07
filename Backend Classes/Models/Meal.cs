using Backend_Classes.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;


namespace Backend_Classes.Models;

public class Meal : IHasId
{
    public int Id { get; set; }
    public string Måltidstype { get; set; } = "";

    public List<Ingredient> Ingredienser { get; set; } = new();

    public int UserId { get; set; }
    public string Name { get; set; } = "";
    public DateTime Date { get; set; }
    public List<MealItem> Items { get; set; } = new();
}

public class MealItem
{
    public int Id { get; set; }
    public int MealId { get; set; }    
    public string Name { get; set; } = "";
    public double Grams { get; set; }
    public double Kcal { get; set; }
    public double Protein { get; set; }
    public double Carbs { get; set; }
    public double Fat { get; set; }
}