using NUnit.Framework;
using BITSClasses.Models;
using System.Linq;

namespace BITSTests;

public class RecipeTests
{
    [Test]
    public void GetAllRecipesTest()
    {
        using BitsContext db = new BitsContext();

        var recipes = db.Recipes.ToList();

        Assert.That(recipes.Count, Is.GreaterThan(0));
    }

    [Test]
    public void GetRecipeByIdTest()
    {
        using BitsContext db = new BitsContext();

        var recipe = db.Recipes.FirstOrDefault();

        Assert.That(recipe, Is.Not.Null);
    }

    [Test]
    public void GetIngredientsTest()
    {
        using BitsContext db = new BitsContext();

        var ingredients = db.Ingredients.ToList();

        Assert.That(ingredients.Count, Is.GreaterThan(0));
    }

    [Test]
    public void GetRecipeIngredientsTest()
    {
        using BitsContext db = new BitsContext();

        var recipe = db.Recipes.FirstOrDefault();

        var recipeIngredients = db.RecipeIngredients
            .Where(r => r.RecipeId == recipe.RecipeId)
            .ToList();

        Assert.That(recipeIngredients.Count, Is.GreaterThan(0));
    }
}
