using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class CinemaReadingPanel : MonoBehaviour
    {
        [SerializeField] private CinemaRun run;
        [SerializeField] private GameObject overlay;
        [SerializeField] private Text heading;
        [SerializeField] private Text body;
        [SerializeField] private string openingTitle;
        [SerializeField, TextArea(3, 8)] private string openingText;

        [SerializeField] private GameObject openingLocation;
        [SerializeField] private GameObject openingTransition;
        [SerializeField] private Button continueButton;
        [SerializeField] private CinemaHud hud;
        [SerializeField] private Button nextHintButton;

        private readonly Dictionary<CabinGuidance.Step, int> revealedLevels = new();
        private CabinGuidance.Step currentHint;
        private int lastHintFrame = -1;

        private void Start()
        {
            if (run.TryBeginReading())
                Show(openingTitle, openingText, isOpening: true);
        }

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput)
                return;

            if (run.Result != RunResult.Playing)
            {
                if (overlay.activeSelf)
                    overlay.SetActive(false);
                return;
            }

            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            var clue = run.DiscoveredClue;
            if (run.IsReading)
            {
                if (currentHint != null)
                {
                    if (keyboard.hKey.wasPressedThisFrame)
                        RevealNextHint();
                    else if (keyboard.enterKey.wasPressedThisFrame &&
                        EventSystem.current?.currentSelectedGameObject != nextHintButton.gameObject)
                        Close();
                }
                else if (keyboard.enterKey.wasPressedThisFrame ||
                    (clue != null && keyboard.jKey.wasPressedThisFrame))
                {
                    Close();
                }
                return;
            }

            if (clue != null && keyboard.jKey.wasPressedThisFrame)
                ShowClue(clue);
            else if (keyboard.hKey.wasPressedThisFrame)
                ShowHint();
        }

        public void ShowClue(CinemaClue clue)
        {
            if (clue != null && run.TryBeginReading(clue))
                Show(clue.Title, clue.Content);
        }

        public void Close()
        {
            if (!run.TryEndReading())
                return;

            var events = EventSystem.current;
            if (events != null && events.currentSelectedGameObject != null &&
                events.currentSelectedGameObject.transform.IsChildOf(overlay.transform))
                events.SetSelectedGameObject(null);

            currentHint = null;
            overlay.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void RevealNextHint()
        {
            if (currentHint == null || !run.IsReading || PauseMenu.BlocksGameplayInput ||
                lastHintFrame == Time.frameCount)
                return;

            var level = revealedLevels[currentHint];
            if (level < CabinGuidance.Step.LastLevel)
                DisplayHint(level + 1);
        }

        private void ShowHint()
        {
            var step = hud != null ? hud.CurrentGuidance : null;
            if (step?.HasHints != true || nextHintButton == null || !run.TryBeginReading())
                return;

            currentHint = step;
            Show(string.Empty, string.Empty);
            DisplayHint(revealedLevels.TryGetValue(step, out var level) ? level : 1);
            EventSystem.current?.SetSelectedGameObject(continueButton.gameObject);
        }

        private void DisplayHint(int level)
        {
            revealedLevels[currentHint] = level;
            lastHintFrame = Time.frameCount;
            heading.text = $"Dica {level}/{CabinGuidance.Step.LastLevel}";
            body.text = currentHint.HintAt(level);
            var hasMore = level < CabinGuidance.Step.LastLevel;
            if (!hasMore && EventSystem.current?.currentSelectedGameObject == nextHintButton.gameObject)
                EventSystem.current.SetSelectedGameObject(continueButton.gameObject);
            nextHintButton.gameObject.SetActive(hasMore);
        }

        private void Show(string title, string content, bool isOpening = false)
        {
            heading.text = title;
            body.text = content;
            openingLocation.SetActive(isOpening);
            openingTransition.SetActive(isOpening);
            if (nextHintButton != null)
                nextHintButton.gameObject.SetActive(false);
            overlay.SetActive(true);
            if (isOpening)
                EventSystem.current?.SetSelectedGameObject(continueButton.gameObject);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
