using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class GameStartSequence : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] InputActionProperty startInputAction;

    [Header("Countdown")]
    [SerializeField] Canvas startCanvas;
    [SerializeField] TMP_Text countdownText;
    [SerializeField] float countdownDuration = 3f;
    [SerializeField] bool waitForInput = true;

    [Header("Pulse Effect")]
    [SerializeField] float peakScale = 1.5f;
    [SerializeField] float pulseDuration = 0.35f;
    [SerializeField] float goScaleMultiplier = 1.3f;

    [Header("Events")]
    public UnityEvent OnCountdownFinished;

    private bool sequenceStarted = false;
    private Vector3 originalScale;

    private void Awake()
    {
        originalScale = countdownText.rectTransform.localScale;
    }

    private void OnEnable()
    {
        startInputAction.action.performed += OnStartInput;
        startInputAction.action.Enable();
    }

    private void OnDisable()
    {
        startInputAction.action.performed -= OnStartInput;
        startInputAction.action.Disable();

        StopAllCoroutines();

        if (countdownText != null)
            countdownText.rectTransform.localScale = originalScale;
    }

    private void Start()
    {
        if (!waitForInput)
        {
            BeginSequence();
        }
        else
        {
            countdownText.text = "Press A/SPACE to Start";
        }
    }

    private void OnStartInput(InputAction.CallbackContext context)
    {
        BeginSequence();
    }

    public void BeginSequence()
    {
        if (sequenceStarted)
            return;

        sequenceStarted = true;
        StartCoroutine(Countdown());
    }

    private IEnumerator Countdown()
    {
        int countdown = Mathf.CeilToInt(countdownDuration);

        for (int i = countdown; i > 0; i--)
        {
            countdownText.text = i.ToString();

            yield return StartCoroutine(PulseText(peakScale));

            yield return new WaitForSeconds(
                Mathf.Max(0f, 1f - pulseDuration)
            );
        }

        countdownText.text = "GO!";

        yield return StartCoroutine(PulseText(
            peakScale * goScaleMultiplier
        ));

        OnCountdownFinished?.Invoke();
        startCanvas.enabled = false;
        this.enabled = false;
    }

    private IEnumerator PulseText(float scaleMultiplier)
    {
        float elapsed = 0f;
        float halfDuration = pulseDuration / 2f;

        Vector3 startScale = originalScale;
        Vector3 targetScale = originalScale * scaleMultiplier;

        // Grow
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / halfDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            countdownText.rectTransform.localScale =
                Vector3.Lerp(startScale, targetScale, t);

            yield return null;
        }

        elapsed = 0f;

        // Shrink back to original size
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / halfDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            countdownText.rectTransform.localScale =
                Vector3.Lerp(targetScale, startScale, t);

            yield return null;
        }

        countdownText.rectTransform.localScale = originalScale;
    }
}