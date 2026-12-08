using UnityEngine;

namespace TheLastStop
{
    [RequireComponent(typeof(BoxCollider))]
    [DisallowMultipleComponent]
    public sealed class CabinetPuzzleKey : MonoBehaviour, IInteractable
    {
        [SerializeField] private CabinetPuzzle puzzle;

        public void Interact()
        {
            if (isActiveAndEnabled && puzzle)
                puzzle.TakeKey();
        }
    }
}
