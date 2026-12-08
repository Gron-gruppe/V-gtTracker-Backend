using Backend_Classes.Models;

namespace MsTests;

[TestClass]
public sealed class MealTests
{
    [TestMethod]
    public void Constructor_NewMeal_InitializesDeclaredDefaults()
    {
        // Arrange
        var meal = new Meal();

        // Act
        var mealItems = meal.MealItems;

        // Assert
        Assert.AreEqual(0, meal.Id);
        Assert.AreEqual(0, meal.UserId);
        Assert.IsNull(meal.Name);
        Assert.AreEqual(default(DateTime), meal.Date);
        Assert.IsNull(meal.User);
        Assert.IsNotNull(mealItems);
        Assert.IsEmpty(mealItems);
    }

    [TestMethod]
    public void Constructor_TwoMeals_InitializesIndependentCollections()
    {
        // Arrange
        var firstMeal = new Meal();
        var secondMeal = new Meal();
        var item = new MealItems(17, 4, "Oatmeal", 180, 240, 8, 40, 4);

        // Act
        firstMeal.MealItems.Add(item);

        // Assert
        Assert.AreNotSame(firstMeal.MealItems, secondMeal.MealItems);
        Assert.HasCount(1, firstMeal.MealItems);
        Assert.Contains(item, firstMeal.MealItems);
        Assert.IsEmpty(secondMeal.MealItems);
    }

    [TestMethod]
    public void Properties_AssignedValues_RetainScalarsNavigationAndCollection()
    {
        // Arrange
        var expectedDate = new DateTime(2026, 6, 14, 8, 30, 0, DateTimeKind.Utc);
        var expectedUser = new User(31, "Alex", "alex@example.test", "not-a-real-password");
        var firstItem = new MealItems(11, 42, "Oatmeal", 180, 240, 8, 40, 4);
        var secondItem = new MealItems(12, 42, "Blueberries", 75, 43, 0.5, 11, 0.2);
        var expectedItems = new List<MealItems> { firstItem, secondItem };
        var meal = new Meal
        {
            Id = 42,
            UserId = 31,
            Name = "Breakfast",
            Date = expectedDate,
            User = expectedUser,
            MealItems = expectedItems
        };

        // Act
        var actualId = meal.Id;
        var actualUserId = meal.UserId;
        var actualName = meal.Name;
        var actualDate = meal.Date;
        var actualUser = meal.User;
        var actualItems = meal.MealItems;

        // Assert
        Assert.AreEqual(42, actualId);
        Assert.AreEqual(31, actualUserId);
        Assert.AreEqual("Breakfast", actualName);
        Assert.AreEqual(expectedDate, actualDate);
        Assert.AreSame(expectedUser, actualUser);
        Assert.AreSame(expectedItems, actualItems);
        Assert.HasCount(2, actualItems);
        Assert.Contains(firstItem, actualItems);
        Assert.Contains(secondItem, actualItems);
    }
}