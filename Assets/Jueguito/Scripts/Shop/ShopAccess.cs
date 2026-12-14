using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

[RequireComponent(typeof(BoutiqueStock))]
[DisallowMultipleComponent]
public class ShopAccess : MonoBehaviour
{
    public const string Shop = "Shop_Scene";
    [SerializeField] private Canvas wardrobeCanvas;
    [SerializeField] private DressUpCameraController cameraControls;
    [SerializeField] private CharacterRotation rotationControls;
    private static ShopAccess owner;
    private bool ready, cameraWasOn, rotationWasOn;
    public static bool Busy => owner != null;
    public static bool Allows(BoutiqueStock stock) =>
        Busy && owner.ready && owner.GetComponent<BoutiqueStock>() == stock &&
        owner.gameObject.scene.name == VisitSession.Wardrobe;

    public void OpenShop()
    {
        if (Busy || gameObject.scene.name != VisitSession.Wardrobe ||
            SceneManager.GetActiveScene() != gameObject.scene ||
            (VisitSession.Instance != null && VisitSession.Instance.Result != null)) return;

        if (!wardrobeCanvas || !cameraControls || !rotationControls ||
            wardrobeCanvas.transform == transform || transform.IsChildOf(wardrobeCanvas.transform) ||
            !Application.CanStreamedLevelBeLoaded(Shop) || SceneManager.GetSceneByName(Shop).isLoaded)
        {
            Debug.LogError("Comprueba ShopAccess, el Canvas y Shop_Scene en Scene List.", this);
            return;
        }
        owner = this;
        cameraWasOn = cameraControls.enabled;
        rotationWasOn = rotationControls.enabled;
        cameraControls.enabled = rotationControls.enabled = false;
        wardrobeCanvas.gameObject.SetActive(false);
        StartCoroutine(Enter());
    }

    private IEnumerator Enter()
    {
        AsyncOperation load = SceneManager.LoadSceneAsync(Shop, LoadSceneMode.Additive);
        if (load == null) { Restore(); yield break; }
        yield return load;
        Scene scene = SceneManager.GetSceneByName(Shop);
        if (scene.isLoaded)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                ShopPanel panel = root.GetComponentInChildren<ShopPanel>();
                if (panel != null && panel.isActiveAndEnabled &&
                    panel.Bind(this, GetComponent<BoutiqueStock>()))
                {
                    ready = true;
                    yield break;
                }
            }
            yield return SceneManager.UnloadSceneAsync(scene);
        }
        Debug.LogError("No se pudo iniciar ShopPanel. Comprueba sus referencias.");
        Restore();
    }

    public void CloseShop()
    {
        if (!ready || owner != this) return;
        ready = false;
        StartCoroutine(Leave());
    }

    private IEnumerator Leave()
    {
        yield return SceneManager.UnloadSceneAsync(Shop);
        Restore();
    }

    private void Restore()
    {
        wardrobeCanvas.gameObject.SetActive(true);
        cameraControls.enabled = cameraWasOn;
        rotationControls.enabled = rotationWasOn;
        owner = null;
    }

    private void OnDestroy()
    {
        if (owner == this) owner = null;
    }
}
