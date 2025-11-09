using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Control simple del menú de pausa.
public class PauseMenuController : MonoBehaviour
{
    public GameObject pausePanel; // Panel entero que contiene la UI
    public CanvasGroup pauseCanvasGroup; // CanvasGroup para hacer fade
    public float fadeDuration = 0.25f;
    public KeyCode toggleKey = KeyCode.Escape;

    // Modal de advertencia cuando hay cambios sin aplicar
    public GameObject closeWarningPanel;
    public Button warningYesButton;
    public Button warningNoButton;
    public SettingsManager settingsManager;

    private bool isPaused = false;
    private bool hasUnappliedChanges = false;

    void Start()
    {
        // Empieza sin mostrar paneles
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
        else
        {
            Debug.Log("PauseMenuController: pausePanel no asignado en el inspector");
        }

        if (pauseCanvasGroup != null)
        {
            // Asegurar que está en alpha 0 y no interactuable al inicio
            pauseCanvasGroup.alpha = 0f;
            pauseCanvasGroup.interactable = false;
            pauseCanvasGroup.blocksRaycasts = false;
        }
        else
        {
            Debug.Log("PauseMenuController: pauseCanvasGroup no asignado");
        }

        if (closeWarningPanel != null)
        {
            closeWarningPanel.SetActive(false);
        }

        // Añadir listeners de los botones del modal con checks redundantes
        if (warningYesButton != null)
        {
            warningYesButton.onClick.AddListener(ConfirmCloseAnyway);
        }
        else
        {
            Debug.Log("PauseMenuController: warningYesButton no asignado");
        }

        if (warningNoButton != null)
        {
            warningNoButton.onClick.AddListener(CancelCloseWarning);
        }
        else
        {
            Debug.Log("PauseMenuController: warningNoButton no asignado");
        }
    }

    void Update()
    {
        // Toggle con la tecla configurada
        if (Input.GetKeyDown(toggleKey))
        {
            if (!isPaused)
            {
                OpenPause();
            }
            else
            {
                ClosePause();
            }
        }
    }

    // Abre el menú: muestra panel, hace fade in y pausa el tiempo
    public void OpenPause()
    {
        isPaused = true;

        if (pausePanel != null) pausePanel.SetActive(true);

        // Si no hay CanvasGroup no hacer fade pero dejar el panel activo
        if (pauseCanvasGroup != null)
        {
            StopAllCoroutines(); // parar fades previos si los hubiera
            StartCoroutine(FadeCanvas(0f, 1f, fadeDuration));
        }

        // Poner timeScale a 0 para pausar la simulación
        Time.timeScale = 0f;
    }

    // Intenta cerrar el menú, pero si hay cambios no aplicados muestra modal
    public void ClosePause()
    {
        if (hasUnappliedChanges)
        {
            if (closeWarningPanel != null)
            {
                closeWarningPanel.SetActive(true);
            }
            else
            {
                // Si no hay modal, descartamos cambios y cerramos
                hasUnappliedChanges = false;
                StartCoroutine(CloseRoutine());
            }
            return;
        }
        StartCoroutine(CloseRoutine());
    }

    IEnumerator CloseRoutine()
    {
        if (pauseCanvasGroup != null)
        {
            yield return StartCoroutine(FadeCanvas(pauseCanvasGroup.alpha, 0f, fadeDuration));
        }
        else
        {
            // si no hay canvasGroup, esperar un frame para que el usuario vea algo
            yield return null;
        }

        if (pausePanel != null) pausePanel.SetActive(false);

        // Reanudar tiempo
        Time.timeScale = 1f;
        isPaused = false;
    }

    IEnumerator FadeCanvas(float from, float to, float duration)
    {
        if (pauseCanvasGroup == null)
            yield break;

        float t = 0f;
        pauseCanvasGroup.alpha = from;
        // durante fade queremos que el UI reciba input (al abrir)
        pauseCanvasGroup.interactable = true;
        pauseCanvasGroup.blocksRaycasts = true;

        while (t < duration)
        {
            // usar unscaledDeltaTime para que funcione con Time.timeScale = 0
            t += Time.unscaledDeltaTime;
            float a = Mathf.Lerp(from, to, t / duration);
            pauseCanvasGroup.alpha = a;
            yield return null;
        }

        pauseCanvasGroup.alpha = to;

        // si estamos ocultando, desactivamos interacciones
        if (to == 0f)
        {
            pauseCanvasGroup.interactable = false;
            pauseCanvasGroup.blocksRaycasts = false;
        }

        yield break;
    }

    // Botón "Yes" del modal: descartamos cambios y cerramos
    public void ConfirmCloseAnyway()
    {
        // Si tenemos SettingsManager, pedimos que restaure los valores aplicados
        if (settingsManager != null)
        {
            settingsManager.RestoreAppliedValues();
        }

        if (closeWarningPanel != null)
        {
            closeWarningPanel.SetActive(false);
        }

        hasUnappliedChanges = false;
        StartCoroutine(CloseRoutine());
    }

    // Botón "No" del modal: simplemente cerramos modal y volvemos al menú
    public void CancelCloseWarning()
    {
        if (closeWarningPanel != null)
        {
            closeWarningPanel.SetActive(false);
        }
    }

    // Método público que le dice a este controlador si hay cambios sin aplicar
    public void SetHasUnappliedChanges(bool v)
    {
        hasUnappliedChanges = v;
    }
}