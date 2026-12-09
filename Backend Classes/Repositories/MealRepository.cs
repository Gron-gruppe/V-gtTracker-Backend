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
        using DbContext context = CreateDbContext();

        meal.Id = 0;
        if (meal.Date == default)
        {
            meal.Date = DateTime.Now;
        }

        foreach (MealItems item in meal.MealItems)
        {
            item.Id = 0;
            item.MealId = 0;
            item.Meal = meal;
        }

        context.Add(meal);
        context.SaveChanges();
        return base.Create(meal);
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
