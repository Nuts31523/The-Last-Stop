using UnityEngine;

namespace TheLastStop
{
    [RequireComponent(typeof(BoxCollider))]
    [DisallowMultipleComponent]
    public sealed class CabinetPuzzleSlot : MonoBehaviour, IInteractable
    {
        [SerializeField] private CabinetPuzzle puzzle;
        [SerializeField] private Transform occupant;
        [SerializeField] private Transform expectedItem;

        internal Transform Occupant => occupant;
        internal bool IsCorrect => occupant == expectedItem;

        internal void Place(Transform item)
        {
            Bounds bounds = item.GetComponentInChildren<MeshRenderer>().bounds;
            Vector3 baseCenter = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
            item.position += transform.position - baseCenter;
            occupant = item;
        }

        public void Interact()
        {
            if (isActiveAndEnabled && puzzle)
                puzzle.Select(this);
        }
    }
}
