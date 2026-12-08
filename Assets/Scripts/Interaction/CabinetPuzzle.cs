using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheLastStop
{
    [DisallowMultipleComponent]
    public sealed class CabinetPuzzle : MonoBehaviour
    {
        [SerializeField] private PlayerInput playerInput;
        [SerializeField] private CabinetPuzzleSlot[] slots;
        [SerializeField] private CabinetPuzzleKey key;
        [SerializeField] private TopLeftNoticeUI notice;
        [SerializeField] private GameObject interactionHint;
        [SerializeField] private Text actionLabel;
        [SerializeField, Min(.1f)] private float interactionRange = 2.2f;

        private CabinetPuzzleSlot selected;

        public bool IsSolved { get; private set; }
        public bool HasKey { get; private set; }

        private void Awake()
        {
            interactionHint.SetActive(false);
            key.gameObject.SetActive(false);
        }

        internal void Select(CabinetPuzzleSlot slot)
        {
            if (IsSolved || FocusedCollider() != slot.GetComponent<BoxCollider>())
                return;

            if (selected == slot)
            {
                ClearSelection();
                return;
            }

            if (!selected)
            {
                selected = slot;
                slot.Occupant.position += Vector3.up * .03f;
                return;
            }

            Transform moved = selected.Occupant;
            selected.Place(slot.Occupant);
            slot.Place(moved);
            selected = null;
            CheckSolution();
        }

        internal void TakeKey()
        {
            if (!IsSolved || HasKey || FocusedCollider() != key.GetComponent<BoxCollider>())
                return;

            HasKey = true;
            key.gameObject.SetActive(false);
            if (notice) notice.ShowNotice("Ключ получен");
        }

        private void CheckSolution()
        {
            foreach (CabinetPuzzleSlot slot in slots)
            {
                if (!slot.IsCorrect)
                    return;
            }

            IsSolved = true;
            foreach (CabinetPuzzleSlot slot in slots)
                slot.GetComponent<BoxCollider>().enabled = false;
            key.gameObject.SetActive(true);
            if (notice) notice.ShowNotice("На нижней полке появился ключ");
        }

        private void LateUpdate()
        {
            Camera camera = Camera.main;
            if (selected && (!CanInteract || !camera ||
                (camera.transform.position - selected.transform.position).sqrMagnitude > interactionRange * interactionRange))
                ClearSelection();

            Collider hit = FocusedCollider();
            string action = null;
            if (hit && !IsSolved && hit.TryGetComponent(out CabinetPuzzleSlot slot))
                action = !selected ? "Выбрать предмет" :
                    selected == slot ? "Отменить выбор" : "Поменять местами";
            else if (IsSolved && !HasKey && hit == key.GetComponent<BoxCollider>())
                action = "Взять ключ";

            bool visible = action != null;
            if (visible && actionLabel.text != action)
                actionLabel.text = action;
            if (interactionHint.activeSelf != visible)
                interactionHint.SetActive(visible);
        }

        private bool CanInteract => isActiveAndEnabled && playerInput &&
            playerInput.isActiveAndEnabled && playerInput.inputIsActive;

        private Collider FocusedCollider()
        {
            if (!CanInteract)
                return null;

            Camera camera = Camera.main;
            if (camera && Physics.Raycast(camera.transform.position, camera.transform.forward,
                out RaycastHit hit, interactionRange))
                return hit.collider;

            return null;
        }

        private void ClearSelection()
        {
            if (!selected)
                return;

            if (selected.Occupant)
                selected.Place(selected.Occupant);
            selected = null;
        }

        private void OnDisable()
        {
            ClearSelection();
            if (interactionHint) interactionHint.SetActive(false);
        }
    }
}
