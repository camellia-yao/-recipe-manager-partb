# Design

Part B extends the Part A Recipe Manager with LINQ searches, a highest-protein
report and a saved/favourite recipe feature.

## 1. Saved recipe collection

For the saved/favourite feature I selected a **`HashSet<int>`**.

- **Add:** `Add(id)` inserts in average **O(1)** and automatically rejects
  duplicates, so duplicate prevention needs no extra code.
- **Remove:** `Remove(id)` deletes in average **O(1)** and returns a bool that
  tells me whether the item was present.
- **Contains / membership:** `Contains(id)` checks in average **O(1)**, which
  makes `IsRecipeSaved` fast.
- **Duplicate prevention:** a `HashSet` cannot store the same value twice, which
  matches the requirement that a recipe may only be saved once.
- **Returning the IDs:** `GetSavedRecipes` copies the set into a `List<int>`;
  the requirement does not care about order, so no ordering is imposed.

A `HashSet<int>` is the natural choice because the operations required are
exactly set-style operations (add / remove / contains) on unique values.

## 2. Integration

The Part B features reuse the existing Part A `RecipeManager` and its recipe
catalogue. `SearchByTitle`, `SearchByIngredient` and `GetHighestProteinRecipes`
run LINQ queries over the same `Dictionary<int, Recipe>` (`_recipes.Values`)
that Part A builds in its constructor, so no duplicated data is kept. The
saved-recipe feature stores only recipe IDs in a `HashSet<int>` and validates
them against that same dictionary (`AddSavedRecipe` rejects IDs that do not
exist). This keeps a single source of truth for recipes and lets the new
features work alongside the Part A behaviour (catalogue, shopping list, cooking
plan, stack and queue) without changing it.

## 3. Basic complexity

| Operation | Structure | Expected complexity | Reason |
| --- | --- | --- | --- |
| Lookup recipe by ID | Dictionary | Average O(1) | Hash-based key lookup. |
| Traverse cooking plan | LinkedList | O(n) | Each planned recipe may need to be visited. |
| Complete next instruction | Queue | O(1) | The item at the front is removed. |
| LINQ title / ingredient search | Recipe collection | O(n) | Each recipe may need to be inspected. |
| Check whether a recipe is saved | HashSet | Average O(1) | Hash-based membership check. |
| Add a saved recipe | HashSet | Average O(1) | Hash-based insertion; duplicates rejected automatically. |
| Remove a saved recipe | HashSet | Average O(1) | Hash-based removal. |
| Return all saved recipes | HashSet | O(n) | Copies each saved ID into a list. |
