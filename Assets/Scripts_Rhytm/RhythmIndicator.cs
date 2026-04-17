using UnityEngine;
using UnityEngine.UI;

public class RhythmIndicator : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] private Image indicatorImage;
    
    [Header("Colors")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color beatColor = Color.green;

    private RhythmConductor conductor;
    private float beatInterval;
    private float flashDuration = 0.1f;

    private void Start()
    {
        conductor = FindObjectOfType<RhythmConductor>();
        if (conductor != null)
        {
            beatInterval = conductor.BeatInterval;
            conductor.OnBeat += OnBeatHandler;
        }

        if (indicatorImage == null)
            indicatorImage = GetComponent<Image>();
    }

    private void OnDestroy()
    {
        if (conductor != null)
            conductor.OnBeat -= OnBeatHandler;
    }

    private void OnBeatHandler()
    {
        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    private System.Collections.IEnumerator FlashRoutine()
    {
        indicatorImage.color = beatColor;
        yield return new WaitForSeconds(flashDuration);
        indicatorImage.color = normalColor;
    }
}