using UnityEngine;

namespace TheLastSection
{
    public enum MaintenanceDocument { None, Opening, Diagram, Record, Hint }
    public enum MaintenanceAction { Diagram, CarryModule, InstallModule, Source, Destination, Test, Record }
    public enum CircuitSource { Sala, Cabine, Fachada }
    public enum CircuitDestination { Arquivo, Saguão, Corredor }

    public sealed class MaintenanceRun : MonoBehaviour
    {
        private enum ModuleState { AtBench, Carried, Installed }

        [SerializeField] private MaintenanceCase caseData;
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private GameObject spareModule;
        [SerializeField] private GameObject heldModule;
        [SerializeField] private GameObject installedModule;
        [SerializeField] private GameObject powerIndicator;
        [SerializeField] private CompartmentRelease recordHatch;

        private ModuleState module;

        public bool HasDiagram { get; private set; }
        public bool HasModule => module != ModuleState.AtBench;
        public bool IsModuleInstalled => module == ModuleState.Installed;
        public bool IsPowered { get; private set; }
        public bool IsRecordAvailable => IsPowered && recordHatch.IsOpen;
        public bool TestFailed { get; private set; }
        public bool IsComplete { get; private set; }
        public CircuitSource Source { get; private set; }
        public CircuitDestination Destination { get; private set; }
        public MaintenanceDocument Document { get; private set; }

        private void Start()
        {
            var camera = playerController.GetComponentInChildren<Camera>();
            heldModule.transform.SetParent(camera.transform, false);
            Present(MaintenanceDocument.Opening);
        }

        public void Interact(MaintenanceAction action) => InteractWithGesture(action);

        internal LiaGesture? InteractWithGesture(MaintenanceAction action)
        {
            if (Document != MaintenanceDocument.None || IsComplete)
                return null;

            switch (action)
            {
                case MaintenanceAction.Diagram:
                    HasDiagram = true;
                    Present(MaintenanceDocument.Diagram);
                    return null;
                case MaintenanceAction.CarryModule when !HasModule:
                    module = ModuleState.Carried;
                    spareModule.SetActive(false);
                    heldModule.SetActive(true);
                    return LiaGesture.Collect;
                case MaintenanceAction.InstallModule when module == ModuleState.Carried:
                    module = ModuleState.Installed;
                    heldModule.SetActive(false);
                    installedModule.SetActive(true);
                    return LiaGesture.Reach;
                case MaintenanceAction.Source when IsModuleInstalled && !IsPowered:
                    Source = (CircuitSource)(((int)Source + 1) % 3);
                    TestFailed = false;
                    return LiaGesture.Press;
                case MaintenanceAction.Destination when IsModuleInstalled && !IsPowered:
                    Destination = (CircuitDestination)(((int)Destination + 1) % 3);
                    TestFailed = false;
                    return LiaGesture.Press;
                case MaintenanceAction.Test when IsModuleInstalled && HasDiagram && !IsPowered:
                    TestCircuit();
                    return LiaGesture.Press;
                case MaintenanceAction.Record when IsRecordAvailable:
                    IsComplete = true;
                    MaintenanceProgress.RecordDiscovery();
                    PuzzleAchievementAttempt.Completed();
                    Present(MaintenanceDocument.Record);
                    return null;
                default:
                    return null;
            }
        }

        public void ShowDiagram()
        {
            if (HasDiagram && Document == MaintenanceDocument.None)
                Present(MaintenanceDocument.Diagram);
        }

        internal bool TryShowHint()
        {
            if (Document != MaintenanceDocument.None || IsComplete)
                return false;

            Present(MaintenanceDocument.Hint);
            return true;
        }

        public void CloseDocument()
        {
            if (Document != MaintenanceDocument.None && !IsComplete)
                Present(MaintenanceDocument.None);
        }

        private void TestCircuit()
        {
            TestFailed = Source != caseData.RequiredSource || Destination != caseData.RequiredDestination;
            if (TestFailed)
                return;

            IsPowered = true;
            powerIndicator.SetActive(true);
            recordHatch.Open();
        }

        private void Present(MaintenanceDocument document)
        {
            Document = document;
            var playing = document == MaintenanceDocument.None;
            playerInteraction.enabled = playing;
            playerController.enabled = playing;
            Cursor.lockState = playing ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !playing;
        }
    }
}
