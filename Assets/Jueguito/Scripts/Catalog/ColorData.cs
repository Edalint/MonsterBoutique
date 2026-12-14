using UnityEngine;

[CreateAssetMenu(menuName = "Monster Boutique/Color", fileName = "NewColor")]
public class ColorData : ScriptableObject
{
    [SerializeField] private string displayName;
    public Color swatch = Color.white;
    public string DisplayName => string.IsNullOrWhiteSpace(displayName)
        ? name : displayName.Trim();
    public override string ToString() => DisplayName;
}
