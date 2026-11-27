using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public enum WatConsumable{
    health,
    moveSpeed,
    sword
}

[CreateAssetMenu(fileName = "Item", menuName = "Custom/FunniItem")]
public class FunniItem : ScriptableObject
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Sprite icon;

    public string itemName;

    public bool isConsumable = false;

    [Header("만약 소비 가능 아이템이라면?")]
    public WatConsumable curConsumable;

    public int value = 0; //카테고리에 따라 기능이 달라짐?
}
