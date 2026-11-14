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
                if (keyboard.enterKey.wasPressedThisFrame ||
                    (clue != null && keyboard.jKey.wasPressedThisFrame))
                    Close();
                return;
            }

            if (clue != null && keyboard.jKey.wasPressedThisFrame)
                ShowClue(clue);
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
            if (events != null && events.currentSelectedGameObject == continueButton.gameObject)
                events.SetSelectedGameObject(null);

            overlay.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Show(string title, string content, bool isOpening = false)
        {
            heading.text = title;
            body.text = content;
            openingLocation.SetActive(isOpening);
            openingTransition.SetActive(isOpening);
            overlay.SetActive(true);
            if (isOpening)
                EventSystem.current?.SetSelectedGameObject(continueButton.gameObject);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
