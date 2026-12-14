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

    [Header("Respuestas después del vestidor")]
    [SerializeField] private ReactionSet reactions;
    public ReactionSet Reactions => reactions;

    public OrderData Order => order;
    public DialogueLine[] Lines => lines;
}
