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
        if (session.Result != null)
        {
            Restart();
            return;
        }
        if (index + 1 < dialogue.Lines.Length)
        {
            index++;
            ShowLine();
            return;
        }
        leaving = session.BeginVisit(dialogue);
        nextButton.interactable = !leaving;
    }

    private void ShowReturn()
    {
        if (orderNote != null) orderNote.gameObject.SetActive(false);
        customerView.ShowOutfit(session.SelectedClothes);
        speakerText.text = "Resultado de la visita";
        dialogueText.text = $"{dialogue.Order.Customer.DisplayName} · " +
            $"Satisfacción: {session.Result.TotalPercent:0.#}%";
        foreach (ClothingData item in session.SelectedClothes)
            Debug.Log("Prenda conservada: " + item.DisplayName);
        nextButtonText.text = "Repetir visita";
    }
}
