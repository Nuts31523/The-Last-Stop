using UnityEngine;

namespace TheLastStop
{
    [RequireComponent(typeof(MeshRenderer), typeof(BoxCollider))]
    [AddComponentMenu("The Last Stop/Inspectable Photo")]
    public sealed class InspectablePhoto : MonoBehaviour, IInteractable
    {
        [SerializeField] private PhotoViewer viewer;
        [SerializeField] private Texture2D photograph;

        public Texture2D Photograph => photograph;

        public void Interact()
        {
            if (isActiveAndEnabled && viewer)
                viewer.Inspect(this);
        }
    }
}
