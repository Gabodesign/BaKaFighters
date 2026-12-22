using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;                  
public class MenuManager : MonoBehaviour
{
    [HideInInspector]
    public enum MenuState { Main, SaveLoad, NewGamePopup, LoadGamePopup, DeleteSavePopup, Options, Quit }
    public enum MainMenuSlotMode { NewGame, LoadGame }
    private MainMenuSlotMode currentSlotMode;

    [System.Serializable]
    public class StateFirstSelected
    {
        public MenuState state;
        public GameObject firstSelected;
    }

    [Header("Navigazione UI")]
    [SerializeField] private List<StateFirstSelected> firstSelectedPerState;
    [SerializeField] private EventSystem eventSystem;

    [Header("Schermate Principali")]
    [SerializeField] private GameObject panelMainMenu;
    [SerializeField] private GameObject startScreenPanel;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject newGameButton;
    [SerializeField] private GameObject loadGameButton;

    [Header("Pannelli Secondari")]
    [SerializeField] private GameObject newGamePopup;
    [SerializeField] private GameObject confirmNewGamePopup;
    [SerializeField] private GameObject overwriteNewGamePopup;
    [SerializeField] private GameObject saveLoadPanel;
    [SerializeField] private GameObject loadGamePopup;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject quitPanel;

    [Header("Sotto-Pannelli Opzioni (Area 70%)")]
    [SerializeField] private Toggle toggleAudio;
    [SerializeField] private Toggle toggleVideo;
    [SerializeField] private Toggle toggleComands;
    [SerializeField] private Toggle toggleResults;
    [SerializeField] private GameObject audioSettingsPanel;
    [SerializeField] private GameObject videoSettingsPanel;
    [SerializeField] private GameObject comandsSettingsPanel;
    [SerializeField] private GameObject resultsSettingsPanel;
    [SerializeField] private Button backSettingsPanel;
    private Color selectColor = new Color(1f, 0.6f, 0f, 1f);

    [Header("titoloSottopannello SaveLoad")]
    [SerializeField] private TextMeshProUGUI titlepage;

    [Header("titoli popup conferma NEW/LOAD game")]
    [SerializeField] private TextMeshProUGUI textNewGamePopUp;
    [SerializeField] private TextMeshProUGUI textLoadGamePopUp;

    [Header("Delete Slot")]
    [SerializeField] private GameObject deleteSlotPopup;
    [SerializeField] private TextMeshProUGUI textDeleteSlotPopUp;
    [SerializeField] private Button confirmDeleteSlotButton;

    private int slotToDeleteIndex = -1; // Memorizza quale slot (0, 1 o 2) è stato selezionato per l'eliminazione

    [Header("Fade")]
    public Image fadeImage;                        
    public float fadeDuration = 0.3f;

    [Header("Save Slots Panel")]
    [SerializeField] private SaveSlotsPanel saveSlotsPanel;

    [Header("Scena di gioco")]
    private int selectedSlotIndex = -1; // Memorizza quale slot (0, 1 o 2) è stato cliccato
    private bool isGameStarted = false;


    private void Start()
    {
        // Setup iniziale della scena per sicurezza
        if (panelMainMenu != null) panelMainMenu.SetActive(true);
        if (startScreenPanel != null) startScreenPanel.SetActive(true);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);

        // Disattiviamo tutti i pannelli secondari
        if (newGamePopup != null) newGamePopup.SetActive(false);
        if (loadGamePopup != null) loadGamePopup.SetActive(false);
        if (saveLoadPanel != null) saveLoadPanel.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(false);
        if (quitPanel != null) quitPanel.SetActive(false);

        SetupOptionsPanel();

        if (fadeImage != null)
        {
            Color colore = fadeImage.color;
            colore.a = 0f;
            fadeImage.color = colore;

            fadeImage.raycastTarget = false;
            fadeImage.gameObject.SetActive(true);
        }
    }



    private void Update()
    {
        // Se il gioco non è ancora "iniziato" e il giocatore preme un tasto qualsiasi
        if (!isGameStarted && Input.anyKeyDown)
        {
            OpenMainMenu();
        }

        KeepOptionsFocus();
    }

    // ---------------- PANNELLO OPZIONI: focus ed evidenziazione ----------------

    private GameObject lastOptionsSelected;

    // Prepara il pannello Opzioni: evidenzia la voce selezionata e collega i tab ai sotto-pannelli
    private void SetupOptionsPanel()
    {
        if (optionsPanel == null) return;

        // Ogni voce navigabile (tab, slider, toggle, pulsanti) mostra quando è selezionata
        foreach (Selectable selectable in optionsPanel.GetComponentsInChildren<Selectable>(true))
        {
            UISelectionHighlight highlight = selectable.GetComponent<UISelectionHighlight>();
            if (highlight == null) highlight = selectable.gameObject.AddComponent<UISelectionHighlight>();
            highlight.highlightColor = selectColor;
        }

        // I tab non cambiano il colore del testo quando selezionati: quel colore indica il tab attivo
        Toggle[] tabs = { toggleAudio, toggleVideo, toggleComands, toggleResults };
        foreach (Toggle tab in tabs)
        {
            if (tab == null) continue;
            UISelectionHighlight tabHighlight = tab.GetComponent<UISelectionHighlight>();
            if (tabHighlight != null) tabHighlight.keepLabelColor = true;
            tab.onValueChanged.AddListener(_ => RefreshOptionsTabs());
        }
    }

    // Mostra solo il sotto-pannello del tab attivo e colora il testo del tab attivo
    private void RefreshOptionsTabs()
    {
        SetTab(toggleAudio, audioSettingsPanel);
        SetTab(toggleVideo, videoSettingsPanel);
        SetTab(toggleComands, comandsSettingsPanel);
        SetTab(toggleResults, resultsSettingsPanel);
    }

    private void SetTab(Toggle tab, GameObject subPanel)
    {
        if (tab == null) return;
        if (subPanel != null) subPanel.SetActive(tab.isOn);

        TMP_Text label = tab.GetComponentInChildren<TMP_Text>(true);
        if (label != null) label.color = tab.isOn ? selectColor : Color.white;
    }

    // Pannello/popup attualmente aperto tra quelli con voci navigabili (i popup prima, hanno la precedenza)
    private GameObject GetActiveMenuPanel()
    {
        GameObject[] panels =
        {
            confirmNewGamePopup, overwriteNewGamePopup, newGamePopup, loadGamePopup, deleteSlotPopup,
            optionsPanel, quitPanel, saveLoadPanel, mainMenuPanel
        };
        foreach (GameObject panel in panels)
            if (panel != null && panel.activeInHierarchy) return panel;
        return null;
    }

    // Evidenzia la voce selezionata in ogni menu e, se il focus si perde (click nel vuoto,
    // voce disattivata), lo riporta sull'ultima voce usata del pannello aperto
    private void KeepOptionsFocus()
    {
        if (!isGameStarted) return;

        EventSystem es = EventSystem.current;
        GameObject panel = GetActiveMenuPanel();
        if (es == null || panel == null) return;

        GameObject current = es.currentSelectedGameObject;
        if (current != null && current.activeInHierarchy && current.transform.IsChildOf(panel.transform))
        {
            lastOptionsSelected = current;

            // Voci create a runtime (es. gli slot) o senza evidenziazione: la aggiungiamo al volo
            if (current.GetComponent<UISelectionHighlight>() == null && current.GetComponent<Selectable>() != null)
            {
                UISelectionHighlight h = current.AddComponent<UISelectionHighlight>();
                h.highlightColor = selectColor;
                h.OnSelect(null);
            }
            return;
        }

        // Focus perso o finito fuori dal pannello aperto: si torna all'ultima voce di QUESTO pannello
        GameObject target = null;
        if (lastOptionsSelected != null && lastOptionsSelected.activeInHierarchy
            && lastOptionsSelected.transform.IsChildOf(panel.transform))
            target = lastOptionsSelected;
        else if (panel == optionsPanel && toggleAudio != null)
            target = toggleAudio.gameObject;
        else
        {
            Selectable first = panel.GetComponentInChildren<Selectable>(false);
            if (first != null) target = first.gameObject;
        }

        if (target != null) es.SetSelectedGameObject(target);
    }

    private void OnEnable()
    {
        Debug.Log($"MenuManager OnEnable - InputManager.Instance: {(InputManager.Instance != null ? "OK" : "NULL")}");
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnCanceled += CloseSaveLoad;

            InputManager.Instance.OnDeleteSave += HandleDeleteSaveInput;

        }
    }


    private void OnDisable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnCanceled -= CloseSaveLoad;
            InputManager.Instance.OnDeleteSave -= HandleDeleteSaveInput;
        }
    }

    // Passaggio dalla Start Screen al Menu Principale
    private void OpenMainMenu()
    {
        isGameStarted = true;
        startScreenPanel.SetActive(false);
        mainMenuPanel.SetActive(true);

        UpdateLoadButtonVisibility(); // Aggiorna la visibilità del pulsante LoadGame
        StartCoroutine(SelectNextFrame(newGameButton.gameObject));
    }

    //funzione per aggiornare la visibilità del pulsante LoadGame in base alla presenza di salvataggi
    public void UpdateLoadButtonVisibility()
    {
        if (loadGameButton != null && GameManager.Instance != null)
        {
            // Se HasAnySaveFile() è false, SetActive riceve false e NASCONDE il pulsante
            loadGameButton.SetActive(GameManager.Instance.HasAnySaveFile());
        }
    }

    // Collega questo al pulsante "NUOVA PARTITA" del Menu Principale
    public void OpenForNewGame()
    {
        currentSlotMode = MainMenuSlotMode.NewGame;
        if (titlepage != null) titlepage.text = "NUOVA PARTITA - SELEZIONA SLOT";
        if (saveSlotsPanel != null) saveSlotsPanel.Populate(currentSlotMode, OnSelectSlot);
        OpenSaveLoad();
    }

    // Collega questo al pulsante "CARICA PARTITA" del Menu Principale
    public void OpenForLoadGame()
    {
        currentSlotMode = MainMenuSlotMode.LoadGame;
        if (titlepage != null) titlepage.text = "SELEZIONA PARTITA DA CARICARE";
        if (saveSlotsPanel != null) saveSlotsPanel.Populate(currentSlotMode, OnSelectSlot);
        OpenSaveLoad();
    }


    // --- METODI PER I 3 SLOT ---

    // Collega questo metodo agli OnClick dei 3 Slot nell'Hierarchy (passando 0, 1 o 2)
    public void OnSelectSlot(int slotIndex)
    {

        Debug.Log($"Modalità: {currentSlotMode}");

        selectedSlotIndex = slotIndex;
        bool hasData = GameManager.Instance.saveSlots[slotIndex] != null;

        if (currentSlotMode == MainMenuSlotMode.NewGame)
        {
            if (hasData)
            {
                // Slot occupato: Chiediamo conferma per sovrascrivere
                if (textNewGamePopUp != null) textNewGamePopUp.text = $"Lo Slot {slotIndex + 1} contiene già una partita.\nVuoi sovrascriverla?";
                OpenNewGamePopup();
                if (confirmNewGamePopup != null) confirmNewGamePopup.SetActive(false);
                if (overwriteNewGamePopup != null) overwriteNewGamePopup.SetActive(true);
                SelectFirstButton(overwriteNewGamePopup.gameObject);
            }
            else
            {
                // Slot vuoto: Iniziamo subito la Nuova Partita
                if (textNewGamePopUp != null) textNewGamePopUp.text = $"Lo Slot {slotIndex + 1} vuoto.\nVuoi iniziare una nuova partita?";
                OpenNewGamePopup();
                if (confirmNewGamePopup != null) confirmNewGamePopup.SetActive(true);
                if (overwriteNewGamePopup != null) overwriteNewGamePopup.SetActive(false);
                SelectFirstButton(confirmNewGamePopup.gameObject);
            }
        }
        else if (currentSlotMode == MainMenuSlotMode.LoadGame)
        {
            if (hasData)
            {
                if (textLoadGamePopUp != null) textLoadGamePopUp.text = $"Vuoi caricare la partita dello Slot {slotIndex + 1}?";
                OpenLoadGamePopup();
            }
        }
    }

    // Metodo Collegato al tasto "SÌ" del PopUp di Caricamento/Conferma
    public void ConfirmLoadGame()
    {
        if (selectedSlotIndex >= 0)
        {

            if (currentSlotMode == MainMenuSlotMode.NewGame)
            {
                // StartNewGame sovrascrive lo slot, anche se era occupato
                StartNewGameOnSelectedSlot();
            }
            else if (currentSlotMode == MainMenuSlotMode.LoadGame)
            {
                // Carichiamo i dati dello slot selezionato
                GameManager.Instance.LoadGame(selectedSlotIndex);
            }
        }
    }


    private void HandleDeleteSaveInput()
    {
        // Ha senso solo se siamo nel pannello SaveLoad
        if (!saveLoadPanel.activeSelf) return;


        GameObject selected = EventSystem.current.currentSelectedGameObject;
        if (selected == null) return;

        SaveSlotUI slotUI = selected.GetComponent<SaveSlotUI>();
        if (slotUI == null) return;

        RequestDeleteSlot(slotUI.SlotIndex);
    }

    public void RequestDeleteSlot(int slotIndex)
    {
        bool hasData = GameManager.Instance.saveSlots[slotIndex] != null;
        if (!hasData) return; // niente da cancellare

        slotToDeleteIndex = slotIndex;
        if (textDeleteSlotPopUp != null)
            textDeleteSlotPopUp.text = $"Vuoi eliminare il salvataggio dello Slot {slotIndex + 1}?\nQuesta azione è irreversibile.";

        SetState(MenuState.DeleteSavePopup);
        SelectFirstButton(confirmDeleteSlotButton.gameObject);
    }

    // Collegato al pulsante di conferma del popup: elimina lo slot memorizzato da RequestDeleteSlot
    public void ConfirmDeleteSelectedSlot()
    {
        if (slotToDeleteIndex < 0) return;

        int deletedSlot = slotToDeleteIndex;
        slotToDeleteIndex = -1;
        GameManager.Instance.DeleteGame(deletedSlot);
        UpdateLoadButtonVisibility();

        // Senza più salvataggi la modalità Carica non ha niente da mostrare: si torna al menu principale
        if (currentSlotMode == MainMenuSlotMode.LoadGame && !GameManager.Instance.HasAnySaveFile())
        {
            SetState(MenuState.Main);
            return;
        }

        // La modalità (Nuova/Carica) resta quella in cui eravamo entrati
        if (saveSlotsPanel != null) saveSlotsPanel.Populate(currentSlotMode, OnSelectSlot);
        SetState(MenuState.SaveLoad);
    }

    public void CancelDeleteSlot()
    {
        int slotToReselect = slotToDeleteIndex;
        slotToDeleteIndex = -1;
        SetState(MenuState.SaveLoad);

        // Riseleziona lo slot su cui eri, stesso pattern usato per gli altri popup
        if (saveSlotsPanel != null && slotToReselect >= 0)
        {
            Button slotButton = saveSlotsPanel.GetSlotButton(slotToReselect);
            if (slotButton != null) SelectFirstButton(slotButton.gameObject);
        }
    }


    public void StartNewGameOnSelectedSlot()
    {
        // Il GameManager azzera lo stato della partita, riattiva i comandi e registra lo slot sul livello di gioco
        GameManager.Instance.StartNewGame(selectedSlotIndex);
        StartCoroutine(LoadSceneWithFade(GameManager.FirstLevelScene));
    }



    // Funzioni per aprire e chiudere i pannelli NewGame da aprire quando clicchiamo uno slot
    public void OpenNewGamePopup()
    {
        SetState(MenuState.NewGamePopup);
    }


    public void CloseNewGamePopup()
    {
        SetState(MenuState.SaveLoad);
        currentSlotMode = MainMenuSlotMode.NewGame;
        ReselectCurrentSlot();
    }


    // Funzioni per aprire e chiudere i pannelli SaveLoad
    public void OpenSaveLoad()
    {
        SetState(MenuState.SaveLoad);
    }

    public void CloseSaveLoad()
    {
        SetState(MenuState.Main);
    }

    // Funzioni per aprire e chiudere i pannelli LoadGamePopup qundo clicchiamo uno slot

    public void OpenLoadGamePopup()
    {
        SetState(MenuState.LoadGamePopup);
    }

    public void CloseLoadGamePopup()
    {
        SetState(MenuState.SaveLoad);
        currentSlotMode = MainMenuSlotMode.LoadGame;
        ReselectCurrentSlot();
    }


    private void ReselectCurrentSlot()
    {
        if (saveSlotsPanel == null || selectedSlotIndex < 0) return;

        Button slotButton = saveSlotsPanel.GetSlotButton(selectedSlotIndex);
        if (slotButton != null)
        {
            SelectFirstButton(slotButton.gameObject);
        }
    }

    public void OpenOptions()
    {
        SetState(MenuState.Options);

        // Si parte sempre dal tab Audio
        toggleAudio.isOn = true;
        toggleVideo.isOn = false;
        toggleComands.isOn = false;
        toggleResults.isOn = false;
        RefreshOptionsTabs();

        // Il focus va sul tab Audio (un solo punto lo decide, così nessun altro lo ruba)
        lastOptionsSelected = toggleAudio.gameObject;
        SelectFirstButton(toggleAudio.gameObject);
    }

    public void OpenQuit()
    {
        SetState(MenuState.Quit);
    }
    public void CloseQuit()
    {
        SetState(MenuState.Main);
    }
    public void QuitGame()
    {
        Debug.Log("Chiusura del gioco in corso...");
        Application.Quit();
    }



    public void SetState(MenuState state)
    {
        panelMainMenu.SetActive(state == MenuState.Main);
        saveLoadPanel.SetActive(state == MenuState.SaveLoad);
        newGamePopup.SetActive(state == MenuState.NewGamePopup);
        loadGamePopup.SetActive(state == MenuState.LoadGamePopup);
        deleteSlotPopup.SetActive(state == MenuState.DeleteSavePopup);
        optionsPanel.SetActive(state == MenuState.Options);
        quitPanel.SetActive(state == MenuState.Quit);

        SelectFirstButtonForState(state);
    }

    private void SelectFirstButtonForState(MenuState state)
    {
        // Il focus delle Opzioni lo gestisce OpenOptions (tab Audio)
        if (state == MenuState.Options) return;

        var entry = firstSelectedPerState.Find(e => e.state == state);
        if (entry != null && entry.firstSelected != null)
        {
            StartCoroutine(SelectNextFrame(entry.firstSelected));
        }
    }

    public void SelectFirstButton(GameObject target)
    {
        Debug.Log($"SelectFirstButton chiamato con target: {target?.name}");
        if (target == null) return;
        StartCoroutine(SelectNextFrame(target));
    }

    public void OnLevelScene()
    {
        StartCoroutine(LoadSceneWithFade(GameManager.FirstLevelScene));
    }

    private IEnumerator LoadSceneWithFade(string sceneName)
    {

        if (fadeImage == null)
        {
            // Se per qualche motivo non abbiamo un fadeImage, carichiamo direttamente.
            SceneManager.LoadScene(sceneName);
            yield break;
        }

        fadeImage.raycastTarget = true;         // Blocchiamo input durante il fade.

        Color c = fadeImage.color;
        for (float t = 0f; t < fadeDuration; t += Time.unscaledDeltaTime)
        {
            float alpha = t / fadeDuration;     // 0 -> 1
            c.a = alpha;
            fadeImage.color = c;
            yield return null;
        }

        c.a = 1f;           // Assicuriamo che sia completamente nero.
        fadeImage.color = c;

        // Carichiamo la scena (es. "Loading").
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator SelectNextFrame(GameObject target)
    {
        yield return null;
        if (target == null) yield break; // il target è stato distrutto nel frattempo, esci senza errori

        if (eventSystem == null) eventSystem = EventSystem.current;
        eventSystem.SetSelectedGameObject(null);
        eventSystem.SetSelectedGameObject(target);
    }
}
