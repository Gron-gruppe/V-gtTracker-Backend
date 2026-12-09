using Backend_Classes.Models;
using Microsoft.EntityFrameworkCore;
using Backend_Classes.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Backend_Classes.Repositories;

public class MealRepository : RepositoryBase<Meal>, IMealRepository
{
    public IEnumerable<Meal> GetByUser(int userid)
    {
        using DbContext context = CreateDbContext();

        return context.Set<Meal>()
            .Include(m => m.MealItems)
            .Where(m => m.UserId == userid)
            .OrderByDescending(m => m.Date)
            .ToList();
    }

    public override Meal Create(Meal meal)
    {
        using WeightDBContext context = new WeightDBContext();

        // DEBUG: Kontroller data modtaget fra controlleren
        Console.WriteLine("=== CREATE MEAL START ===");
        Console.WriteLine($"UserId: {meal.UserId}");
        Console.WriteLine($"Meal name: {meal.Name}");
        Console.WriteLine($"Meal date: {meal.Date}");
        Console.WriteLine(
            $"Number of MealItems: {meal.MealItems?.Count ?? 0}"
        );

        Meal newMeal = new Meal
        {
            UserId = meal.UserId,
            Name = meal.Name,
            Date = meal.Date
        };

        Console.WriteLine("Forsøger at gemme Meal...");

        context.Set<Meal>().Add(newMeal);
        context.SaveChanges();

        // Hvis denne vises, blev Meal gemt korrekt
        Console.WriteLine(
            $"Meal blev gemt med Id: {newMeal.Id}"
        );

        foreach (MealItems item in meal.MealItems)
        {
            // DEBUG: Kontroller den enkelte ingrediens
            Console.WriteLine("Forsøger at gemme MealItem:");
            Console.WriteLine($"Name: {item.Name}");
            Console.WriteLine($"Grams: {item.Grams}");
            Console.WriteLine($"Kcal: {item.Kcal}");
            Console.WriteLine($"Protein: {item.Protein}");
            Console.WriteLine($"Carbs: {item.Carbs}");
            Console.WriteLine($"Fat: {item.Fat}");
            Console.WriteLine($"MealId bliver: {newMeal.Id}");

            MealItems newMealItem = new MealItems
            {
                MealId = newMeal.Id,
                Name = item.Name,
                Grams = item.Grams,
                Kcal = item.Kcal,
                Protein = item.Protein,
                Carbs = item.Carbs,
                Fat = item.Fat
            };

            context.Set<MealItems>().Add(newMealItem);
        }

        Console.WriteLine("Forsøger at gemme alle MealItems...");

        context.SaveChanges();

        Console.WriteLine("MealItems blev gemt korrekt.");
        Console.WriteLine("=== CREATE MEAL SLUT ===");

        return context.Set<Meal>()
            .Include(m => m.MealItems)
            .First(m => m.Id == newMeal.Id);
    }


    public Meal Update(Meal updatedMeal)
    {
        using DbContext context = CreateDbContext();

        Meal? existingMeal = context.Set<Meal>()
            .Include(m => m.MealItems)
            .FirstOrDefault(m => m.Id == updatedMeal.Id);

        existingMeal.Name = updatedMeal.Name;
        existingMeal.MealItems.Clear();
        foreach (MealItems i in updatedMeal.MealItems)
        {
            existingMeal.MealItems.Add(new MealItems
            {
                Name = i.Name,
                Grams = i.Grams,
                Kcal = i.Kcal,
                Protein = i.Protein,
                Carbs = i.Carbs,
                Fat = i.Fat
            });
        }

        context.SaveChanges();
        Data[existingMeal.Id] = existingMeal;
        return existingMeal;
    }
    public bool Delete(int id, int userId)
    {
        Meal? meal = Data.GetValueOrDefault(id);
        if (meal == null || meal.UserId != userId) return false;
        return Delete(id);
    }
}
