using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Maneja sliders, dropdown, toggle, Apply, PlayerPrefs.
public class SettingsManager : MonoBehaviour
{
    // UI references
    public Slider musicSlider;
    public Slider sfxSlider;
    public Dropdown resolutionDropdown;
    public Toggle fullscreenToggle;
    public Button applyButton;
    public Button defaultButton;
    public Button closeButton;

    // Audio
    public AudioSource musicSource;
    public AudioSource sfxSource;

    // Valores aplicados (guardados)
    private float appliedMusicVolume = 1f;
    private float appliedSfxVolume = 1f;
    private Resolution appliedResolution;
    private bool appliedFullscreen = true;

    // Valores temporales que cambian antes de Apply
    private float tempMusicVolume;
    private float tempSfxVolume;
    private Resolution tempResolution;
    private bool tempFullscreen;

    // Lista de resoluciones "filtradas" 
    private List<Resolution> availableResolutions = new List<Resolution>();

    // PlayerPrefs keys
    const string KEY_MUSIC = "musicVolume";
    const string KEY_SFX = "sfxVolume";
    const string KEY_RES_W = "resWidth";
    const string KEY_RES_H = "resHeight";
    const string KEY_FULLSCREEN = "isFullscreen";

    // Referencia al controller de pausa para avisar de cambios
    public PauseMenuController pauseController;

    void Awake()
    {
        if (musicSlider != null)
        {
            musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);
        }

        if (sfxSlider != null)
        {
            sfxSlider.onValueChanged.AddListener(OnSfxSliderChanged);
        }

        if (applyButton != null)
        {
            applyButton.onClick.AddListener(OnApply);
        }

        if (defaultButton != null)
        {
            defaultButton.onClick.AddListener(OnDefault);
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(OnCloseClicked);
        }

        if (fullscreenToggle != null)
        {
            fullscreenToggle.onValueChanged.AddListener(OnFullscreenToggled);
        }
    }

    void Start()
    {
        LoadAvailableResolutions();
        LoadSettingsFromPlayerPrefs();

        tempMusicVolume = appliedMusicVolume;
        tempSfxVolume = appliedSfxVolume;
        tempResolution = appliedResolution;
        tempFullscreen = appliedFullscreen;

        if (musicSlider != null) musicSlider.value = tempMusicVolume;
        if (sfxSlider != null) sfxSlider.value = tempSfxVolume;
        if (fullscreenToggle != null) fullscreenToggle.isOn = tempFullscreen;
        if (resolutionDropdown != null) SetDropdownToResolution(tempResolution);

        // Aplicar al AudioSource solo los valores guardados (aplicados)
        if (musicSource != null) musicSource.volume = appliedMusicVolume;
        if (sfxSource != null) sfxSource.volume = appliedSfxVolume;
    }

    // Rellena availableResolutions filtrando duplicados simples (por width x height)
    void LoadAvailableResolutions()
    {
        Resolution[] all = Screen.resolutions;
        List<string> seen = new List<string>();
        availableResolutions.Clear();

        for (int i = 0; i < all.Length; i++)
        {
            string key = all[i].width + "x" + all[i].height;
            // comprobación manual en lista en lugar de HashSet (versión de novato)
            bool yaEsta = false;
            for (int j = 0; j < seen.Count; j++)
            {
                if (seen[j] == key)
                {
                    yaEsta = true;
                    break;
                }
            }

            if (!yaEsta)
            {
                seen.Add(key);
                availableResolutions.Add(all[i]);
            }
        }

        // poblar dropdown (si está asignado)
        if (resolutionDropdown != null)
        {
            resolutionDropdown.options.Clear();
            for (int i = 0; i < availableResolutions.Count; i++)
            {
                Resolution r = availableResolutions[i];
                resolutionDropdown.options.Add(new Dropdown.OptionData(r.width + " x " + r.height));
            }
            resolutionDropdown.RefreshShownValue();
        }
    }

    // Carga desde PlayerPrefs a los valores "aplicados"
    void LoadSettingsFromPlayerPrefs()
    {
        appliedMusicVolume = PlayerPrefs.GetFloat(KEY_MUSIC, 0.8f);
        appliedSfxVolume = PlayerPrefs.GetFloat(KEY_SFX, 0.8f);

        int w = PlayerPrefs.GetInt(KEY_RES_W, Screen.currentResolution.width);
        int h = PlayerPrefs.GetInt(KEY_RES_H, Screen.currentResolution.height);

        appliedResolution = new Resolution();
        appliedResolution.width = w;
        appliedResolution.height = h;

        int fs = PlayerPrefs.GetInt(KEY_FULLSCREEN, Screen.fullScreen ? 1 : 0);
        appliedFullscreen = (fs == 1);
    }

    
    void SaveSettingsToPlayerPrefs()
    {
        PlayerPrefs.SetFloat(KEY_MUSIC, appliedMusicVolume);
        PlayerPrefs.SetFloat(KEY_SFX, appliedSfxVolume);
        PlayerPrefs.SetInt(KEY_RES_W, appliedResolution.width);
        PlayerPrefs.SetInt(KEY_RES_H, appliedResolution.height);
        PlayerPrefs.SetInt(KEY_FULLSCREEN, appliedFullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }

    // Callbacks de UI
    public void OnMusicSliderChanged(float v)
    {
        tempMusicVolume = v;

        NotifyUnappliedChanges(true);
    }

    public void OnSfxSliderChanged(float v)
    {
        tempSfxVolume = v;

        NotifyUnappliedChanges(true);
    }

    public void OnFullscreenToggled(bool isOn)
    {
        tempFullscreen = isOn;
        NotifyUnappliedChanges(true);
    }

    // Handler para cuando el dropdown cambie (índice)
    public void OnResolutionDropdownChanged(int idx)
    {
        if (idx >= 0 && idx < availableResolutions.Count)
        {
            tempResolution = availableResolutions[idx];
            NotifyUnappliedChanges(true);
        }
    }

    // Marca al PauseMenuController que hay cambios sin aplicar
    void NotifyUnappliedChanges(bool v)
    {
        if (pauseController != null)
        {
            pauseController.SetHasUnappliedChanges(v);
        }
    }

    // Aplicar: pasar temp -> applied, aplicar valores a sistema y guardar
    public void OnApply()
    {
        appliedMusicVolume = tempMusicVolume;
        appliedSfxVolume = tempSfxVolume;
        appliedResolution = tempResolution;
        appliedFullscreen = tempFullscreen;

        // aplicar volúmenes
        if (musicSource != null) musicSource.volume = appliedMusicVolume;
        if (sfxSource != null) sfxSource.volume = appliedSfxVolume;

        // aplicar resolución
        Screen.SetResolution(appliedResolution.width, appliedResolution.height, appliedFullscreen);

        // guardar
        SaveSettingsToPlayerPrefs();

        // ya no hay cambios pendientes
        NotifyUnappliedChanges(false);
    }

    // Botón default: establecer valores por defecto en temporales (no aplicar hasta que clickee Apply)
    public void OnDefault()
    {
        tempMusicVolume = 0.8f;
        tempSfxVolume = 0.8f;
        tempFullscreen = true;
        tempResolution = Screen.currentResolution;

        // actualizar UI con valores temporales
        if (musicSlider != null) musicSlider.value = tempMusicVolume;
        if (sfxSlider != null) sfxSlider.value = tempSfxVolume;
        if (fullscreenToggle != null) fullscreenToggle.isOn = tempFullscreen;
        if (resolutionDropdown != null) SetDropdownToResolution(tempResolution);

        NotifyUnappliedChanges(true);
    }

    // Cerrar: delegar al PauseMenuController (permitirá mostrar modal si hay cambios no aplicados)
    public void OnCloseClicked()
    {
        if (pauseController != null)
        {
            pauseController.ClosePause();
        }
    }

    // Helper: seleccionar opción del dropdown que corresponde a la resolución r
    void SetDropdownToResolution(Resolution r)
    {
        if (resolutionDropdown == null) return;

        int idxToSet = 0;
        for (int i = 0; i < availableResolutions.Count; i++)
        {
            if (availableResolutions[i].width == r.width && availableResolutions[i].height == r.height)
            {
                idxToSet = i;
                break;
            }
        }

        // quitar listeners viejos para evitar que OnValueChanged salte cuando asignamos el value
        resolutionDropdown.onValueChanged.RemoveAllListeners();
        resolutionDropdown.value = idxToSet;
        resolutionDropdown.RefreshShownValue();
        // volver a añadir listener simple
        resolutionDropdown.onValueChanged.AddListener(OnResolutionDropdownChanged);
    }

    public void RestoreAppliedValues()
    {
        // Restaurar sliders y toggle al valor realmente aplicado
        if (musicSlider != null) musicSlider.value = appliedMusicVolume;
        if (sfxSlider != null) sfxSlider.value = appliedSfxVolume;
        if (fullscreenToggle != null) fullscreenToggle.isOn = appliedFullscreen;
        if (resolutionDropdown != null) SetDropdownToResolution(appliedResolution);

        // También restaurar los valores temporales para que no queden viejos
        tempMusicVolume = appliedMusicVolume;
        tempSfxVolume = appliedSfxVolume;
        tempResolution = appliedResolution;
        tempFullscreen = appliedFullscreen;

        // Restaurar el audio real a sus valores guardados
        if (musicSource != null) musicSource.volume = appliedMusicVolume;
        if (sfxSource != null) sfxSource.volume = appliedSfxVolume;
    }
}