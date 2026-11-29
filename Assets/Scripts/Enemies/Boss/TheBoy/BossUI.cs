using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossUI : MonoBehaviour
{
    [Header("Dati UI")]
    [SerializeField] private TMP_Text bossName;
    [SerializeField] private Slider healthBar;
    [SerializeField] private Slider stunBar;
    [SerializeField] private GameObject barsPanel;
    [SerializeField] private GameObject panel;

    [Header("Stunned")]
    [SerializeField] private GameObject stunnedPanel;
    [SerializeField] private float stunnedDuration = 1.5f;

    [Header("Avviso")]
    [SerializeField] private GameObject atttentionPanel;
    [SerializeField] private float blinkInterval = 0.25f;

}
