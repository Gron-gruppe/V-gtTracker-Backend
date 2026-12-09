using Backend_Classes.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend_Classes.Repositories;

public class MealDataPointRepository
{
    private MealRepository _mealRepository;
    

    public MealDataPointRepository(MealRepository mealRepository)
    {
        _mealRepository = mealRepository;
    }

   

}
