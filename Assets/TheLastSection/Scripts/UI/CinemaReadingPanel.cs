using TMPro;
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
        [SerializeField] private TMP_Text heading;
        [SerializeField] private TMP_Text body;
        [SerializeField] private string openingTitle;
        [SerializeField, TextArea(3, 8)] private string openingText;

        [SerializeField] private GameObject openingLocation;
        [SerializeField] private GameObject openingTransition;
        [SerializeField] private Button continueButton;
        [SerializeField] private CinemaHud hud;
        [SerializeField] private Button nextHintButton;
        [SerializeField] private CabinOpening openingShot;

        private readonly PuzzleHintProgress<CabinGuidance.Step> hints = new();

        private void Start()
        {
            if (run.TryBeginReading() && !openingShot.TryPlay(ShowOpening))
                ShowOpening();
        }

        private void ShowOpening() => Show(openingTitle, openingText, isOpening: true);

        private void Update()
        {
            if (PauseMenu.BlocksGameplayInput || openingShot.BlocksReadingInput)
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
                if (hints.Current != null)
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
            if (PauseMenu.BlocksGameplayInput || openingShot.BlocksReadingInput || !run.TryEndReading())
                return;

            var events = EventSystem.current;
            if (events != null && events.currentSelectedGameObject != null &&
                events.currentSelectedGameObject.transform.IsChildOf(overlay.transform))
                events.SetSelectedGameObject(null);

            hints.Close();
            overlay.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void RevealNextHint()
        {
            if (run.IsReading && !PauseMenu.BlocksGameplayInput && hints.RevealNext())
                DisplayHint();
        }

        private void ShowHint()
        {
            var step = hud != null ? hud.CurrentGuidance : null;
            if (step?.HasHints != true || nextHintButton == null || !run.TryBeginReading())
                return;

            hints.Open(step);
            Show(string.Empty, string.Empty);
            DisplayHint();
        }

        private void DisplayHint()
        {
            heading.text = hints.Heading;
            body.text = hints.Current.HintAt(hints.Level);
            var hasMore = hints.HasMore;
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
            EventSystem.current?.SetSelectedGameObject(continueButton.gameObject);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
