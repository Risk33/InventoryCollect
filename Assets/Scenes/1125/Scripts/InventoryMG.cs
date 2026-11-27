using NUnit.Framework.Interfaces;
using System.Collections.Generic;
using UnityEngine;

public class InventoryMG : MonoBehaviour
{
    public bool canInteract = false;
    [SerializeField] public Crafting1 crafting;
    [SerializeField] Score score;
    public static InventoryMG _Inst { get; private set; }
    protected List<InventoryCells> _inventoryCells = new();

    private InventoryCells tempCell;

    [SerializeField] GameObject inventoryCellPr;
    private void Awake()
    {
        if (_Inst != null && _Inst != this)
        {
            Destroy(gameObject);
            return;
        }
        _Inst = this;

        _inventoryCells.AddRange(inventoryCellPr.GetComponentsInChildren<InventoryCells>());
    }


    public void Add_Item(FunniItem item)
    {
        // remainAmount°¡ ³²¾Ò´Ù¸é, ³²Àº ºó ¼¿¿¡ Ãß°¡
        foreach (InventoryCells cell in _inventoryCells)
        {
            if (!cell.HasItem())
            {
                cell.Set_Item(item);
                score.AddScore(100, "¾ÆÀÌÅÛ È¹µæ");
                return;
            }
            else
            {
                Debug.Log(cell.name + "½½·Ô ²Ë Âü");
            }   
        }
    }

    protected void Click()
    {
        if (!canInteract) return;
        if (Input.GetMouseButtonDown(0))
        {
            InventoryCells targetCell = FindHoveredCell();
            Debug.Log(targetCell);
            if (targetCell != null)
            {
                if (!targetCell.HasItem()) return;
                if(tempCell != null && tempCell.CurItem != targetCell.CurItem)
                {
                    FunniItem result = crafting.TryCrafting(targetCell.CurItem, tempCell.CurItem);
                    if (result == null)
                    {
                        tempCell.DeSelectCell();
                        tempCell = null;
                        //targetCell.SelectCell();
                    }
                    else
                    {
                        targetCell.Set_Item(result);
                        score.AddScore(10, "Á¶ÇÕÇÔ");
                        tempCell.ClearCell();
                        tempCell.DeSelectCell();
                        tempCell = null;
                    }
                }
                else if(tempCell == targetCell) {
                    targetCell.DeSelectCell();
                    tempCell = null;
                }
                else
                {
                    targetCell.SelectCell();
                    tempCell = targetCell;
                }
            }
        }
    }

    protected virtual InventoryCells FindHoveredCell()
    {
        foreach (InventoryCells cell in _inventoryCells)
        {
            if (cell.isHovering) return cell;
        }
        return null;
    }

    public void TryClearSelectedCell()
    {
        foreach(InventoryCells cell in _inventoryCells)
        {
            if(cell.isClicked == true)
            {
                cell.ClearCell();
                cell.DeSelectCell();
            }
        }
    }


    public void TryConsumeItem()
    {
        if (Input.GetMouseButtonDown(1))
        {
            InventoryCells targetCell = FindHoveredCell();
            Debug.Log(targetCell);
            if (targetCell == null || targetCell.CurItem == null) return;
            if (targetCell.CurItem.isConsumable == false) return;
            if (targetCell.CurItem.curConsumable == WatConsumable.health)
            {
                PlayerHealth._Inst.AddHP(targetCell.CurItem.value);
                score.AddScore(targetCell.CurItem.value * 10, "È¸º¹ÇÔ");
            }

            targetCell.ClearCell();
            targetCell = null;
        }
    }

    void Update()
    {
        Click();
        TryConsumeItem();
    }
}
