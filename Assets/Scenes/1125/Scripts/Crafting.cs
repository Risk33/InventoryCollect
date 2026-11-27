using UnityEditor.Rendering;
using UnityEngine;

public class Crafting1 : MonoBehaviour
{
    public Recipe[] recipes;

    public FunniItem TryCrafting(FunniItem item1, FunniItem item2)
    {
        foreach (Recipe recipe in recipes) {
            if (recipe.ingreds[0] == item1) {
                if (recipe.ingreds[1] == item2) {
                    return recipe.result;
                }
            }
            if (recipe.ingreds[1] == item1)
            {
                if (recipe.ingreds[0] == item2)
                {
                    return recipe.result;
                }
            }
        }
        return null;
    }
}
