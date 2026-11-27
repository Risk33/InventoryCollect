using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryCells : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image icon;

    public bool isClicked = false;

    public bool isHovering = false;

    public GameObject SelectedObjectUI;

    private FunniItem curItem;

    public FunniItem CurItem => curItem;

    private void Start()
    {
        UpdateUI();
    }
    public void Set_Item(FunniItem item, int amount = 1)
    {   // 내부 데이터 상에서만 변경 후, UI 업데이트
        curItem = item;

        UpdateUI();
    }

    protected void UpdateUI()
    {
        if (curItem != null)
        {
            icon.enabled = true;
            icon.sprite = curItem.icon;
        }
        else
        {
            icon.enabled=false;
        }
    }

    public void SelectCell()
    {
        isClicked = true;
        SelectedObjectUI.SetActive(true);
    }

    public void DeSelectCell()
    {
        isClicked = false;
        SelectedObjectUI.SetActive(false);
    }

    public void ClearCell()
    {
        
        curItem = null;
      
        UpdateUI();
    }

    public bool HasItem()
    {
        return curItem != null;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log(gameObject.name + "호버 시작");
        isHovering = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
    }
}
