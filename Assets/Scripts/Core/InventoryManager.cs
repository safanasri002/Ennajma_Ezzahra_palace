using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Gestionnaire d'inventaire de la chasse au trésor d'Ennejma Ezzahra.
    /// Conserve les clés (Miftah), amulettes (Khomsa), parchemins et indices culturels.
    /// </summary>
    public class InventoryManager : MonoBehaviour
    {
        public static InventoryManager Instance { get; private set; }

        [Header("Objets en possession")]
        [SerializeField] private List<ItemData> items = new List<ItemData>();

        public event Action<ItemData> OnItemAdded;
        public event Action<ItemData> OnItemRemoved;

        public static InventoryManager Ensure()
        {
            if (Instance == null)
            {
                var go = new GameObject("InventoryManager");
                Instance = go.AddComponent<InventoryManager>();
                DontDestroyOnLoad(go);
            }
            return Instance;
        }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public IReadOnlyList<ItemData> GetAllItems() => items;

        public bool HasItem(ItemData item)
        {
            if (item == null) return false;
            return items.Exists(i => i != null && i.id == item.id);
        }

        public bool HasItem(string itemID)
        {
            if (string.IsNullOrEmpty(itemID)) return false;
            return items.Exists(i => i != null && i.id == itemID);
        }

        public bool AddItem(ItemData item)
        {
            if (item == null || HasItem(item)) return false;

            items.Add(item);

            // Synchroniser avec GameState
            var state = GameState.Ensure();
            if (item.itemType == ItemType.Key && item.id.Contains("secret"))
            {
                state.hasSecretKey = true;
            }
            state.cluesFound.Add(item.id);

            // Audio authentique (pincement de corde de luth / Oud ou tintement laiton)
            TunisianAudioService.PlayItemDiscoverySound();

            OnItemAdded?.Invoke(item);
            Debug.Log($"[Ennejma] Objet ajouté à l'inventaire : {item.nameFR} ({item.nameAR})");
            return true;
        }

        public bool RemoveItem(ItemData item)
        {
            if (item == null) return false;
            int idx = items.FindIndex(i => i != null && i.id == item.id);
            if (idx >= 0)
            {
                var removed = items[idx];
                items.RemoveAt(idx);
                OnItemRemoved?.Invoke(removed);
                return true;
            }
            return false;
        }
    }
}
