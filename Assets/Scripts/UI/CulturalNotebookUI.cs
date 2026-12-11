using System.Collections.Generic;
using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Interface du Carnet de Découverte Culturelle (دفتر الاكتشافات الثقافية).
    /// Présentation inspirée d'un carnet d'artiste et d'archéologue orientaliste.
    /// Bilingue français / arabe, avec inventaire des clés et anecdotes "Le saviez-vous ?".
    /// </summary>
    public class CulturalNotebookUI : MonoBehaviour
    {
        public static CulturalNotebookUI Instance { get; private set; }

        public bool isOpen { get; private set; }

        int selectedCategoryIndex = 0;
        int selectedEntryIndex = 0;
        Vector2 scrollList;
        Vector2 scrollContent;

        // Notification toast
        string toastMessage;
        float toastHideAt;

        FirstPersonController playerController;

        readonly string[] categoriesFR = { "🏛️ Architecture", "🎵 Musique & Malouf", "📜 Histoire & Palais", "🌸 Traditions" };
        readonly string[] categoriesAR = { "🏛️ العمارة والحرف", "🎵 الموسيقى والمالوف", "📜 التاريخ والقصور", "🌸 التقاليد والتراث" };

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        void Start()
        {
            // S'abonner aux déblocages pour afficher une notification
            CulturalNotebook.Ensure().OnEntryUnlocked += entry =>
            {
                ShowToast($"✨ Nouvelle découverte culturelle débloquée !\n<b>{entry.titleFR}</b> ({entry.titleAR})");
            };

            InventoryManager.Ensure().OnItemAdded += item =>
            {
                ShowToast($"🗝️ Objet recueilli : <b>{item.nameFR}</b> ({item.nameAR})");
            };
        }

        void Update()
        {
            if (InputBridge.NotebookPressed())
            {
                Toggle();
            }
            else if (isOpen && InputBridge.EscapePressed())
            {
                Close();
            }
        }

        string[] categoriesArabesAffichees;
        string[] CategoriesArabesAffichees()
        {
            if (categoriesArabesAffichees == null)
            {
                categoriesArabesAffichees = new string[categoriesAR.Length];
                for (int i = 0; i < categoriesAR.Length; i++) categoriesArabesAffichees[i] = TexteArabe.Affiche(categoriesAR[i]);
            }
            return categoriesArabesAffichees;
        }

        public void ShowToast(string message, float duration = 4.5f)
        {
            toastMessage = message;
            toastHideAt = Time.time + duration;
        }

        public void Toggle()
        {
            if (isOpen) Close();
            else Open();
        }

        public void Open()
        {
            isOpen = true;
            if (playerController == null) playerController = FindAnyObjectByType<FirstPersonController>();
            if (playerController != null)
            {
                playerController.canMove = false;
                playerController.canLook = false;
                playerController.SetCursorLocked(false);
            }
        }

        public void Close()
        {
            isOpen = false;
            if (playerController == null) playerController = FindAnyObjectByType<FirstPersonController>();
            if (playerController != null)
            {
                playerController.canMove = true;
                playerController.canLook = true;
                playerController.SetCursorLocked(true);
            }
        }

        void OnGUI()
        {
            DrawToast();

            if (!isOpen)
            {
                DrawHUDHint();
                return;
            }

            DrawNotebookWindow();
        }

        void DrawHUDHint()
        {
            if (Cursor.lockState != CursorLockMode.Locked) return;

            // Petit rappel discret en haut à droite
            GUI.Label(new Rect(Screen.width - 260f, 15f, 245f, 28f),
                TexteArabe.Affiche("<b>[J] Carnet Culturel (دفتر الاكتشافات)</b>"),
                new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleRight,
                    fontSize = 13,
                    richText = true,
                    normal = { textColor = new Color(1f, 1f, 1f, 0.75f) }
                });
        }

        void DrawToast()
        {
            if (Time.time > toastHideAt || string.IsNullOrEmpty(toastMessage)) return;

            float w = 360f;
            float h = 64f;
            float x = Screen.width - w - 20f;
            float y = 50f;

            var oldBg = GUI.backgroundColor;
            GUI.backgroundColor = new Color(0.08f, 0.28f, 0.48f, 0.95f);
            GUI.Box(new Rect(x, y, w, h), "");

            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                richText = true,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                normal = { textColor = new Color(1f, 0.95f, 0.85f) }
            };
            GUI.Label(new Rect(x + 10, y + 6, w - 20, h - 12), TexteArabe.Affiche(toastMessage), style);
            GUI.backgroundColor = oldBg;
        }

        void DrawNotebookWindow()
        {
            float w = Mathf.Min(960f, Screen.width - 40f);
            float h = Mathf.Min(620f, Screen.height - 40f);
            float x = (Screen.width - w) * 0.5f;
            float y = (Screen.height - h) * 0.5f;

            var oldBg = GUI.backgroundColor;

            // Arrière-plan ornemental arabo-andalou avec les vraies textures
            AndalusianTheme.DrawAndalusianBox(new Rect(x, y, w, h), "", "");

            GUILayout.BeginArea(new Rect(x + 20, y + 20, w - 40, h - 35));

            // EN-TÊTE DU CARNET
            GUILayout.BeginHorizontal();
            GUILayout.Label(TexteArabe.Affiche("<b><size=22><color=#F5D061>CARNET DE DÉCOUVERTE CULTURELLE</color></size></b>\n<size=16><color=#CAD5E2>دفتر الاكتشافات التراثية — قصر النجمة الزاهرة</color></size>"), GUI.skin.label);
            GUILayout.FlexibleSpace();

            // Bouton de langue
            var nb = CulturalNotebook.Ensure();
            string langText = nb.CurrentLanguage == NotebookLanguage.French ? "Langue: 🇫🇷 Français (انقر للعربية)" : "اللغة: 🇹🇳 العربية (Cliquer pour Français)";
            if (GUILayout.Button(TexteArabe.Affiche(langText), GUILayout.Width(230), GUILayout.Height(36)))
            {
                nb.ToggleLanguage();
            }

            if (GUILayout.Button("Fermer [X]", GUILayout.Width(90), GUILayout.Height(36)))
            {
                Close();
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(10);

            // ONGLETS DES CATÉGORIES
            string[] catNames = nb.CurrentLanguage == NotebookLanguage.French ? categoriesFR : CategoriesArabesAffichees();
            selectedCategoryIndex = GUILayout.Toolbar(selectedCategoryIndex, catNames, GUILayout.Height(34));

            GUILayout.Space(12);

            // CORPS DU CARNET (2 COLONNES)
            GUILayout.BeginHorizontal();

            // COLONNE GAUCHE : LISTE DES DÉCOUVERTES DANS LA CATÉGORIE
            CulturalCategory activeCat = (CulturalCategory)selectedCategoryIndex;
            var entries = GetEntriesForCategory(activeCat);

            GUILayout.BeginVertical(GUI.skin.box, GUILayout.Width(w * 0.35f));
            GUILayout.Label($"<b>Découvertes ({entries.Count})</b>", GUI.skin.label);
            scrollList = GUILayout.BeginScrollView(scrollList);

            if (entries.Count == 0)
            {
                GUILayout.Space(30);
                GUILayout.Label("<color=#8899A6><i>Aucune découverte dans cette catégorie pour l'instant.\nExplorez le domaine et résolvez les énigmes !</i></color>", GUI.skin.label);
            }
            else
            {
                for (int i = 0; i < entries.Count; i++)
                {
                    var e = entries[i];
                    string itemTitle = nb.CurrentLanguage == NotebookLanguage.French ? e.titleFR : e.titleAR;
                    bool isSelected = i == selectedEntryIndex;

                    GUI.backgroundColor = isSelected ? new Color(0.95f, 0.78f, 0.25f, 0.9f) : new Color(0.18f, 0.25f, 0.35f, 0.8f);
                    if (GUILayout.Button(TexteArabe.Affiche(itemTitle), GUILayout.Height(38)))
                    {
                        selectedEntryIndex = i;
                    }
                }
                GUI.backgroundColor = oldBg;
            }
            GUILayout.EndScrollView();
            GUILayout.EndVertical();

            // COLONNE DROITE : FICHE DÉTAILLÉE DE L'ÉLÉMENT
            GUILayout.BeginVertical(GUI.skin.box);
            scrollContent = GUILayout.BeginScrollView(scrollContent);

            if (entries.Count > 0 && selectedEntryIndex < entries.Count)
            {
                var cur = entries[selectedEntryIndex];
                string t = nb.CurrentLanguage == NotebookLanguage.French ? cur.titleFR : cur.titleAR;
                string st = nb.CurrentLanguage == NotebookLanguage.French ? cur.subtitleFR : cur.subtitleAR;
                string hist = nb.CurrentLanguage == NotebookLanguage.French ? cur.historicalTextFR : cur.historicalTextAR;
                string didYou = nb.CurrentLanguage == NotebookLanguage.French ? cur.didYouKnowFR : cur.didYouKnowAR;

                GUILayout.Label($"<b><size=20><color=#8B2500>{TexteArabe.Affiche(t)}</color></size></b>", GUI.skin.label);
                GUILayout.Label($"<i><size=14><color=#123424>{TexteArabe.Affiche(st)}</color></size></i>", GUI.skin.label);
                GUILayout.Space(8);

                if (TexteArabe.ContientArabe(hist))
                    TexteArabe.Label(hist, new GUIStyle(GUI.skin.label) { fontSize = 15, normal = { textColor = new Color(0.17f, 0.12f, 0.07f) } });
                else
                    GUILayout.Label($"<size=15><color=#2C1E12>{hist}</color></size>", new GUIStyle(GUI.skin.label) { wordWrap = true, richText = true, fontSize = 15 });

                GUILayout.Space(14);

                // Cadre doré en parchemin enluminé "Le saviez-vous ?"
                GUI.backgroundColor = new Color(0.95f, 0.90f, 0.78f, 0.95f);
                GUILayout.BeginVertical(GUI.skin.box);
                string didHeader = nb.CurrentLanguage == NotebookLanguage.French ? "💡 LE SAVIEZ-VOUS ?" : "💡 هل تعلم ؟";
                GUILayout.Label($"<b><color=#8B2500>{TexteArabe.Affiche(didHeader)}</color></b>", GUI.skin.label);
                if (TexteArabe.ContientArabe(didYou))
                    TexteArabe.Label(didYou, new GUIStyle(GUI.skin.label) { fontSize = 14, normal = { textColor = new Color(0.17f, 0.12f, 0.07f) } });
                else
                    GUILayout.Label($"<size=14><color=#2C1E12>{didYou}</color></size>", new GUIStyle(GUI.skin.label) { wordWrap = true, richText = true });
                GUILayout.EndVertical();
                GUI.backgroundColor = oldBg;
            }
            else
            {
                GUILayout.FlexibleSpace();
                GUILayout.Label("<size=16><color=#CAD5E2>Sélectionnez un élément découvert ou continuez l'exploration.</color></size>", GUI.skin.label);
                GUILayout.FlexibleSpace();
            }

            GUILayout.EndScrollView();
            GUILayout.EndVertical();

            GUILayout.EndHorizontal();

            // BANDEAU BAS : INVENTAIRE ACTIF DES CLÉS ET AMULETTES
            GUILayout.Space(10);
            DrawBottomInventoryStrip();

            GUILayout.EndArea();
        }

        void DrawBottomInventoryStrip()
        {
            var inv = InventoryManager.Ensure();
            var allItems = inv.GetAllItems();

            GUILayout.BeginHorizontal(GUI.skin.box, GUILayout.Height(42));
            GUILayout.Label("<b>Inventaire :</b>", GUILayout.Width(90));

            if (allItems.Count == 0)
            {
                GUILayout.Label("<i><color=#8899A6>Aucun objet ou clé dans votre sacoche.</color></i>");
            }
            else
            {
                foreach (var item in allItems)
                {
                    string iconTag = item.itemType == ItemType.Key ? "🗝️" : (item.itemType == ItemType.Talisman ? "🧿" : "📜");
                    GUILayout.Box($"<b>{iconTag} {item.nameFR}</b>", GUILayout.Height(30));
                    GUILayout.Space(6);
                }
            }
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
        }

        List<CulturalEntryData> GetEntriesForCategory(CulturalCategory cat)
        {
            var list = new List<CulturalEntryData>();
            var all = CulturalNotebook.Ensure().GetUnlockedEntries();
            foreach (var e in all)
            {
                if (e != null && e.category == cat) list.Add(e);
            }
            return list;
        }
    }
}
