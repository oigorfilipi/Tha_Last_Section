using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TheLastSection
{
    public sealed class OptionalPanel : MonoBehaviour
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private GameObject reading;
        [SerializeField] private TMP_Text heading;
        [SerializeField] private TMP_Text body;
        [SerializeField] private Button next;
        [SerializeField] private TMP_Text nextLabel;
        [SerializeField] private Button close;
        [SerializeField] private GameObject sitting;
        [SerializeField] private TMP_Text seatHint;

        internal void Connect(PlayerOptionalActions owner)
        {
            next.onClick.AddListener(owner.Advance);
            close.onClick.AddListener(owner.CloseReading);
        }

        internal void ShowReading(string title, string text, bool hasMore)
        {
            canvas.enabled = true;
            sitting.SetActive(false);
            reading.SetActive(true);
            heading.text = title;
            body.text = text;
            nextLabel.text = hasMore ? "Continuar  [E]" : "Voltar  [E]";
            close.gameObject.SetActive(hasMore);
            EventSystem.current?.SetSelectedGameObject(next.gameObject);
        }

        internal void ShowSeat(bool hasRoom)
        {
            canvas.enabled = true;
            reading.SetActive(false);
            sitting.SetActive(true);
            seatHint.text = hasRoom ? "[E] Levantar" : "A passagem está ocupada";
        }

        internal void SetVisible(bool value) => canvas.enabled = value;

        internal void Hide()
        {
            var events = EventSystem.current;
            var selected = events?.currentSelectedGameObject;
            if (selected != null && selected.transform.IsChildOf(transform))
                events.SetSelectedGameObject(null);
            if (reading != null)
                reading.SetActive(false);
            if (sitting != null)
                sitting.SetActive(false);
            if (canvas != null)
                canvas.enabled = false;
        }
    }
}
