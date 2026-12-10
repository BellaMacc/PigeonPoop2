using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Arcade-style initials picker for the Scores screen.
// Works with the Xbox controller AND (as an extra) the keyboard.
//
//   D-pad Up / Down    = change the letter in the selected box (A..Z)
//   D-pad Left / Right = move between the 2 boxes
//   A button           = confirm and save the initials with the score
//   Keyboard: type letters, arrows = D-pad, Backspace = back, Enter = confirm
//
// This script does NOT decide when to appear. ScoreBoard calls Show()
// only if the player's score made the top 3 (that's Step 3).
public class InitialsEntry : MonoBehaviour
{
    [Header("The whole initials panel (shown/hidden)")]
    [SerializeField] private GameObject panel;

    [Header("Title text above the boxes (changes with the place they got)")]
    [SerializeField] private TextMeshProUGUI promptText;


    [Header("The 2 letter texts, left to right")]

    [SerializeField] private TextMeshProUGUI[] letterTexts = new TextMeshProUGUI[2];

    [Header("Colours: selected box vs. the other box")]
    [SerializeField] private Color selectedColor = new Color(0.36f, 0.85f, 0.2f); // neon green
    [SerializeField] private Color normalColor = Color.black;

    // Fired after A is pressed and the initials are saved.
    // ScoreBoard listens to this so it can refresh the rows (Step 3).
    public event Action OnConfirmed;

    // Is the picker currently taking input?
    public bool IsOpen { get; private set; }

    // Which letter each box shows: 0 = A, 1 = B ... 25 = Z
    private int[] letterIndex = new int[2];

    // Which box is selected: 0 = left, 1 = right
    private int selectedSlot = 0;

    private void Awake()
    {
        // Start hidden. ScoreBoard decides whether to show it.
        if (panel != null) panel.SetActive(false);
    }

    // Opens the picker with both boxes set to "A" and the left box selected.
    // rank = which place they got: 0 = 1st, 1 = 2nd, 2 = 3rd
    public void Show(int rank)
    {
        // Title matches the place, so 2nd/3rd don't say "new high score"
        if (promptText != null)
        {
            string title;
            if (rank == 0) title = "NEW HIGH SCORE!";
            else if (rank == 1) title = "YOU GOT 2ND PLACE!";
            else title = "YOU GOT 3RD PLACE!";

            promptText.text = title + "\nEnter your initials";
        }
        
        letterIndex[0] = 0;
        letterIndex[1] = 0;
        selectedSlot = 0;

        if (panel != null) panel.SetActive(true);
        IsOpen = true;

        RefreshLetters();
    }

    private void Update()
    {
        if (!IsOpen) return;

        HandleController();

        // Confirm() may have closed the picker this frame, so check again
        if (IsOpen) HandleKeyboard();
    }

    // ---------- XBOX CONTROLLER ----------
    private void HandleController()
    {
        Gamepad pad = Gamepad.current;
        if (pad == null) return; // no controller plugged in

        // Up / Down: change the letter in the selected box
        if (pad.dpad.up.wasPressedThisFrame) ChangeLetter(+1);
        if (pad.dpad.down.wasPressedThisFrame) ChangeLetter(-1);

        // Left / Right: switch boxes (wraps around between the 2 boxes)
        if (pad.dpad.left.wasPressedThisFrame || pad.dpad.right.wasPressedThisFrame)
            SwitchSlot();

        // A button: save and close
        if (pad.buttonSouth.wasPressedThisFrame) Confirm();
    }

    // ---------- KEYBOARD (optional extra) ----------
    //   Type a letter  = puts it in the selected box, then jumps to the next box
    //   Arrow keys     = same as the D-pad
    //   Backspace      = go back to the previous box
    //   Enter          = confirm (same as A on the controller)
    private void HandleKeyboard()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return; // no keyboard plugged in

        // Check every letter key A..Z (they sit in order in Unity's Key list)
        for (int i = 0; i < 26; i++)
        {
            if (kb[Key.A + i].wasPressedThisFrame)
            {
                letterIndex[selectedSlot] = i;

                // Jump to the next box, but stay on the last box
                if (selectedSlot < letterTexts.Length - 1) selectedSlot++;

                RefreshLetters();
                break; // only take one letter per frame
            }
        }

        // Arrow keys work like the D-pad
        if (kb.upArrowKey.wasPressedThisFrame) ChangeLetter(+1);
        if (kb.downArrowKey.wasPressedThisFrame) ChangeLetter(-1);
        if (kb.leftArrowKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame)
            SwitchSlot();

        // Backspace: step back to the previous box
        if (kb.backspaceKey.wasPressedThisFrame && selectedSlot > 0)
        {
            selectedSlot--;
            RefreshLetters();
        }

        // Enter (main keyboard or number pad): save and close
        if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)
            Confirm();
    }

    // Moves the selection to the other box (wraps around)
    private void SwitchSlot()
    {
        selectedSlot = (selectedSlot + 1) % letterTexts.Length;
        RefreshLetters();
    }

    // Moves the selected letter forward/back and wraps Z -> A and A -> Z
    private void ChangeLetter(int direction)
    {
        letterIndex[selectedSlot] = (letterIndex[selectedSlot] + direction + 26) % 26;
        RefreshLetters();
    }

    // Updates the on-screen letters and colours the selected box
    private void RefreshLetters()
    {
        for (int i = 0; i < letterTexts.Length; i++)
        {
            if (letterTexts[i] == null) continue;

            letterTexts[i].text = GetLetter(i).ToString();
            letterTexts[i].color = (i == selectedSlot) ? selectedColor : normalColor;
        }
    }

// Idk
    // Turns a number 0..25 into a letter A..Z
    private char GetLetter(int slot)
    {
        return (char)('A' + letterIndex[slot]);
    }

    // Builds the 2-letter string, saves it with the score, hides the panel
    private void Confirm()
    {
        string initials = "" + GetLetter(0) + GetLetter(1); // e.g. "HM"

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.SetLatestInitials(initials);

        IsOpen = false;
        if (panel != null) panel.SetActive(false);

        OnConfirmed?.Invoke(); // tell ScoreBoard we're done
    }
}
