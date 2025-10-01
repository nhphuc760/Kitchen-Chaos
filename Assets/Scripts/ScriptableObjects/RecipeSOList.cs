using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewRecipeList", menuName = "ScriptableObjects/RecipeList", order = 6)]
public class RecipeSOList : ScriptableObject
{
   public List<RecipeSO> recipeSOList;
}
