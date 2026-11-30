using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class FinaleScreening : MonoBehaviour
    {
        private static readonly int OpenState = Animator.StringToHash("Base Layer.Abrir");
        private static readonly int RevealState = Animator.StringToHash("Base Layer.Revelar");

        [SerializeField] private FinaleRun run;
        [SerializeField] private FinaleCase caseData;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private Camera screeningCamera;
        [SerializeField] private Animator shutter;
        [SerializeField] private RawImage screen;
        [SerializeField] private Animator screenAnimator;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text line;

        private CanvasGroup screenOpacity;
        private int index;
        private float remaining;
        private bool playing;

        private void Awake() => screenOpacity = screenAnimator.GetComponent<CanvasGroup>();

        public void Begin()
        {
            index = 0;
            playing = true;
            playerCamera.enabled = false;
            screeningCamera.enabled = true;
            shutter.Play(OpenState, 0, 0f);
            if (caseData.ShotCount == 0)
            {
                Finish();
                return;
            }

            ShowShot();
            screenOpacity.alpha = 0f;
            screenAnimator.Play(RevealState, 0, 0f);
            screen.enabled = true;
        }

        private void Update()
        {
            if (!playing || PauseMenu.IsPaused || screenOpacity.alpha < .999f)
                return;

            remaining -= Time.deltaTime;
            if (remaining > 0f)
                return;

            index++;
            if (index < caseData.ShotCount)
                ShowShot();
            else
                Finish();
        }

        private void Finish()
        {
            playing = false;
            run.CompleteScreening();
        }

        private void ShowShot()
        {
            var shot = caseData.ShotAt(index);
            screen.texture = shot.Image;
            title.text = shot.Title;
            line.text = shot.Line;
            remaining = shot.Seconds;
        }
    }
}
