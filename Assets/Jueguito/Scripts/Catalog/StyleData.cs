using UnityEngine;

[CreateAssetMenu(menuName = "Monster Boutique/Style", fileName = "NewStyle")]
public class StyleData : ScriptableObject
{
    [SerializeField] private string displayName;
    public string DisplayName => string.IsNullOrWhiteSpace(displayName)
        ? name : displayName.Trim();
    public override string ToString() => DisplayName;
}
