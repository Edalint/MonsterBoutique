
using UnityEngine;

public class DressUpManager : MonoBehaviour
{
    // Prendas disponibles de cada categoria
    [SerializeField] private GameObject[] tops;
    [SerializeField] private GameObject[] bottoms;

    // Conjunto inicial
    private void Start()
    {
        EquipTop(0);
        EquipBottom(0);
    }

    // Equipar prendas
    public void EquipTop(int index)
    {
        EquipClothing(tops, index);
    }

    public void EquipBottom(int index)
    {
        EquipClothing(bottoms, index);
    }

    // Desequipar prendas
    [ContextMenu("Test - Remove Top")]
    public void RemoveTop()
    {
        EquipTop(-1);
    }

    [ContextMenu("Test - Remove Bottom")]
    public void RemoveBottom()
    {
        EquipBottom(-1);
    }

    // Logica principal del equipamiento
    private void EquipClothing(GameObject[] clothes, int index)
    {
        if (clothes == null || index < -1 || index >= clothes.Length)
        {
            Debug.LogWarning("Indice de prenda no valido");
            return;
        }

        for (int i = 0; i < clothes.Length; i++)
        {
            if (clothes[i] != null)
            {
                clothes[i].SetActive(i == index);
            }
            else
            {
                Debug.LogWarning("Hay una prenda sin asignar");
            }
        }
    }

    // Funciones temporales para hacer pruebas
    [ContextMenu("Test - Pink Top")]
    private void TestPinkTop()
    {
        EquipTop(0);
    }

    [ContextMenu("Test - Black Top")]
    private void TestBlackTop()
    {
        EquipTop(1);
    }

    [ContextMenu("Test - Purple Bottom")]
    private void TestPurpleBottom()
    {
        EquipBottom(0);
    }

    [ContextMenu("Test - Blue Bottom")]
    private void TestBlackBottom()
    {
        EquipBottom(1);
    }
}
