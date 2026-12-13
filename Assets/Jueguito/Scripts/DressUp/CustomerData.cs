
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewCustomer",
    menuName = "Monster Boutique/Customer"
)]
public class CustomerData : ScriptableObject
{
    [Header("General Information")]
    [SerializeField] private string id;
    [SerializeField] private string displayName;
    [SerializeField] private string monsterType;

    [Header("Personality")]
    [SerializeField, TextArea(3, 5)]
    private string description;

    // Propiedades de lectura
    public string Id => id;
    public string DisplayName => displayName;
    public string MonsterType => monsterType;
    public string Description => description;
}
