using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Death screen for When Nature Calls. Replaces the teammate's DeathCanvas script.
//
// Flow when the pigeon dies:
//   1. If this death type has a picture (e.g. water), show it full screen
//   2. After a few seconds, or when the player presses A / Enter, darken it
//   3. Fade in "YOU DIED", the death message, and the Try Again / Main Menu buttons
// Death types with no picture skip straight to step 3.
public class DeathScreen : MonoBehaviour
{
    [Header("Whole death screen (hidden until you die)")]
    [SerializeField] private GameObject root;

    [Header("Full-screen picture")]
    [SerializeField] private Image artImage;
    [SerializeField] private Sprite waterArt;   
    [SerializeField] private Sprite skyArt;
    [SerializeField] private Sprite cityArt;         
    [SerializeField] private Sprite constructionArt; 
    [SerializeField] private Sprite trainArt;        

    [Header("Dark layer that fades in over the picture")]
    [SerializeField] private Image darkOverlay;
    [SerializeField, Range(0f, 1f)] private float darkAmount = 0.75f; // how dark it gets

    [Header("YOU DIED + message + buttons (all under one object with a Canvas Group)")]
    [SerializeField] private CanvasGroup textGroup;
    [SerializeField] private TextMeshProUGUI messageText;

    [Header("Buttons")]
    [SerializeField] private Button tryAgainButton;
    [SerializeField] private Button mainMenuButton;

    [Header("Timing (seconds)")]
    [SerializeField] private float pictureTime = 3f; // how long the picture shows by itself
    [SerializeField] private float fadeTime = 0.5f;  // how long the darken/fade takes


    bool hasDied = false;
    private void Awake()
    {
        // Hook up the buttons in code so nothing needs setting in the OnClick lists
        tryAgainButton.onClick.AddListener(TryAgain);
        mainMenuButton.onClick.AddListener(GoToMainMenu);

        root.SetActive(false); // hidden until the pigeon dies
    }

    private void OnEnable()
    {
        root.SetActive(false);
        hasDied = false;
        GlobalGameEvents.OnDeathCall += HandleDeath;
    }

    private void OnDisable()
    {
        root.SetActive(false);
        GlobalGameEvents.OnDeathCall -= HandleDeath;
    }

    // Called by the game when the pigeon dies, with the type of death
    private void HandleDeath(BoundaryType type)
    {
        if ((!hasDied))
        {
            Debug.Log("being called");
            root.SetActive(true);
            StopAllCoroutines(); // just in case two deaths fire at once
            StartCoroutine(DeathSequence(type));
            hasDied=true;
            GlobalGameEvents.OnDeathCall -= HandleDeath;
        }
       
    }

    private IEnumerator DeathSequence(BoundaryType type)
    {
        // ----- Reset everything to the starting look -----
        root.SetActive(true);
        messageText.text = GetMessage(type);
        SetDark(0f);
        textGroup.alpha = 0f;
        textGroup.interactable = false;   // buttons can't be pressed yet
        textGroup.blocksRaycasts = false;

        // ----- Stage 1: the picture (only if this death type has one) -----
        Sprite art = GetArt(type);
        artImage.gameObject.SetActive(art != null);

        if (art != null)
        {
            artImage.sprite = art;

            // Wait for the timer OR a skip button, whichever comes first.
            // Realtime so it still works if anything pauses time.
            float timer = 0f;
            while (timer < pictureTime && !SkipPressed())
            {
                timer += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        // ----- Stage 2: darken + fade in the text and buttons together -----
        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(t / fadeTime);

            SetDark(progress * darkAmount);
            textGroup.alpha = progress;
            yield return null;
        }

        // ----- Stage 3: buttons are live, controller starts on Try Again -----
        textGroup.interactable = true;
        textGroup.blocksRaycasts = true;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(tryAgainButton.gameObject);
    }

    // A / Start on the controller, or Enter / Space on the keyboard, skips the picture
    private bool SkipPressed()
    {
        Gamepad pad = Gamepad.current;
        if (pad != null && (pad.buttonSouth.wasPressedThisFrame || pad.startButton.wasPressedThisFrame))
            return true;

        Keyboard kb = Keyboard.current;
        if (kb != null && (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))
            return true;

        return false;
    }

    // Changes only the transparency of the dark layer
    private void SetDark(float alpha)
    {
        Color c = darkOverlay.color;
        c.a = alpha;
        darkOverlay.color = c;
    }

    // Which picture goes with which death. 
    private Sprite GetArt(BoundaryType type)
    {
        switch (type)
        {
            case BoundaryType.River: return waterArt;
            case BoundaryType.Sky: return skyArt;
            case BoundaryType.City: return cityArt;
            case BoundaryType.Construction: return constructionArt;
            case BoundaryType.Train: return trainArt;
            default: return null; // no picture yet = skip straight to the dark screen
        }
    }

    // Death messages 
    private string GetMessage(BoundaryType type)
    {
        switch (type)
        {
            case BoundaryType.River: return "Keep away from the waters!";
            case BoundaryType.City: return "Look both ways before you... oh you're dead";
            case BoundaryType.Construction: return "You got decapitated by a crane";
            case BoundaryType.Sky: return "Yeeted By A Plane";
            case BoundaryType.Train: return "WOO WOOOOOOOOO dead pigeon";
            default: return "You died";
        }
    }

    // Restart: unload the game scene and load it fresh (Core handles the loading screen)
    private void TryAgain()
    {
        Debug.Log("Calling try again");
        if (GlobalGameEvents.Instance == null) { Debug.LogWarning("Play from the Core scene."); return; }
        GlobalGameEvents.Instance.SceneSwitchSceneRequest(GameScenes.Game, GameScenes.Game);
    }

    // Back to the main menu (same call the game used to make automatically)
    private void GoToMainMenu()
    {
        Debug.Log("Calling main menu");
        if (GlobalGameEvents.Instance == null) { Debug.LogWarning("Play from the Core scene."); return; }
        GlobalGameEvents.Instance.SceneSwitchSceneRequest(GameScenes.MainMenu, GameScenes.Game);
    }
}