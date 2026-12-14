using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [Header("Visita")]
    [SerializeField] private DialogueData dialogue;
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

        if (session.Dialogue != null) dialogue = session.Dialogue;

        if (dialogue == null || dialogue.Order == null ||
            dialogue.Order.Customer == null || dialogue.Lines == null ||
            dialogue.Lines.Length == 0 ||
            System.Array.Exists(dialogue.Lines,
                line => line == null || string.IsNullOrWhiteSpace(line.text)))
        {
            Debug.LogError("Comprueba la conversación, sus frases, el pedido y la clienta.");
            enabled = false;
            return;
        }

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
            orderNote.text = "PEDIDO\n" + dialogue.Order.Quote;
        }
    }

    private void AdvanceDialogue()
    {
        if (leaving || !isActiveAndEnabled) return;
        if (finished)
        {
            Restart();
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
        speakerText.text = "Resultado de la visita";
        dialogueText.text = $"{status} · Satisfacción: {result.TotalPercent:0.#}%\n{BoutiqueStock.Receipt}";
        nextButtonText.text = "Repetir visita";
        finished = true;
        reply = null;
        session.ClearVisit();
    }
}
