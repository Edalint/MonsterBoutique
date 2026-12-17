using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [Header("Visita")]
    [Tooltip("Una conversación por pedido, en orden de juego.")]
    [SerializeField] private DialogueData[] secuencia;
    private DialogueData dialogue;
    private bool Ultimo => session.Position + 1 >= secuencia.Length;
    [SerializeField] private DressUpManager customerView;
    [Header("Interfaz")]
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Button nextButton;
    [SerializeField] private TMP_Text nextButtonText;
    [SerializeField] private TMP_Text orderNote;

    private VisitSession session;
    private int index;
    private bool leaving;
    private DialogueLine[] reply;
    private bool finished;

    private void Start()
    {
        session = VisitSession.Instance;
        if (session == null || customerView == null || speakerText == null ||
            dialogueText == null || nextButton == null || nextButtonText == null)
        {
            Debug.LogError("Revisa VisitSession y las referencias de DialogueManager.");
            enabled = false;
            return;
        }

        if (secuencia == null || secuencia.Length == 0 || session.Position >= secuencia.Length)
        {
            Debug.LogError("Configura Secuencia en DialogueManager.",this);
            enabled = false;
            return;
        }
        foreach (var entry in secuencia)
        {
            if (!entry || !entry.Order || !entry.Order.Customer ||
                entry.Lines == null || entry.Lines.Length == 0 ||
                System.Array.Exists(entry.Lines,l => l == null || string.IsNullOrWhiteSpace(l.text)))
            {
                Debug.LogError("Revisa las entradas de Secuencia y sus frases.",this);
                enabled = false;
                return;
            }
        }
        dialogue = session.Dialogue != null ? session.Dialogue : secuencia[session.Position];

        nextButton.onClick.AddListener(AdvanceDialogue);
        if (session.Result != null) ShowReturn();
        else Restart();
    }

    private void OnDestroy()
    {
        if (nextButton != null)
            nextButton.onClick.RemoveListener(AdvanceDialogue);
    }

    private void Restart()
    {
        reply = null;
        finished = false;
        session.ClearVisit();
        index = 0;
        customerView.ShowOutfit(null);
        ShowLine();
    }

    private void ShowLine()
    {
        DialogueLine line = dialogue.Lines[index];
        speakerText.text = line.speaker == Speaker.Customer
            ? dialogue.Order.Customer.DisplayName : "Tú";
        dialogueText.text = line.text;
        bool last = index == dialogue.Lines.Length - 1;
        nextButtonText.text = last ? "Ir al vestidor" : "Continuar";
        if (orderNote != null)
        {
            orderNote.gameObject.SetActive(last);
            orderNote.text = dialogue.Order.Quote;
        }
    }

    private void AdvanceDialogue()
    {
        if (leaving || !isActiveAndEnabled) return;
        if (finished)
        {
            if (Ultimo)
            {
                leaving = session.ReturnToMenu();
                nextButton.interactable = !leaving;
            }
            else if (session.Advance())
            {
                dialogue = secuencia[session.Position];
                Restart();
            }
            return;
        }
        if (reply != null)
        {
            index++;
            if (index < reply.Length) ShowReply();
            else FinishVisit();
            return;
        }
        if (index + 1 < dialogue.Lines.Length)
        {
            index++;
            ShowLine();
            return;
        }
        OrderData order = dialogue.Order;
        if ((order.RequiresStyle && order.RequiredStyle == null) ||
            (order.RequiredColors != null && System.Array.Exists(order.RequiredColors, c => c == null)))
        {
            Debug.LogError("Falta un estilo o color en el pedido. Revisa el catálogo.");
            return;
        }
        leaving = session.BeginVisit(dialogue);
        nextButton.interactable = !leaving;
    }

    private void ShowReturn()
    {
        if (orderNote != null) orderNote.gameObject.SetActive(false);
        customerView.ShowOutfit(session.SelectedClothes);
        index = 0;
        ReactionSet set = dialogue.Reactions;
        reply = set != null ? set.SelectLines(session.Result) : null;
        string tier = ReactionSet.Tier(session.Result);
        if (reply != null)
        {
            DialogueLine[] valid = System.Array.FindAll(reply,
                l => l != null && !string.IsNullOrWhiteSpace(l.text));
            if (valid.Length != reply.Length)
                Debug.LogWarning($"{dialogue.name}: revisa las frases vacías de {set.name} / {tier}.", set);
            reply = valid;
        }
        if (reply == null || reply.Length == 0)
        {
            string reason = set == null ? "asigna Reactions" : $"rellena {set.name} / {tier}";
            Debug.LogWarning($"{dialogue.name}: {reason}. Se usa una respuesta provisional.", dialogue);
            string message;
            switch (tier)
            {
                case "Incomplete": message = "Creo que falta alguna prenda de las que pedí."; break;
                case "Perfect": message = "¡Es justo lo que quería!"; break;
                case "Happy": message = "Me gusta cómo queda el conjunto."; break;
                case "Unsure": message = "Todavía no me convence del todo."; break;
                default: message = "Buscaba algo un poco diferente."; break;
            }
            reply = new[] { new DialogueLine { speaker = Speaker.Customer, text = message } };
        }
        ShowReply();
    }

    private void ShowReply()
    {
        DialogueLine line = reply[index];
        speakerText.text = line.speaker == Speaker.Customer
            ? session.CurrentOrder.Customer.DisplayName : "Tú";
        dialogueText.text = line.text;
        nextButtonText.text = index + 1 == reply.Length ? "Cerrar visita" : "Continuar";
    }

    private void FinishVisit()
    {
        OrderResult result = session.Result;
        string status = result.IsComplete ? "Pedido completo" : "Faltan prendas";
        speakerText.text = "Resultado";
        dialogueText.text = $"{status} · Satisfacción: {result.TotalPercent:0.#}%\n{BoutiqueStock.Receipt}";
        string action = Ultimo ? "Volver al menú" : "Siguiente pedido";
        nextButtonText.text = action;
        // La interfaz personalizada utiliza una flecha con el rótulo oculto.
        if (!nextButtonText.gameObject.activeInHierarchy || !nextButtonText.enabled || nextButtonText.color.a < 0.01f)
            dialogueText.text += "\n<size=75%>" + action + "</size>";
        finished = true;
        reply = null;
    }
}
