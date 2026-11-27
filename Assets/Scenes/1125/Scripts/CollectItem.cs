using UnityEngine;

public class CollectableItem : MonoBehaviour
{
    [SerializeField] FunniItem watItem;

    private void OnTriggerEnter(Collider other)
    {
        InventoryMG._Inst.Add_Item(watItem);

        Destroy(gameObject);
    }

    private void Update()
    {
        transform.Rotate(0, 5, 0);
    }
}
