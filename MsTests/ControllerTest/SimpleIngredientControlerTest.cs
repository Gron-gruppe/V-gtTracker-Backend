using Backend_Classes.Interfaces;
using Backend_Classes.Models;
using Backend_Classes.Repositories;
using Microsoft.AspNetCore.Mvc;
using VægtTracker___Backend.Controllers;

namespace MsTests;

[TestClass]
public class SimpleIngredientControlerTest
{
    [TestMethod]
    public void SimpleIngredientController_Get_Succes()
    {
        ISimpleIngredientRepository simpleIngredientRepository = new SimpleIngredientRepository();
        SimpleIngredientController simpleIngredientController = new SimpleIngredientController(simpleIngredientRepository);

        var result = simpleIngredientController.Get();

        Assert.IsInstanceOfType<ActionResult<IEnumerable<SimpleIngredient>>>(result);
    }

    [TestMethod]
    [DataRow("ris")]
    public void SimpleIngredientController_Search_succes(string searchTerm)
    {
        ISimpleIngredientRepository simpleIngredientRepository = new SimpleIngredientRepository();
        SimpleIngredientController simpleIngredientController = new SimpleIngredientController(simpleIngredientRepository);

        var result = simpleIngredientController.Search(searchTerm);

        Assert.IsInstanceOfType<ActionResult<IEnumerable<SimpleIngredient>>>(result);
    }
}
