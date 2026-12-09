using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ennejma
{
    public enum NotebookLanguage
    {
        French,
        Arabic
    }

    /// <summary>
    /// Gestionnaire du Carnet de Découverte Culturelle d'Ennejma Ezzahra.
    /// Conserve les connaissances historiques, musicales et architecturales débloquées.
    /// </summary>
    public class CulturalNotebook : MonoBehaviour
    {
        public static CulturalNotebook Instance { get; private set; }

        public NotebookLanguage CurrentLanguage = NotebookLanguage.French;

        [Header("Fiches débloquées")]
        [SerializeField] private List<CulturalEntryData> unlockedEntries = new List<CulturalEntryData>();

        public event Action<CulturalEntryData> OnEntryUnlocked;
        public event Action<NotebookLanguage> OnLanguageChanged;

        public static CulturalNotebook Ensure()
        {
            if (Instance == null)
            {
                var go = new GameObject("CulturalNotebook");
                Instance = go.AddComponent<CulturalNotebook>();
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

        public IReadOnlyList<CulturalEntryData> GetUnlockedEntries() => unlockedEntries;

        public bool IsEntryUnlocked(string entryID)
        {
            if (string.IsNullOrEmpty(entryID)) return false;
            return unlockedEntries.Exists(e => e != null && e.entryID == entryID);
        }

        public bool UnlockEntry(CulturalEntryData entry)
        {
            if (entry == null || IsEntryUnlocked(entry.entryID)) return false;

            unlockedEntries.Add(entry);
            TunisianAudioService.PlayNotebookUnlockSound();

            OnEntryUnlocked?.Invoke(entry);
            Debug.Log($"[Ennejma] Nouvelle page débloquée dans le carnet : {entry.titleFR} / {entry.titleAR}");
            return true;
        }

        public void SetLanguage(NotebookLanguage lang)
        {
            CurrentLanguage = lang;
            OnLanguageChanged?.Invoke(lang);
        }

        public void ToggleLanguage()
        {
            SetLanguage(CurrentLanguage == NotebookLanguage.French ? NotebookLanguage.Arabic : NotebookLanguage.French);
        }
    }
}
