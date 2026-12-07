using UnityEngine;

namespace TheLastStop
{
    public class CorridorPhotoController : MonoBehaviour
    {
        [Header("Смена материала (если фото на MeshRenderer)")]
        [SerializeField] private MeshRenderer photoRenderer;
        [SerializeField] private Material alteredMaterial;

        [Header("Или переключение объектов (обычное / изменённое фото)")]
        [SerializeField] private GameObject normalPhoto;
        [SerializeField] private GameObject alteredPhoto;

        private bool isChanged;

        public void ChangePhoto()
        {
            if (isChanged) return;
            isChanged = true;

            if (photoRenderer != null && alteredMaterial != null)
            {
                photoRenderer.sharedMaterial = alteredMaterial;
            }

            if (normalPhoto != null) normalPhoto.SetActive(false);
            if (alteredPhoto != null) alteredPhoto.SetActive(true);
        }
    }
}