using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class UISelectionHighlight : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    public Color highlightColor = new Color(1f, 0.6f, 0f, 1f);
    public float selectedScale = 1.05f;

    private TMP_Text label;
    private Color labelOriginalColor;
    private Outline outline;
    private Vector3 originalScale;
    private bool initialized;

    private void Init()
    {
        if (initialized) return;
        initialized = true;

        originalScale = transform.localScale;
        label = GetComponentInChildren<TMP_Text>(true);
        if (label != null) labelOriginalColor = label.color;

        // Il contorno va su un Graphic (Image/Text) dell'elemento, spento finché non è selezionato
        Selectable selectable = GetComponent<Selectable>();
        Graphic graphic = selectable != null && selectable.targetGraphic != null
            ? selectable.targetGraphic
            : GetComponent<Graphic>();
        if (graphic != null)
        {
            outline = graphic.GetComponent<Outline>();
            if (outline == null) outline = graphic.gameObject.AddComponent<Outline>();
            outline.effectColor = highlightColor;
            outline.effectDistance = new Vector2(3f, -3f);
            outline.enabled = false;
        }
    }

    public void OnSelect(BaseEventData eventData)
    {
        Init();
        transform.localScale = originalScale * selectedScale;
        if (label != null && !keepLabelColor) label.color = highlightColor;
        if (outline != null) outline.enabled = true;
    }

    public void OnDeselect(BaseEventData eventData)
    {
        Init();
        Restore();
    }

    // Se il pannello si chiude mentre l'elemento è selezionato, si torna all'aspetto normale
    private void OnDisable()
    {
        if (initialized) Restore();
    }

    private void Restore()
    {
        transform.localScale = originalScale;
        if (label != null && !keepLabelColor) label.color = labelOriginalColor;
        if (outline != null) outline.enabled = false;
    }

    // Usato per i tab: il colore del testo lo decide il MenuManager (tab attivo), non l'evidenziazione
    [HideInInspector] public bool keepLabelColor;
}
