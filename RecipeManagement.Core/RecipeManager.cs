using System;
using System.Collections.Generic;
using System.Linq;

namespace RecipeManagement.Core;

/// <summary>
/// RecipeManager implementation: Part A core data structures +
/// Part B LINQ searches, protein report and saved-recipe feature.
/// </summary>
public sealed class RecipeManager : IRecipeManager
{
    // ---- Part A: five nominated collections ----
    private readonly Dictionary<int, Recipe> _recipes = new();
    private readonly List<string> _shoppingList = new();
    private readonly LinkedList<int> _cookingPlan = new();
    private readonly Stack<int> _removedRecipes = new();
    private readonly Queue<string> _instructions = new();

    // ---- Part B: student-selected collection for saved recipes ----
    // HashSet<int>: O(1) add / remove / contains, and prevents duplicates automatically.
    private readonly HashSet<int> _savedRecipes = new();

    public RecipeManager(IEnumerable<Recipe> recipes)
    {
        if (recipes is null)
        {
            throw new ArgumentNullException(nameof(recipes));
        }

        foreach (Recipe recipe in recipes)
        {
            if (recipe.Id <= 0 || string.IsNullOrWhiteSpace(recipe.Title))
            {
                throw new ArgumentException("Recipe ID must be positive and title must not be blank.");
            }

            if (_recipes.ContainsKey(recipe.Id))
            {
                throw new ArgumentException("Duplicate recipe ID: " + recipe.Id);
            }

            _recipes[recipe.Id] = recipe;
        }
    }

    // ---- Counts ----
    public int RecipeCount => _recipes.Count;
    public int ShoppingItemCount => _shoppingList.Count;
    public int CookingPlanCount => _cookingPlan.Count;
    public int PendingInstructionCount => _instructions.Count;
    public int RemovedRecipeCount => _removedRecipes.Count;

    // ================= Part A.1: catalogue =================
    public bool AddRecipe(Recipe recipe)
    {
        if (recipe is null)
        {
            throw new ArgumentNullException(nameof(recipe));
        }

        if (recipe.Id <= 0 || string.IsNullOrWhiteSpace(recipe.Title) || _recipes.ContainsKey(recipe.Id))
        {
            return false;
        }

        _recipes[recipe.Id] = recipe;
        return true;
    }

    public Recipe? FindRecipe(int recipeId)
    {
        _recipes.TryGetValue(recipeId, out Recipe? found);
        return found;
    }

    public bool RemoveRecipe(int recipeId)
    {
        if (!_recipes.ContainsKey(recipeId) || _cookingPlan.Contains(recipeId))
        {
            return false;
        }

        _recipes.Remove(recipeId);
        return true;
    }

    // ================= Part A.1: shopping list =================
    public int AddIngredientsToShoppingList(int recipeId)
    {
        if (!_recipes.TryGetValue(recipeId, out Recipe? recipe))
        {
            return 0;
        }

        int added = 0;
        foreach (string ingredient in recipe.Ingredients)
        {
            _shoppingList.Add(ingredient);
            added++;
        }

        return added;
    }

    public IReadOnlyList<string> GetShoppingList() => _shoppingList.AsReadOnly();

    public void ClearShoppingList() => _shoppingList.Clear();

    // ================= Part A.2: cooking plan + stack + queue =================
    public bool AddRecipeToCookingPlan(int recipeId)
    {
        if (!_recipes.ContainsKey(recipeId) || _cookingPlan.Contains(recipeId))
        {
            return false;
        }

        _cookingPlan.AddLast(recipeId);
        return true;
    }

    public bool RemoveRecipeFromCookingPlan(int recipeId)
    {
        if (!_cookingPlan.Remove(recipeId))
        {
            return false;
        }

        _removedRecipes.Push(recipeId);
        return true;
    }

    public bool RestoreLastRemovedRecipe()
    {
        if (_removedRecipes.Count == 0)
        {
            return false;
        }

        int recipeId = _removedRecipes.Pop();
        if (_recipes.ContainsKey(recipeId) && !_cookingPlan.Contains(recipeId))
        {
            _cookingPlan.AddLast(recipeId);
            return true;
        }

        return false;
    }

    public int? PeekLastRemovedRecipe()
    {
        if (_removedRecipes.Count == 0)
        {
            return null;
        }

        return _removedRecipes.Peek();
    }

    public IReadOnlyList<int> GetCookingPlan() => new List<int>(_cookingPlan).AsReadOnly();

    public bool StartCooking(int recipeId)
    {
        if (!_recipes.TryGetValue(recipeId, out Recipe? recipe) || recipe.Instructions.Count == 0)
        {
            return false;
        }

        _instructions.Clear();
        foreach (string instruction in recipe.Instructions)
        {
            _instructions.Enqueue(instruction);
        }

        return true;
    }

    public string? PeekNextInstruction()
    {
        if (_instructions.Count == 0)
        {
            return null;
        }

        return _instructions.Peek();
    }

    public string? CompleteNextInstruction()
    {
        if (_instructions.Count == 0)
        {
            return null;
        }

        return _instructions.Dequeue();
    }

    // ================= Part B: LINQ searches =================
    public IReadOnlyList<Recipe> SearchByTitle(string searchText)
    {
        // Blank search returns all recipes; otherwise case-insensitive partial match.
        return _recipes.Values
            .Where(r => string.IsNullOrWhiteSpace(searchText)
                        || r.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<Recipe> SearchByIngredient(string searchText)
    {
        // Match against the original ingredient strings, case-insensitive.
        return _recipes.Values
            .Where(r => string.IsNullOrWhiteSpace(searchText)
                        || r.Ingredients.Any(i => i.Contains(searchText, StringComparison.OrdinalIgnoreCase)))
            .ToList()
            .AsReadOnly();
    }

    // ================= Part B: highest-protein report =================
    public IReadOnlyList<Recipe> GetHighestProteinRecipes(int count)
    {
        if (count <= 0)
        {
            return Array.Empty<Recipe>();
        }

        return _recipes.Values
            .Where(r => r.Nutrition?.ProteinG is not null)          // exclude missing protein
            .OrderByDescending(r => r.Nutrition!.ProteinG)
            .Take(count)
            .ToList()
            .AsReadOnly();
    }

    // ================= Part B: saved recipes (HashSet<int>) =================
    public bool AddSavedRecipe(int recipeId)
    {
        if (!_recipes.ContainsKey(recipeId) || _savedRecipes.Contains(recipeId))
        {
            return false;
        }

        _savedRecipes.Add(recipeId);
        return true;
    }

    public bool RemoveSavedRecipe(int recipeId) => _savedRecipes.Remove(recipeId);

    public bool IsRecipeSaved(int recipeId) => _savedRecipes.Contains(recipeId);

    public IReadOnlyList<int> GetSavedRecipes() => _savedRecipes.ToList().AsReadOnly();
}
