using System.Reflection;
using System.Runtime.CompilerServices;
using Backend_Classes.Models;
using Backend_Classes.Repositories;

namespace VaegtApi.Tests;

[TestClass]
public class MealRepositoryTests
{
    [TestMethod]
    public void GetDailyCaloriesOfUser_TodaysMealsForUser_SumsCalories()
    {
        var today = DateTime.Today;
        var meals = new Dictionary<int, Meal>
        {
            [1] = new Meal { Id = 1, UserId = 17, Name = "Breakfast", Date = today.AddHours(8) },
            [2] = new Meal { Id = 2, UserId = 17, Name = "Dinner", Date = today.AddHours(19) },
            [3] = new Meal { Id = 3, UserId = 23, Name = "Other user", Date = today.AddHours(12) },
            [4] = new Meal { Id = 4, UserId = 17, Name = "Tomorrow", Date = today.AddDays(1) },
            [5] = new Meal { Id = 5, UserId = 17, Name = "Midnight", Date = today },
            [6] = new Meal { Id = 6, UserId = 17, Name = "Yesterday", Date = today.AddDays(-1).AddHours(23) }
        };
        var mealItems = new Dictionary<int, MealItems>
        {
            [11] = new MealItems { Id = 11, MealId = 1, Name = "Oats", Kcal = 120.5 },
            [12] = new MealItems { Id = 12, MealId = 1, Name = "Milk", Kcal = 79.25 },
            [13] = new MealItems { Id = 13, MealId = 2, Name = "Soup", Kcal = 245.25 },
            [14] = new MealItems { Id = 14, MealId = 3, Name = "Other user's food", Kcal = 500 },
            [15] = new MealItems { Id = 15, MealId = 4, Name = "Tomorrow's food", Kcal = 900 },
            [16] = new MealItems { Id = 16, MealId = 5, Name = "Midnight food", Kcal = 50.75 },
            [17] = new MealItems { Id = 17, MealId = 6, Name = "Yesterday's food", Kcal = 700 }
        };

        var itemsRepository = (MealItemsRepository)RuntimeHelpers.GetUninitializedObject(typeof(MealItemsRepository));
        typeof(RepositoryBase<MealItems>)
            .GetField("<Data>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(itemsRepository, mealItems);

        var repository = (MealRepository)RuntimeHelpers.GetUninitializedObject(typeof(MealRepository));
        typeof(RepositoryBase<Meal>)
            .GetField("<Data>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(repository, meals);
        typeof(MealRepository)
            .GetField("_itemsRepository", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(repository, itemsRepository);

        var result = repository.GetDailyCaloriesOfUser(17);

        Assert.AreEqual(495.75, result, 0.0001);
        Assert.AreEqual(6, repository.Data.Count);
    }

    [TestMethod]
    public void GetDailyCaloriesOfUser_NoMealsForUserToday_ReturnsZero()
    {
        var today = DateTime.Today;
        var meals = new Dictionary<int, Meal>
        {
            [1] = new Meal { Id = 1, UserId = 23, Name = "Other user", Date = today.AddHours(12) },
            [2] = new Meal { Id = 2, UserId = 17, Name = "Tomorrow", Date = today.AddDays(1) }
        };
        var mealItems = new Dictionary<int, MealItems>
        {
            [11] = new MealItems { Id = 11, MealId = 1, Name = "Other user's food", Kcal = 200 },
            [12] = new MealItems { Id = 12, MealId = 2, Name = "Tomorrow's food", Kcal = 300 }
        };

        var itemsRepository = (MealItemsRepository)RuntimeHelpers.GetUninitializedObject(typeof(MealItemsRepository));
        typeof(RepositoryBase<MealItems>)
            .GetField("<Data>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(itemsRepository, mealItems);

        var repository = (MealRepository)RuntimeHelpers.GetUninitializedObject(typeof(MealRepository));
        typeof(RepositoryBase<Meal>)
            .GetField("<Data>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(repository, meals);
        typeof(MealRepository)
            .GetField("_itemsRepository", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(repository, itemsRepository);

        var result = repository.GetDailyCaloriesOfUser(17);

        Assert.AreEqual(0.0, result);
        Assert.AreEqual(2, repository.Data.Count);
    }

    [TestMethod]
    public void GetDailyCaloriesOfUser_MealWithoutItems_ReturnsZero()
    {
        var meals = new Dictionary<int, Meal>
        {
            [1] = new Meal { Id = 1, UserId = 17, Name = "Empty meal", Date = DateTime.Today.AddHours(12) }
        };
        var mealItems = new Dictionary<int, MealItems>();

        var itemsRepository = (MealItemsRepository)RuntimeHelpers.GetUninitializedObject(typeof(MealItemsRepository));
        typeof(RepositoryBase<MealItems>)
            .GetField("<Data>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(itemsRepository, mealItems);

        var repository = (MealRepository)RuntimeHelpers.GetUninitializedObject(typeof(MealRepository));
        typeof(RepositoryBase<Meal>)
            .GetField("<Data>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(repository, meals);
        typeof(MealRepository)
            .GetField("_itemsRepository", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(repository, itemsRepository);

        var result = repository.GetDailyCaloriesOfUser(17);

        Assert.AreEqual(0.0, result);
        Assert.AreEqual(1, repository.Data.Count);
    }
}