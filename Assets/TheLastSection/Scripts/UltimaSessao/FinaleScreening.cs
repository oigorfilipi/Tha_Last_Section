using UnityEngine;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class FinaleScreening : MonoBehaviour
    {
        private static readonly int OpenState = Animator.StringToHash("Base Layer.Abrir");

        [SerializeField] private FinaleRun run;
        [SerializeField] private FinaleCase caseData;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private Camera screeningCamera;
        [SerializeField] private Animator shutter;
        [SerializeField] private RawImage screen;
        [SerializeField] private Text title;
        [SerializeField] private Text line;

        private int index;
        private float remaining;
        private bool playing;

        public void Begin()
        {
            index = 0;
            playing = true;
            playerCamera.enabled = false;
            screeningCamera.enabled = true;
            screen.enabled = true;
            shutter.Play(OpenState, 0, 0f);
            if (caseData.ShotCount > 0)
                ShowShot();
            else
                Finish();
        }

        private void Update()
        {
            if (!playing)
                return;

            remaining -= Time.unscaledDeltaTime;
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
