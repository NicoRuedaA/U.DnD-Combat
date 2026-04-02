using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Gestiona los botones de acción (Move / Attack) de la UI.
/// Se conecta al UnitManager para indicar qué acción ha elegido el jugador
/// antes de que seleccione el objetivo o destino.
/// 
/// Setup en Unity:
///   1. Crea un GameObject vacío llamado "CanvasManager" en la escena.
///   2. Adjunta este script.
///   3. En el Inspector arrastra los botones moveButton y attackButton.
///   4. Asegúrate de que el Canvas con los botones está en la escena.
/// </summary>
public class CanvasManager : MonoBehaviour
{
    // ── Singleton ────────────────────────────────────────────────────────────
    private static CanvasManager _instance;
    public static CanvasManager instance
    {
        get
        {
            if (_instance == null)
                Debug.LogError("CanvasManager instance is Null! Asegúrate de que hay un GameObject con este script en la escena.");
            return _instance;
        }
    }

    // ── Inspector refs ────────────────────────────────────────────────────────
    [Header("Botones de acción")]
    [SerializeField] private Button moveButton;
    [SerializeField] private Button attackButton;

    // ── Estado interno ────────────────────────────────────────────────────────
    private bool _buttonsEnabled = false;

    // ── Unity lifecycle ───────────────────────────────────────────────────────
    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else if (_instance != this)
        {
            Debug.LogWarning("Hay más de una instancia de CanvasManager en la escena. Destruyendo la duplicada.");
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Conectar los botones a los métodos correspondientes
        if (moveButton != null)
            moveButton.onClick.AddListener(OnMoveButtonClicked);
        else
            Debug.LogWarning("CanvasManager: moveButton no está asignado en el Inspector.");

        if (attackButton != null)
            attackButton.onClick.AddListener(OnAttackButtonClicked);
        else
            Debug.LogWarning("CanvasManager: attackButton no está asignado en el Inspector.");

        // Empezar con los botones ocultos/desactivados
        DesableButtons();
    }

    // ── API pública (llamada desde CombatManager / UnitManager) ───────────────

    /// <summary>Muestra y activa los botones de acción.</summary>
    public void EnableButtons()
    {
        _buttonsEnabled = true;
        SetButtonsActive(true);
    }

    /// <summary>Oculta y desactiva los botones de acción.</summary>
    public void DesableButtons()   // nombre mantenido igual al original (typo incluido)
    {
        _buttonsEnabled = false;
        SetButtonsActive(false);
    }

    /// <summary>Devuelve true si los botones están visibles/activos.</summary>
    public bool ButtonsAreEnabled() => _buttonsEnabled;

    // ── Callbacks de los botones ──────────────────────────────────────────────

    private void OnMoveButtonClicked()
    {
        Debug.Log(">>> Accion elegida: MOVER");
        UnitManager.instance.SetActionMode(ActionMode.Move);
        DesableButtons();
    }

    private void OnAttackButtonClicked()
    {
        Debug.Log(">>> Accion elegida: ATACAR");
        UnitManager.instance.SetActionMode(ActionMode.Attack);
        DesableButtons();
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private void SetButtonsActive(bool active)
    {
        if (moveButton != null)   moveButton.gameObject.SetActive(active);
        if (attackButton != null) attackButton.gameObject.SetActive(active);
    }
}

/// <summary>
/// Modo de acción que el jugador ha elegido para su unidad seleccionada.
/// </summary>
public enum ActionMode
{
    None,
    Move,
    Attack
}
