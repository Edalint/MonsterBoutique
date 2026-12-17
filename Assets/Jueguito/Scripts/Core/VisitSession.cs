using UnityEngine;
using UnityEngine.SceneManagement;

public class VisitSession : MonoBehaviour
{
    public static VisitSession Instance { get; private set; }
    public const string Novel = "VisualNovel_Scene";
    public const string Wardrobe = "DressUp_Test";

    public int Position { get; private set; }

    public bool Advance()
    {
        if (Result == null) return false;
        Position++;
        ClearVisit();
        return true;
    }

    public bool ReturnToMenu()
    {
        if (!Application.CanStreamedLevelBeLoaded("Menu"))
        {
            Debug.LogError("Activa Menu en Build Profiles > Scene List.");
            return false;
        }
        ClearVisit();
        Position = 0;
        BoutiqueStock.ResetSession();
        Instance = null;
        Destroy(gameObject);
        SceneManager.LoadScene("Menu", LoadSceneMode.Single);
        return true;
    }

    public DialogueData Dialogue { get; private set; }
    public OrderData CurrentOrder => Dialogue != null ? Dialogue.Order : null;
    public OrderResult Result { get; private set; }
    public ClothingData[] SelectedClothes { get; private set; }
    public bool IsInProgress => CurrentOrder != null && Result == null;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public bool BeginVisit(DialogueData conversation)
    {
        if (conversation == null || conversation.Order == null ||
            conversation.Order.Customer == null ||
            conversation.Order.RequiredCategories == null ||
            conversation.Order.RequiredCategories.Length == 0 ||
            !Application.CanStreamedLevelBeLoaded(Wardrobe) ||
            !Application.CanStreamedLevelBeLoaded(Novel))
        {
            Debug.LogError("Revisa el pedido y las dos escenas de Scene List.");
            return false;
        }
        ClearVisit();
        Dialogue = conversation;
        SceneManager.LoadScene(Wardrobe);
        return true;
    }

    public void CompleteVisit(OrderResult result, ClothingData[] clothes)
    {
        if (!IsInProgress || result == null || clothes == null) return;
        Result = result;
        SelectedClothes = clothes;
        SceneManager.LoadScene(Novel);
    }

    public void ClearVisit()
    {
        Dialogue = null;
        Result = null;
        SelectedClothes = null;
    }
}
