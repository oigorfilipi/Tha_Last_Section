using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class CabinOpening : MonoBehaviour
    {
        [SerializeField] private Camera gameplayCamera;
        [SerializeField] private Animator shot;
        [SerializeField] private GameObject panel;
        [SerializeField] private GameObject gameplayHud;
        [SerializeField] private Button skipButton;
        [SerializeField] private PlayableDirector timeline;

        private static bool requested;
        private Action onFinished;
        private int startedFrame;
        private int completedFrame = -1;

        internal static bool PresentationActive { get; private set; }
        internal bool IsPlaying => onFinished != null;
        internal bool BlocksReadingInput => IsPlaying || Time.frameCount == completedFrame;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetRequest()
        {
            requested = false;
            PresentationActive = false;
        }

        internal static void Request() => requested = true;

        internal bool TryPlay(Action finish)
        {
            if (!requested)
                return false;

            requested = false;
            onFinished = finish;
            PresentationActive = true;
            AchievementCatalog.RecordEvent(AchievementRule.NewCampaign);
            startedFrame = Time.frameCount;
            gameplayCamera.enabled = false;
            gameplayHud.SetActive(false);
            shot.gameObject.SetActive(true);
            panel.SetActive(true);
            if (timeline != null)
            {
                timeline.time = 0;
                timeline.Play();
                timeline.Evaluate();
            }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            EventSystem.current?.SetSelectedGameObject(skipButton.gameObject);
            return true;
        }

        private void Update()
        {
            if (!IsPlaying || PauseMenu.BlocksGameplayInput || Time.frameCount == startedFrame)
                return;

            if (Keyboard.current?.enterKey.wasPressedThisFrame == true ||
                HasReachedEnd())
                Skip();
        }

        private bool HasReachedEnd() => timeline != null
            ? timeline.time >= timeline.duration - .001d
            : shot.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f;

        public void Skip()
        {
            if (!IsPlaying || PauseMenu.BlocksGameplayInput || Time.frameCount == startedFrame)
                return;

            var finish = onFinished;
            onFinished = null;
            completedFrame = Time.frameCount;
            Restore();
            finish.Invoke();
        }

        private void OnDisable()
        {
            if (!IsPlaying)
                return;

            onFinished = null;
            Restore();
        }

        private void Restore()
        {
            PresentationActive = false;
            if (timeline != null) timeline.Stop();
            if (shot != null) shot.gameObject.SetActive(false);
            if (panel != null) panel.SetActive(false);
            if (gameplayCamera != null) gameplayCamera.enabled = true;
            if (gameplayHud != null) gameplayHud.SetActive(true);
        }
    }
}
