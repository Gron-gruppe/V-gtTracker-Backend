using System.Collections;
using System.Linq.Expressions;
using Backend_Classes.Models;
using Backend_Classes.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace MsTests;

[TestClass]
public sealed class MealRepositoryTests
{
    private static readonly AsyncLocal<InMemoryMealStore?> StoreBeingConstructed = new();

    [TestMethod]
    public void GetByUser_MultipleUsersAndDates_FiltersAndOrdersDescending()
    {
        // Arrange
        var oldest = CreateMeal(101, 7, "Old", new DateTime(2026, 1, 2));
        var sameDateOne = CreateMeal(102, 7, "Same date one", new DateTime(2026, 2, 3));
        var newest = CreateMeal(103, 7, "Newest", new DateTime(2026, 4, 5));
        var sameDateTwo = CreateMeal(104, 7, "Same date two", new DateTime(2026, 2, 3));
        var anotherUsersNewest = CreateMeal(105, 8, "Other user", new DateTime(2026, 8, 9));
        var store = new InMemoryMealStore(oldest, sameDateOne, newest, sameDateTwo, anotherUsersNewest);
        var repository = CreateRepository(store);

        // Act
        var result = repository.GetByUser(7).ToArray();

        // Assert
        Assert.HasCount(4, result);
        Assert.IsTrue(result.All(meal => meal.UserId == 7));
        Assert.AreEqual(103, result[0].Id);
        Assert.AreEqual(101, result[^1].Id);
        Assert.IsTrue(result.Zip(result.Skip(1), (left, right) => left.Date >= right.Date).All(isDescending => isDescending));
        Assert.Contains(sameDateOne, result);
        Assert.Contains(sameDateTwo, result);
        Assert.DoesNotContain(anotherUsersNewest, result);
    }

    [TestMethod]
    public void GetByUser_UserWithoutMeals_ReturnsEmptyCollection()
    {
        // Arrange
        var onlyMeal = CreateMeal(201, 4, "Existing meal", new DateTime(2026, 3, 10));
        var repository = CreateRepository(new InMemoryMealStore(onlyMeal));

        // Act
        var result = repository.GetByUser(99).ToArray();

        // Assert
        Assert.IsEmpty(result);
        Assert.AreEqual(1, repository.Data.Count);
        Assert.AreSame(onlyMeal, repository.GetItem(201));
    }

    [TestMethod]
    public void Create_DefaultDate_AssignsIdAndStoresSameMealInDatabaseAndCache()
    {
        // Arrange
        var store = new InMemoryMealStore();
        var repository = CreateRepository(store);
        var meal = CreateMeal(901, 12, "Morning meal", default);
        meal.MealItems.Add(CreateItem("Oats", 50, 190, 6, 32, 3));
        var startedAt = DateTime.Now;

        // Act
        var result = repository.Create(meal);
        var completedAt = DateTime.Now;

        // Assert
        Assert.AreEqual(1, result.Id);
        Assert.AreEqual(result.Id, meal.Id);
        Assert.IsTrue(result.Date >= startedAt && result.Date <= completedAt);
        Assert.AreEqual("Morning meal", result.Name);
        Assert.AreEqual(12, result.UserId);
        Assert.AreSame(meal, result);
        Assert.AreEqual(1, store.Meals.Count);
        Assert.AreSame(result, store.Meals.Single());
        Assert.AreEqual(1, repository.Data.Count);
        Assert.AreSame(result, repository.GetItem(result.Id));
        Assert.AreEqual("Oats", repository.GetItem(result.Id)!.MealItems.Single().Name);
    }

    [TestMethod]
    public void Create_ExplicitDatesAndMultipleMeals_PreservesDatesAndKeepsBothRecords()
    {
        // Arrange
        var store = new InMemoryMealStore();
        var repository = CreateRepository(store);
        var firstDate = new DateTime(2025, 11, 12, 9, 15, 0, DateTimeKind.Utc);
        var secondDate = new DateTime(2026, 5, 6, 18, 45, 0, DateTimeKind.Utc);
        var firstMeal = CreateMeal(701, 21, "Lunch", firstDate);
        var secondMeal = CreateMeal(702, 22, "Dinner", secondDate);

        // Act
        var firstResult = repository.Create(firstMeal);
        var secondResult = repository.Create(secondMeal);

        // Assert
        Assert.AreEqual(1, firstResult.Id);
        Assert.AreEqual(2, secondResult.Id);
        Assert.AreEqual(firstDate, firstResult.Date);
        Assert.AreEqual(secondDate, secondResult.Date);
        Assert.AreSame(firstMeal, firstResult);
        Assert.AreSame(secondMeal, secondResult);
        Assert.HasCount(2, store.Meals);
        Assert.AreSame(firstResult, store.Meals.Single(meal => meal.Name == "Lunch"));
        Assert.AreSame(secondResult, store.Meals.Single(meal => meal.Name == "Dinner"));
        Assert.HasCount(2, repository.Data);
        Assert.AreSame(firstResult, repository.GetItem(firstResult.Id));
        Assert.AreSame(secondResult, repository.GetItem(secondResult.Id));
    }

    [TestMethod]
    public void Update_ExistingMeal_ReplacesNameAndItemsWithoutCreatingDuplicate()
    {
        // Arrange
        var storedItem = CreateItem("Old item", 80, 120, 4, 15, 2);
        var originalDate = new DateTime(2025, 1, 2, 7, 0, 0, DateTimeKind.Utc);
        var existingMeal = CreateMeal(301, 31, "Original meal", originalDate, storedItem);
        var unrelatedMeal = CreateMeal(302, 32, "Unrelated meal", new DateTime(2025, 1, 3));
        var store = new InMemoryMealStore(existingMeal, unrelatedMeal);
        var repository = CreateRepository(store);
        var replacement = CreateMeal(301, 99, "Updated meal", new DateTime(2026, 9, 10));
        replacement.MealItems.Add(CreateItem("New item", 125, 275, 9, 38, 7));
        replacement.MealItems.Add(CreateItem("Second item", 30, 45, 1, 8, 0.5));

        // Act
        var result = repository.Update(replacement);

        // Assert
        Assert.AreSame(existingMeal, result);
        Assert.AreEqual("Updated meal", result.Name);
        Assert.AreEqual(31, result.UserId);
        Assert.AreEqual(originalDate, result.Date);
        Assert.HasCount(2, result.MealItems);
        Assert.IsFalse(result.MealItems.Contains(storedItem));
        Assert.IsTrue(result.MealItems.Any(item => item.Name == "New item" && item.Grams == 125 && item.Kcal == 275 && item.Protein == 9 && item.Carbs == 38 && item.Fat == 7));
        Assert.IsTrue(result.MealItems.Any(item => item.Name == "Second item" && item.Grams == 30 && item.Kcal == 45 && item.Protein == 1 && item.Carbs == 8 && item.Fat == 0.5));
        Assert.AreEqual(2, store.Meals.Count);
        Assert.AreSame(existingMeal, store.Meals.Single(meal => meal.Id == 301));
        Assert.AreSame(result, repository.GetItem(301));
        Assert.AreSame(unrelatedMeal, repository.GetItem(302));
    }

    [TestMethod]
    public void Update_EmptyReplacementCollection_RemovesAllExistingItems()
    {
        // Arrange
        var oldItem = CreateItem("Remove this item", 100, 150, 5, 20, 3);
        var existingMeal = CreateMeal(401, 41, "Before", new DateTime(2026, 2, 1), oldItem);
        var store = new InMemoryMealStore(existingMeal);
        var repository = CreateRepository(store);
        var replacement = CreateMeal(401, 41, "After", existingMeal.Date);

        // Act
        var result = repository.Update(replacement);

        // Assert
        Assert.AreSame(existingMeal, result);
        Assert.AreEqual("After", result.Name);
        Assert.IsEmpty(result.MealItems);
        Assert.IsEmpty(store.Meals.Single().MealItems);
        Assert.AreEqual(1, store.Meals.Count);
        Assert.AreSame(result, repository.GetItem(401));
    }

    [TestMethod]
    public void Update_MissingId_ThrowsNullReferenceExceptionAndLeavesOtherMealsUnchanged()
    {
        // Arrange
        var existing = CreateMeal(501, 51, "Keep unchanged", new DateTime(2026, 1, 15), CreateItem("Keep item", 60, 80, 3, 10, 1));
        var store = new InMemoryMealStore(existing);
        var repository = CreateRepository(store);
        var missing = CreateMeal(999, 51, "Missing replacement", new DateTime(2026, 7, 7));

        // Act
        var exception = Assert.ThrowsExactly<NullReferenceException>(() => repository.Update(missing));

        // Assert
        Assert.IsNotNull(exception);
        Assert.AreEqual(1, store.Meals.Count);
        Assert.AreSame(existing, store.Meals.Single());
        Assert.AreEqual("Keep unchanged", repository.GetItem(501)!.Name);
        Assert.AreEqual("Keep item", repository.GetItem(501)!.MealItems.Single().Name);
        Assert.IsNull(repository.GetItem(999));
    }

    [TestMethod]
    public void Delete_OwningUser_RemovesMealFromCacheButLeavesPersistedRecord()
    {
        // Arrange
        var target = CreateMeal(601, 61, "Delete target", new DateTime(2026, 6, 1));
        var unrelated = CreateMeal(602, 62, "Keep unrelated", new DateTime(2026, 6, 2));
        var store = new InMemoryMealStore(target, unrelated);
        var repository = CreateRepository(store);

        // Act
        var result = repository.Delete(601, 61);

        // Assert
        Assert.IsTrue(result);
        Assert.IsNull(repository.GetItem(601));
        Assert.AreEqual(1, repository.Data.Count);
        Assert.AreSame(unrelated, repository.GetItem(602));
        Assert.AreEqual(2, store.Meals.Count);
        Assert.AreSame(target, store.Meals.Single(meal => meal.Id == 601));
        Assert.AreSame(unrelated, store.Meals.Single(meal => meal.Id == 602));
    }

    [TestMethod]
    public void Delete_DifferentUser_DeniesRemovalAndLeavesMealUnchanged()
    {
        // Arrange
        var target = CreateMeal(701, 71, "Authorized owner only", new DateTime(2026, 7, 1), CreateItem("Meal item", 40, 60, 2, 9, 1));
        var store = new InMemoryMealStore(target);
        var repository = CreateRepository(store);

        // Act
        var result = repository.Delete(701, 72);

        // Assert
        Assert.IsFalse(result);
        Assert.AreEqual(1, repository.Data.Count);
        Assert.AreSame(target, repository.GetItem(701));
        Assert.AreEqual("Authorized owner only", store.Meals.Single().Name);
        Assert.AreEqual(71, store.Meals.Single().UserId);
        Assert.AreEqual("Meal item", store.Meals.Single().MealItems.Single().Name);
    }

    [TestMethod]
    public void Delete_NonexistentId_ReturnsFalseAndPreservesUnrelatedMeals()
    {
        // Arrange
        var existing = CreateMeal(801, 81, "Still present", new DateTime(2026, 8, 1));
        var store = new InMemoryMealStore(existing);
        var repository = CreateRepository(store);

        // Act
        var result = repository.Delete(899, 81);

        // Assert
        Assert.IsFalse(result);
        Assert.AreEqual(1, store.Meals.Count);
        Assert.AreSame(existing, store.Meals.Single());
        Assert.AreEqual(1, repository.Data.Count);
        Assert.AreSame(existing, repository.GetItem(801));
    }

    private static TestMealRepository CreateRepository(InMemoryMealStore store)
    {
        StoreBeingConstructed.Value = store;
        try
        {
            return new TestMealRepository(store);
        }
        finally
        {
            StoreBeingConstructed.Value = null;
        }
    }

    private static Meal CreateMeal(int id, int userId, string name, DateTime date, params MealItems[] items)
    {
        return new Meal
        {
            Id = id,
            UserId = userId,
            Name = name,
            Date = date,
            MealItems = items.ToList()
        };
    }

    private static MealItems CreateItem(string name, double grams, double kcal, double protein, double carbs, double fat)
    {
        return new MealItems
        {
            Name = name,
            Grams = grams,
            Kcal = kcal,
            Protein = protein,
            Carbs = carbs,
            Fat = fat
        };
    }

    private sealed class TestMealRepository(InMemoryMealStore store) : MealRepository
    {
        private readonly InMemoryMealStore _store = store;

        protected override DbContext CreateDbContext()
        {
            return new InMemoryMealDbContext(_store ?? StoreBeingConstructed.Value
                ?? throw new InvalidOperationException("The in-memory meal store was not provided."));
        }
    }

    private sealed class InMemoryMealStore(params Meal[] meals)
    {
        public List<Meal> Meals { get; } = meals.ToList();

        public int NextId { get; set; } = meals.Length == 0 ? 1 : meals.Max(meal => meal.Id) + 1;
    }

    private sealed class InMemoryMealDbContext(InMemoryMealStore store) : WeightDBContext(
        new DbContextOptionsBuilder<WeightDBContext>().Options)
    {
        public override DbSet<TEntity> Set<TEntity>()
        {
            if (typeof(TEntity) != typeof(Meal))
            {
                throw new NotSupportedException($"The in-memory context only supports {nameof(Meal)}.");
            }

            return (DbSet<TEntity>)(object)new InMemoryMealDbSet(store.Meals);
        }

        public override EntityEntry Add(object entity)
        {
            AddMeal(entity);
            return null!;
        }

        public override EntityEntry<TEntity> Add<TEntity>(TEntity entity)
        {
            AddMeal(entity);
            return null!;
        }

        public override int SaveChanges()
        {
            foreach (var meal in store.Meals.Where(meal => meal.Id == 0))
            {
                meal.Id = store.NextId++;
            }

            return 1;
        }

        private void AddMeal(object entity)
        {
            if (entity is not Meal meal)
            {
                throw new NotSupportedException("The in-memory context only supports meal entities.");
            }

            store.Meals.Add(meal);
        }
    }

    private sealed class InMemoryMealDbSet(List<Meal> meals) : DbSet<Meal>, IQueryable<Meal>
    {
        private IQueryable<Meal> Query => meals.AsQueryable();

        public override Microsoft.EntityFrameworkCore.Metadata.IEntityType EntityType => throw new NotSupportedException();

        Type IQueryable.ElementType => Query.ElementType;

        Expression IQueryable.Expression => Query.Expression;

        IQueryProvider IQueryable.Provider => Query.Provider;

        IEnumerator<Meal> IEnumerable<Meal>.GetEnumerator() => Query.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => Query.GetEnumerator();
    }
}




