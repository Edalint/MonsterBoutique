using UnityEngine;

public enum Speaker { Customer, Owner }

[System.Serializable]
public class DialogueLine
{
    public Speaker speaker;
    [TextArea(2, 5)] public string text;
}

[CreateAssetMenu(fileName = "DLG_", menuName = "Monster Boutique/Dialogue")]
public class DialogueData : ScriptableObject
{
    [SerializeField] private OrderData order;
    [SerializeField] private DialogueLine[] lines;

    public OrderData Order => order;
    public DialogueLine[] Lines => lines;
}
