using Backend_Classes.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Backend_Classes.Repositories;

public class MealRepository : RepositoryBase<Meal>
{
    public IEnumerable<Meal> GetByUser(int userid)
    {
        return Data.Values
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
        context.Add(meal);
        context.SaveChanges();
        return base.Create(meal);
    }
    public Meal Update(Meal updatedMeal)
    {
        using DbContext context = CreateDbContext();

        Meal? existingMeal = context.Set<Meal>()
            .Include(m => m.Items)
            .FirstOrDefault(m => m.Id == updatedMeal.Id);

        existingMeal.Name = updatedMeal.Name;
        existingMeal.Items.Clear();
        foreach (MealItem i in updatedMeal.Items)
        {
            existingMeal.Items.Add(new MealItem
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
