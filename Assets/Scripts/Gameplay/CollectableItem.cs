using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Objet du patrimoine ou clé à ramasser dans le décor (Machmoum, Khomsa, Miftah...).
    /// </summary>
    public class CollectableItem : MonoBehaviour, IInteractable
    {
        [Header("Données de l'objet")]
        public ItemData itemData;

        [Header("Fiche du carnet débloquée (optionnelle)")]
        public CulturalEntryData unlockNotebookEntry;
        public System.Action onCollected;

        [Header("Animation discrète")]
        public bool gentleHover = true;
        public float hoverAmplitude = 0.04f;
        public float hoverFrequency = 1.8f;
        public float rotateSpeed = 25f;

        Vector3 basePos;
        bool isCollected;

        void Start()
        {
            basePos = transform.position;
            // S'assurer qu'un collider est présent pour le raycast
            if (GetComponent<Collider>() == null)
            {
                var col = gameObject.AddComponent<SphereCollider>();
                col.radius = 0.35f;
                col.isTrigger = true;
            }
        }

        void Update()
        {
            if (isCollected || !gentleHover) return;

            float yOffset = Mathf.Sin(Time.time * hoverFrequency) * hoverAmplitude;
            transform.position = basePos + new Vector3(0f, yOffset, 0f);
            transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.World);
        }

        public string GetInteractionPrompt()
        {
            if (isCollected || itemData == null) return "";
            return $"[E] Ramasser : {itemData.nameFR} ({itemData.nameAR})";
        }

        public bool CanInteract() => !isCollected && itemData != null;

        public void Interact(PlayerInteractor interactor)
        {
            if (isCollected) return;
            isCollected = true;

            // Ajouter à l'inventaire
            InventoryManager.Ensure().AddItem(itemData);

            // Débloquer dans le carnet culturel
            if (unlockNotebookEntry != null)
            {
                CulturalNotebook.Ensure().UnlockEntry(unlockNotebookEntry);
            }

            onCollected?.Invoke();

            // Désactiver l'objet dans le monde
            gameObject.SetActive(false);
        }
    }
}
