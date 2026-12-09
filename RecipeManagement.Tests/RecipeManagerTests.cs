using System.Collections.Generic;
using System.Linq;
using RecipeManagement.Core;

namespace RecipeManagement.Tests;

/// <summary>
/// Example tests from the assignment specification. Add your own tests as you work.
/// </summary>
public sealed class RecipeManagerTests
{
    [Fact]
    public void Constructor_BuildsRecipeDictionary()
    {
        var manager = CreateManager();
        Assert.Equal(2, manager.RecipeCount);
        Assert.Equal("Recipe A", manager.FindRecipe(10)?.Title);
    }

    [Fact]
    public void InstructionsAreCompletedInFileOrder()
    {
        var manager = CreateManager();
        Assert.True(manager.StartCooking(10));
        Assert.Equal("First step", manager.PeekNextInstruction());
        Assert.Equal("First step", manager.CompleteNextInstruction());
        Assert.Equal("Second step", manager.PeekNextInstruction());
    }

    [Fact]
    public void RemovedRecipesAreRestoredLastInFirstOut()
    {
        var manager = CreateManager();
        manager.AddRecipeToCookingPlan(10);
        manager.AddRecipeToCookingPlan(20);
        manager.RemoveRecipeFromCookingPlan(10);
        manager.RemoveRecipeFromCookingPlan(20);
        Assert.Equal(20, manager.PeekLastRemovedRecipe());
        Assert.True(manager.RestoreLastRemovedRecipe());
        Assert.Equal(new[] { 20 }, manager.GetCookingPlan());
    }

    private static RecipeManager CreateManager()
    {
        return new RecipeManager(new[]
        {
            new Recipe
            {
                Id = 10,
                Title = "Recipe A",
                Ingredients = new() { "1 apple" },
                Instructions = new() { "First step", "Second step" }
            },
            new Recipe
            {
                Id = 20,
                Title = "Recipe B"
            }
        });
    }
}

/// <summary>
/// Part B tests: LINQ searches, protein report, saved-recipe collection and integration.
/// </summary>
public sealed class RecipeManagerPartBTests
{
    private static RecipeManager CreateManager()
    {
        return new RecipeManager(new[]
        {
            new Recipe
            {
                Id = 1, Title = "Apple Pie",
                Ingredients = new() { "2 apples", "flour" },
                Nutrition = new NutritionInfo { ProteinG = 3.0 }
            },
            new Recipe
            {
                Id = 2, Title = "Banana Bread",
                Ingredients = new() { "3 bananas", "flour" },
                Nutrition = new NutritionInfo { ProteinG = 5.0 }
            },
            new Recipe
            {
                Id = 3, Title = "Chicken Salad",
                Ingredients = new() { "chicken", "lettuce" },
                Nutrition = new NutritionInfo { ProteinG = 20.0 }
            },
            new Recipe
            {
                Id = 4, Title = "Mystery Dish",
                Ingredients = new() { "water" },
                Nutrition = null   // missing protein data
            }
        });
    }

    [Fact]
    public void SearchByTitle_IsCaseInsensitivePartialMatch()
    {
        var manager = CreateManager();
        var apple = manager.SearchByTitle("apple");
        Assert.Single(apple);
        Assert.Equal(1, apple[0].Id);
        Assert.Single(manager.SearchByTitle("PIE"));
    }

    [Fact]
    public void SearchByTitle_Blank_ReturnsAll()
    {
        var manager = CreateManager();
        Assert.Equal(4, manager.SearchByTitle("   ").Count);
    }

    [Fact]
    public void SearchByIngredient_IsCaseInsensitive()
    {
        var manager = CreateManager();
        var results = manager.SearchByIngredient("FLOUR");
        Assert.Equal(2, results.Count);
        Assert.Contains(results, r => r.Id == 1);
        Assert.Contains(results, r => r.Id == 2);
    }

    [Fact]
    public void HighestProtein_ExcludesMissingData_AndOrdersDescending()
    {
        var manager = CreateManager();
        var top = manager.GetHighestProteinRecipes(2);
        Assert.Equal(2, top.Count);
        Assert.Equal(3, top[0].Id);   // 20.0 g
        Assert.Equal(2, top[1].Id);   // 5.0 g
        // recipe 4 (no nutrition) must never appear
        Assert.DoesNotContain(top, r => r.Id == 4);
    }

    [Fact]
    public void HighestProtein_ZeroOrNegative_ReturnsEmpty()
    {
        var manager = CreateManager();
        Assert.Empty(manager.GetHighestProteinRecipes(0));
        Assert.Empty(manager.GetHighestProteinRecipes(-3));
    }

    [Fact]
    public void SavedRecipe_AddMissing_ReturnsFalse()
    {
        var manager = CreateManager();
        Assert.False(manager.AddSavedRecipe(999));
    }

    [Fact]
    public void SavedRecipe_NoDuplicates_And_Membership()
    {
        var manager = CreateManager();
        Assert.True(manager.AddSavedRecipe(1));
        Assert.False(manager.AddSavedRecipe(1));   // duplicate rejected
        Assert.True(manager.IsRecipeSaved(1));
        Assert.Contains(1, manager.GetSavedRecipes());
    }

    [Fact]
    public void SavedRecipe_Remove()
    {
        var manager = CreateManager();
        manager.AddSavedRecipe(2);
        Assert.True(manager.RemoveSavedRecipe(2));
        Assert.False(manager.IsRecipeSaved(2));
        Assert.False(manager.RemoveSavedRecipe(2)); // already removed
    }

    [Fact]
    public void IntegratedWorkflow_SearchThenSaveAndRemove()
    {
        var manager = CreateManager();
        // search after construction
        var found = manager.SearchByTitle("chicken");
        Assert.Single(found);
        int id = found[0].Id;
        // add to saved, then remove
        Assert.True(manager.AddSavedRecipe(id));
        Assert.True(manager.IsRecipeSaved(id));
        Assert.True(manager.RemoveSavedRecipe(id));
        Assert.False(manager.IsRecipeSaved(id));
    }
}
