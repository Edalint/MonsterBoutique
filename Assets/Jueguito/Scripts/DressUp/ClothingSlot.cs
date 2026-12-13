
using UnityEngine;

[System.Serializable]
public class ClothingSlot
{
    [SerializeField] private ClothingCategory category;
    [SerializeField] private GameObject[] items;
    [SerializeField] private int initialIndex = 0;

    public ClothingCategory Category => category;
    public GameObject[] Items => items;
    public int InitialIndex => initialIndex;
}
