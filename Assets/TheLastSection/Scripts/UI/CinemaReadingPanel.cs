using UnityEngine;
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

        private void Start()
        {
            if (run.TryBeginReading())
                Show(openingTitle, openingText);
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

            overlay.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Show(string title, string content)
        {
            heading.text = title;
            body.text = content;
            overlay.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
