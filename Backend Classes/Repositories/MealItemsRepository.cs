using Backend_Classes.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Classes.Repositories;

public class MealItemsRepository : RepositoryBase<MealItems>
{
    public IEnumerable<MealItems> GetMealItemsByMealId(int mealId)
    {
        return Data.Select(x => x.Value).Where(x => x.MealId == mealId);
    }

}
