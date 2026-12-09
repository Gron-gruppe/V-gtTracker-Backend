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
    public IEnumerable<Meal> GetByUser(int userId)
    {
        using DbContext context = CreateDbContext();

        return context.Set<Meal>()
            .Include(m => m.MealItems)
            .Where(m => m.UserId == userId)
            .OrderByDescending(m => m.Date)
            .ToList();
    }

    public override Meal Create(Meal meal)
    {
        using DbContext context = CreateDbContext();

        if (meal.Date == default)
        {
            meal.Date = DateTime.UtcNow;
        }

        Meal newMeal = new Meal
        {
            UserId = meal.UserId,
            Name = meal.Name,
            Date = meal.Date
        };

        context.Set<Meal>().Add(newMeal);
        context.SaveChanges();

        foreach (MealItems item in meal.MealItems)
        {
            MealItems newItem = new MealItems
            {
                MealId = newMeal.Id,
                Name = item.Name,
                Grams = item.Grams,
                Kcal = item.Kcal,
                Protein = item.Protein,
                Carbs = item.Carbs,
                Fat = item.Fat
            };

            context.Set<MealItems>().Add(newItem);
            newMeal.MealItems.Add(newItem);
        }

        context.SaveChanges();

        Data[newMeal.Id] = newMeal;

        return newMeal;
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
