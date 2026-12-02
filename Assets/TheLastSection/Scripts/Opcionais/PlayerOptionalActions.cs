using UnityEngine;
using UnityEngine.InputSystem;

namespace TheLastSection
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(FirstPersonController), typeof(CharacterController), typeof(PlayerInput))]
    public sealed class PlayerOptionalActions : MonoBehaviour
    {
        private enum Mode { None, Reading, Sitting, Seated, Rising }
        private static readonly int Seated = Animator.StringToHash("Sentada");

        [SerializeField] private OptionalPanel panelPrefab;
        [SerializeField] private Transform viewPivot;
        [SerializeField] private Animator body;
        [SerializeField] private AnimationCurve seatMotion = AnimationCurve.EaseInOut(0, 0, 1, 1);
        [SerializeField, Min(.1f)] private float motionSeconds = .42f;

        private readonly Collider[] overlaps = new Collider[16];
        private FirstPersonController movement;
        private CharacterController capsule;
        private InputAction interact;
        private InputAction look;
        private OptionalPanel panel;
        private Canvas[] gameplayCanvases = System.Array.Empty<Canvas>();
        private Mode mode;
        private OptionalReading reading;
        private OptionalSeat seat;
        private int page;
        private int startedFrame;
        private Quaternion streetFacing;
        private Quaternion streetView;
        private Vector3 streetPosition;
        private Vector3 streetEye;
        private Vector3 origin;
        private Vector3 eyeOrigin;
        private Quaternion fromRotation;
        private Quaternion fromView;
        private Vector3 destination;
        private Vector3 eyeDestination;
        private Quaternion toRotation;
        private Quaternion toView;
        private float elapsed;
        private float yaw;
        private float pitch;
        private CursorLockMode cursorLock;
        private bool cursorVisible;

        internal static PlayerOptionalActions Current { get; private set; }
        private static int releasedFrame = -1;
        internal static bool HoldsInput =>
            (Current != null && Current.mode != Mode.None) || Time.frameCount == releasedFrame;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            Current = null;
            releasedFrame = -1;
        }

        private void Awake()
        {
            movement = GetComponent<FirstPersonController>();
            capsule = GetComponent<CharacterController>();
        }

        private void OnEnable() => Current = this;

        private void Start()
        {
            var actions = GetComponent<PlayerInput>().actions;
            interact = actions.FindAction("Player/Interact", true);
            look = actions.FindAction("Player/Look", true);
        }

        internal void Read(OptionalReading document)
        {
            if (!CanBegin || document.PageCount == 0)
                return;

            Begin(Mode.Reading);
            reading = document;
            page = 0;
            reading.Speaker?.TalkTo(transform);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            ShowPage();
            reading.RecordDiscovery();
        }

        internal void Sit(OptionalSeat place)
        {
            if (!CanBegin || !capsule.isGrounded || movement.IsCrouching || !HasRoom(place.Exit.position))
                return;

            if (Vector3.Dot(transform.position - place.Seat.position, place.Seat.forward) <= .05f)
                return;

            Begin(Mode.Sitting);
            seat = place;
            streetPosition = transform.position;
            streetFacing = transform.rotation;
            streetEye = viewPivot.localPosition;
            streetView = viewPivot.localRotation;
            capsule.enabled = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            GetComponent<LiaLocomotion>()?.FaceForward();
            body.SetBool(Seated, true);
            var eyes = Quaternion.Inverse(place.Seat.rotation) * (place.Eye.position - place.Seat.position);
            BeginMotion(place.Seat.position, place.Seat.rotation, eyes, Quaternion.identity);
        }

        internal void Advance()
        {
            if (mode != Mode.Reading || PauseMenu.BlocksOptionalInput || Time.frameCount == startedFrame)
                return;

            if (page + 1 < reading.PageCount)
            {
                page++;
                ShowPage();
            }
            else
                CloseReading();
        }

        internal void CloseReading()
        {
            if (mode == Mode.Reading && !PauseMenu.BlocksOptionalInput && Time.frameCount != startedFrame)
                Release();
        }

        private bool CanBegin => mode == Mode.None && movement.isActiveAndEnabled &&
            !PauseMenu.BlocksGameplayInput && panelPrefab != null;

        private void Begin(Mode next)
        {
            if (panel == null)
            {
                panel = Instantiate(panelPrefab);
                panel.Connect(this);
            }

            gameplayCanvases = System.Array.FindAll(FindObjectsByType<Canvas>(FindObjectsSortMode.None),
                canvas => canvas.enabled && canvas.renderMode == RenderMode.ScreenSpaceOverlay && canvas.transform != panel.transform);
            ShowGameplayHud(false);
            cursorLock = Cursor.lockState;
            cursorVisible = Cursor.visible;
            mode = next;
            startedFrame = Time.frameCount;
            movement.enabled = false;
        }

        private void ShowPage() => panel.ShowReading(reading.Title, reading.PageAt(page), page + 1 < reading.PageCount);

        private void Update()
        {
            if (mode == Mode.None)
                return;

            var paused = PauseMenu.BlocksOptionalInput;
            panel.SetVisible(!paused);
            ShowGameplayHud(paused);
            if (paused || Time.frameCount == startedFrame)
                return;

            if (mode == Mode.Reading && interact.WasPressedThisFrame())
                Advance();
            else if (mode == Mode.Sitting || mode == Mode.Rising)
                AdvanceMotion();
            else if (mode == Mode.Seated)
            {
                var sample = look.ReadValue<Vector2>() * .12f;
                yaw = Mathf.Clamp(yaw + sample.x, -68f, 68f);
                pitch = Mathf.Clamp(pitch - sample.y, -42f, 42f);
                viewPivot.localRotation = Quaternion.Euler(pitch, yaw, 0f);
                if (interact.WasPressedThisFrame())
                    Stand();
            }
        }

        private void Stand()
        {
            var exit = seat.Exit.position;
            if (!HasRoom(exit))
            {
                exit = streetPosition;
                if (!HasRoom(exit))
                {
                    panel.ShowSeat(false);
                    return;
                }
            }

            mode = Mode.Rising;
            panel.Hide();
            body.SetBool(Seated, false);
            BeginMotion(exit, streetFacing, streetEye, streetView);
        }

        private void BeginMotion(Vector3 position, Quaternion rotation, Vector3 eye, Quaternion view)
        {
            origin = transform.position;
            eyeOrigin = viewPivot.localPosition;
            fromRotation = transform.rotation;
            fromView = viewPivot.localRotation;
            destination = position;
            eyeDestination = eye;
            toRotation = rotation;
            toView = view;
            elapsed = 0f;
        }

        private void AdvanceMotion()
        {
            elapsed += Time.deltaTime;
            var progress = seatMotion.Evaluate(Mathf.Clamp01(elapsed / motionSeconds));
            transform.SetPositionAndRotation(Vector3.Lerp(origin, destination, progress),
                Quaternion.Slerp(fromRotation, toRotation, progress));
            viewPivot.SetLocalPositionAndRotation(Vector3.Lerp(eyeOrigin, eyeDestination, progress),
                Quaternion.Slerp(fromView, toView, progress));
            if (elapsed < motionSeconds)
                return;

            if (mode == Mode.Rising)
            {
                capsule.enabled = true;
                Release();
            }
            else
            {
                mode = Mode.Seated;
                pitch = yaw = 0f;
                panel.ShowSeat(true);
                AchievementCatalog.RecordEvent(AchievementRule.FirstSeat);
            }
        }

        private bool HasRoom(Vector3 position)
        {
            var radius = capsule.radius - capsule.skinWidth;
            var lower = position + Vector3.up * (radius + .05f);
            var upper = position + Vector3.up * (capsule.height - radius);
            var count = Physics.OverlapCapsuleNonAlloc(lower, upper, radius, overlaps,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (var index = 0; index < count; index++)
            {
                var hit = overlaps[index];
                if (hit == capsule || hit.transform.IsChildOf(transform) ||
                    Physics.GetIgnoreLayerCollision(gameObject.layer, hit.gameObject.layer))
                    continue;

                return false;
            }

            return count < overlaps.Length;
        }

        private void ShowGameplayHud(bool visible)
        {
            foreach (var canvas in gameplayCanvases)
                if (canvas != null && canvas.enabled != visible)
                    canvas.enabled = visible;
        }

        private void Release()
        {
            if (reading != null)
                reading.Speaker?.ContinueRoutine();
            reading = null;
            seat = null;
            mode = Mode.None;
            releasedFrame = Time.frameCount;
            movement.enabled = true;
            if (panel != null)
                panel.Hide();
            ShowGameplayHud(true);
            gameplayCanvases = System.Array.Empty<Canvas>();
            if (PauseMenu.IsPaused)
                return;

            Cursor.lockState = cursorLock;
            Cursor.visible = cursorVisible;
        }

        private void OnDestroy()
        {
            if (panel != null)
                Destroy(panel.gameObject);
        }

        private void OnDisable()
        {
            if (Current == this)
                Current = null;
            if (mode == Mode.None)
                return;

            if (seat != null)
            {
                transform.SetPositionAndRotation(streetPosition, streetFacing);
                viewPivot.SetLocalPositionAndRotation(streetEye, streetView);
                capsule.enabled = true;
                body.SetBool(Seated, false);
            }
            Release();
        }
    }
}
