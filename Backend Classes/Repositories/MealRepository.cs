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
    private MealItemsRepository _itemsRepository;

    public MealRepository(MealItemsRepository itemsRepository)
    {
        _itemsRepository = itemsRepository;
    }
    
    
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
            .FirstOrDefault(m =>
                m.Id == updatedMeal.Id &&
                m.UserId == updatedMeal.UserId);

        if (existingMeal == null)
        {
            throw new ArgumentException("Måltidet blev ikke fundet.");
        }

        existingMeal.Name = updatedMeal.Name;

        if (updatedMeal.Date != default)
        {
            existingMeal.Date = updatedMeal.Date;
        }

        // Slet de gamle MealItems fysisk fra databasen
        context.Set<MealItems>().RemoveRange(existingMeal.MealItems);

        // Opret de redigerede MealItems på ny
        existingMeal.MealItems = updatedMeal.MealItems
            .Select(item => new MealItems
            {
                MealId = existingMeal.Id,
                Name = item.Name,
                Grams = item.Grams,
                Kcal = item.Kcal,
                Protein = item.Protein,
                Carbs = item.Carbs,
                Fat = item.Fat
            })
            .ToList();

        context.SaveChanges();

        Data[existingMeal.Id] = existingMeal;

        return existingMeal;
    }
    public bool Delete(int id, int userId)
    {
        using DbContext context = CreateDbContext();

        Meal? meal = context.Set<Meal>()
            .Include(m => m.MealItems)
            .FirstOrDefault(m =>
                m.Id == id &&
                m.UserId == userId);

        if (meal == null)
        {
            return false;
        }

        // MealItems skal slettes først på grund af foreign key
        context.Set<MealItems>().RemoveRange(meal.MealItems);

        // Derefter kan selve Meal slettes
        context.Set<Meal>().Remove(meal);

        context.SaveChanges();

        Data.Remove(id);

        return true;
    }

    public double GetDailyCaloriesOfUser(int userId) {
        IEnumerable<Meal>  meals =   Data.Select(x => x.Value);

        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);

        meals = meals.Where(m => m.Date >= today && m.Date < tomorrow && m.UserId == userId).ToList();

        List<MealItems> mealItems = new List<MealItems>();
        foreach (Meal meal in meals) 
        {
            IEnumerable<MealItems> items = _itemsRepository.GetMealItemsByMealId(meal.Id);
            foreach (var item in items) 
            { 
                mealItems.Add(item);
            }
        }
        return mealItems.Sum(x => x.Kcal);
    }
}
