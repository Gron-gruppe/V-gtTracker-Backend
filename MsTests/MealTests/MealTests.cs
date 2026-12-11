using Backend_Classes.Models;

namespace VaegtApi.Tests;

[TestClass]
public sealed class MealTests
{
    [TestMethod]
    public void Constructor_UsesExpectedPropertyDefaults()
    {
        var meal = new Meal();

        Assert.AreEqual(0, meal.Id);
        Assert.AreEqual(0, meal.UserId);
        Assert.IsNull(meal.Name);
        Assert.AreEqual(default(DateTime), meal.Date);
        Assert.IsNull(meal.User);
    }

    [TestMethod]
    public void Properties_ReturnAssignedValues()
    {
        var date = new DateTime(2026, 12, 10, 18, 45, 0, DateTimeKind.Utc);
        var meal = new Meal
        {
            Id = 42,
            UserId = 17,
            Name = "Dinner",
            Date = date
        };

        Assert.AreEqual(42, meal.Id);
        Assert.AreEqual(17, meal.UserId);
        Assert.AreEqual("Dinner", meal.Name);
        Assert.AreEqual(date, meal.Date);
        Assert.AreEqual(DateTimeKind.Utc, meal.Date.Kind);
    }

    [TestMethod]
    public void MealItems_IsInitializedAndEmpty()
    {
        var meal = new Meal();

        Assert.IsNotNull(meal.MealItems);
        Assert.IsEmpty(meal.MealItems);
    }

    [TestMethod]
    public void MealItems_RetainsAddedItems()
    {
        var meal = new Meal();
        var firstItem = new MealItems { Id = 1, Name = "Oats", Kcal = 150 };
        var secondItem = new MealItems { Id = 2, Name = "Yogurt", Kcal = 95 };

        meal.MealItems.Add(firstItem);
        meal.MealItems.Add(secondItem);

        Assert.HasCount(2, meal.MealItems);
        Assert.AreSame(firstItem, meal.MealItems.First());
        Assert.AreSame(secondItem, meal.MealItems.Last());
        Assert.AreEqual(245, meal.MealItems.Sum(item => item.Kcal));
    }

    [TestMethod]
    public void MealItems_AreIsolatedBetweenMealInstances()
    {
        var firstMeal = new Meal();
        var secondMeal = new Meal();
        var item = new MealItems { Id = 3, Name = "Apple", Kcal = 80 };

        firstMeal.MealItems.Add(item);

        Assert.AreNotSame(firstMeal.MealItems, secondMeal.MealItems);
        Assert.HasCount(1, firstMeal.MealItems);
        Assert.AreSame(item, firstMeal.MealItems.Single());
        Assert.IsEmpty(secondMeal.MealItems);
    }

    [TestMethod]
    public void User_ReturnsAssignedReference()
    {
        var user = new User { Id = 17, Name = "Taylor" };
        var meal = new Meal { User = user };

        Assert.AreSame(user, meal.User);
        Assert.AreEqual(17, meal.User.Id);
        Assert.AreEqual("Taylor", meal.User.Name);
    }
}