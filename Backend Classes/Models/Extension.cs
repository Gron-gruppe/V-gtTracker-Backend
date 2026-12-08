using System;
using System.Collections.Generic;
using System.Text;
using Backend_Classes.Interfaces;
using Microsoft.Identity.Client;

namespace Backend_Classes.Models;

public partial class User : IHasId
{

    public User() { }

    public User(int id, string name, string email, string password) { 
        Id = id;
        Name = name; 
        Email = email; 
        Password = password;    
   }

}

public partial class SimpleIngredient
{
    public SimpleIngredient() { }


    public SimpleIngredient(string name, string barcode)
    {
        Name = name;
        Barcode = barcode;
    }

}

public partial class Meal : IHasId
{
    public Meal() { }
    public Meal(int id, int userId, string name, DateTime date)
    {
        Id = id;
        UserId = userId;
        Name = name;
        Date = date;
    }
}

public partial class MealItems : IHasId
{
    public MealItems() { }
    public MealItems(int id, int mealId, string name, double grams, double kcal, double protein, double carbs, double fat)
    {
        Id = id;
        MealId = mealId;
        Name = name;
        Grams = grams;
        Kcal = kcal;
        Protein = protein;
        Carbs = carbs;
        Fat = fat;
    }
}