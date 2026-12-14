using UnityEngine;

[CreateAssetMenu(menuName = "Monster Boutique/Reactions", fileName = "REA_")]
public class ReactionSet : ScriptableObject
{
    [SerializeField] private DialogueLine[] incomplete = {
        new DialogueLine { text = "Espera, ¿y el resto del pedido?" },
        new DialogueLine { speaker = Speaker.Owner, text = "Tienes razón. Me he dejado algo." }
    };
    [SerializeField] private DialogueLine[] perfect = {
        new DialogueLine { text = "¡Este me lo llevo puesto! Ahora sí, te cuento lo del escaparate." },
        new DialogueLine { speaker = Speaker.Owner, text = "¿El de enfrente? ¿Quién encendió las luces?" },
        new DialogueLine { text = "Nadie. El maniquí las enciende cuando se queda solo." }
    };
    [SerializeField] private DialogueLine[] happy = {
        new DialogueLine { text = "Me gusta. Le daré mi toque y ya lo tengo." },
        new DialogueLine { text = "Por cierto, si el maniquí de enfrente te saluda, devuélvele el saludo." }
    };
    [SerializeField] private DialogueLine[] unsure = {
        new DialogueLine { text = "Hay algo que me gusta, pero todavía no me veo con el conjunto." },
        new DialogueLine { speaker = Speaker.Owner, text = "La próxima vez afinamos un poco más." }
    };
    [SerializeField] private DialogueLine[] unhappy = {
        new DialogueLine { text = "Creo que no me expliqué bien. Buscaba algo bastante distinto." }
    };

    public static string Tier(OrderResult result)
    {
        if (!result.IsComplete) return "Incomplete";
        if (result.TotalPercent >= 100f) return "Perfect";
        if (result.TotalPercent >= 75f) return "Happy";
        if (result.TotalPercent >= 50f) return "Unsure";
        return "Unhappy";
    }

    public DialogueLine[] SelectLines(OrderResult result)
    {
        switch (Tier(result))
        {
            case "Incomplete": return incomplete;
            case "Perfect": return perfect;
            case "Happy": return happy;
            case "Unsure": return unsure;
            default: return unhappy;
        }
    }
}
