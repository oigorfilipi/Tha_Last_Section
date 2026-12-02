using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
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
        [SerializeField] private PlayableDirector timeline;
        [SerializeField] private Button skipButton;

        private CanvasGroup screenOpacity;
        private int index;
        private float remaining;
        private bool playing;
        private int startedFrame;

        private void Awake() => screenOpacity = screenAnimator.GetComponent<CanvasGroup>();

        public void Begin()
        {
            index = 0;
            playing = true;
            startedFrame = Time.frameCount;
            playerCamera.enabled = false;
            screeningCamera.enabled = true;
            shutter.Play(OpenState, 0, 0f);
            if (caseData.ShotCount == 0)
            {
                Finish();
                return;
            }

            ShowShot();
            if (skipButton != null)
            {
                skipButton.gameObject.SetActive(true);
                EventSystem.current?.SetSelectedGameObject(skipButton.gameObject);
            }
            if (timeline != null)
            {
                timeline.time = 0;
                timeline.Play();
                timeline.Evaluate();
            }
            screenOpacity.alpha = 0f;
            screenAnimator.Play(RevealState, 0, 0f);
            screen.enabled = true;
        }

        private void Update()
        {
            if (!playing || PauseMenu.BlocksGameplayInput || Time.frameCount == startedFrame)
                return;

            if (skipButton != null && Keyboard.current?.enterKey.wasPressedThisFrame == true)
            {
                Skip();
                return;
            }

            if (screenOpacity.alpha < .999f)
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

        public void Skip()
        {
            if (!playing || PauseMenu.BlocksGameplayInput || Time.frameCount == startedFrame)
                return;

            screenOpacity.alpha = 1f;
            screenAnimator.Play(RevealState, 0, 1f);
            index = caseData.ShotCount - 1;
            ShowShot();
            Finish();
        }

        private void Finish()
        {
            playing = false;
            HideSkip();
            if (timeline != null)
            {
                timeline.time = timeline.duration;
                timeline.Evaluate();
                timeline.Pause();
            }
            run.CompleteScreening();
        }

        private void OnDisable()
        {
            if (!playing) return;
            playing = false;
            HideSkip();
            if (timeline != null) timeline.Stop();
            if (screeningCamera != null) screeningCamera.enabled = false;
            if (playerCamera != null) playerCamera.enabled = true;
        }

        private void HideSkip()
        {
            if (skipButton == null) return;
            var events = EventSystem.current;
            if (events != null && events.currentSelectedGameObject == skipButton.gameObject)
                events.SetSelectedGameObject(null);
            skipButton.gameObject.SetActive(false);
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
