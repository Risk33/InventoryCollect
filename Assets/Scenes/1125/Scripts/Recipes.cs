using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Custom/Recipe")]
public class Recipe : ScriptableObject
{
    public FunniItem[] ingreds;

    public FunniItem result;
}
