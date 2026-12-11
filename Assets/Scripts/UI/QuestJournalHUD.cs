using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ennejma
{
    [Serializable]
    public class QuestObjective
    {
        public string titleFR;
        public string titleAR;
        public string descriptionFR;
        public string descriptionAR;
        public string hintFR;
        public Vector3 targetPosition;
        public bool autoCompleteOnProximity;
        public float proximityDistance;
        public bool isCompleted;

        public QuestObjective(string tFR, string tAR, string dFR, string dAR, string hFR, Vector3 target, bool autoProximity = false, float proxDist = 3.8f)
        {
            titleFR = tFR;
            titleAR = tAR;
            descriptionFR = dFR;
            descriptionAR = dAR;
            hintFR = hFR;
            targetPosition = target;
            autoCompleteOnProximity = autoProximity;
            proximityDistance = proxDist;
            isCompleted = false;
        }
    }

    /// <summary>
    /// Système de Chasse au Trésor et Guidage du joueur à travers le Domaine d'Ennejma Ezzahra.
    /// Présente les objectifs sur authentique papier parchemin arabo-andalou.
    /// Inclut un mode Démonstration Académique pour la présentation au professeur.
    /// </summary>
    public class QuestJournalHUD : MonoBehaviour
    {
        public static QuestJournalHUD Instance { get; private set; }

        public int currentStepIndex = 0;
        public bool isJournalOpen = false;

        readonly List<QuestObjective> objectives = new List<QuestObjective>();

        FirstPersonController playerController;
        Transform playerTransform;

        float stepCompletedBannerUntil;
        string completedStepTitle;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeObjectives();
        }

        void Start()
        {
            var player = FindAnyObjectByType<FirstPersonController>();
            if (player != null)
            {
                playerController = player;
                playerTransform = player.transform;
            }
        }

        void InitializeObjectives()
        {
            objectives.Clear();

            // Étape 0 : Entrée & Livre Ancien de la Skifa
            objectives.Add(new QuestObjective(
                "L'Étoile Perdue : Le Livre Ancien",
                "النجمة المفقودة: الكتاب القديم",
                "Approchez-vous du livre ancien posé sur son lutrin dans la Skifa et appuyez sur [E] pour découvrir l'histoire et les secrets d'Ennejma Ezzahra.",
                "اقترب من الكتاب القديم تحت قبة السقيفة واضغط على [E] لاكتشاف قصة وأسرار النجمة المفقودة.",
                "Avancez sous la voûte de la skifa et ouvrez le livre ancien posé sur le lutrin.",
                new Vector3(0f, 0.96f, 6.2f),
                autoProximity: false
            ));

            // Étape 1 : 1ère Trace — La Géométrie dans la Pierre
            objectives.Add(new QuestObjective(
                "Première Trace : La Géométrie dans la Pierre",
                "الأثر الأول: الهندسة في الحجر",
                "Explorez la galerie aux 11 arcades du palais pour examiner les motifs géométriques et trouver la rosace à l'Étoile gravée dans la pierre.",
                "استكشف رواق الأقواس الرخامية وتأمل الزخارف الهندسية للعثور على النجمة المنقوشة في الحجر.",
                "Montez sous la galerie aux arcades et observez le mur près de la grande entrée.",
                new Vector3(-38.94f, 1.65f, 74.2f),
                autoProximity: false
            ));

            // Étape 2 : 2ème Trace — L'Ombre et la Lumière
            objectives.Add(new QuestObjective(
                "Deuxième Trace : L'Ombre et la Lumière",
                "الأثر الثاني: الظل والنور",
                "Rejoignez l'esplanade panoramique surplombant le Golfe de Tunis pour contempler la course de la lumière sur le domaine.",
                "توجه إلى الشرفة البانورامية المطلة على خليج تونس لتأمل التقاء النور والظلال فوق أرجاء القصر.",
                "Avancez jusqu'au balcon de marbre face à la mer.",
                new Vector3(4f, 1.2f, 76f),
                autoProximity: true,
                proxDist: 4.5f
            ));

            // Étape 3 : 3ème Trace — Les Mélodies Éternelles
            objectives.Add(new QuestObjective(
                "Troisième Trace : Les Mélodies Éternelles",
                "الأثر الثالث: الألحان الخالدة",
                "Descendez dans le Jardin Persan près de la vasque de marbre où résonne le souvenir du Malouf et des maîtres de la musique.",
                "انزل إلى الحديقة الفارسية قرب فسقية المرمر حيث تصدح ذاكرة المالوف ومقامات الموسيقى.",
                "La vasque octogonale se trouve au centre des carrés de bigaradiers.",
                new Vector3(-49f, 0.6f, 51.5f),
                autoProximity: true,
                proxDist: 4.5f
            ));

            // Étape 4 : 4ème Trace — La Mémoire de l'Étoile
            objectives.Add(new QuestObjective(
                "Quatrième Trace : La Mémoire de l'Étoile",
                "الأثر الرابع: ذاكرة النجمة",
                "Explorez le jardin pour découvrir le symbole de l'Étoile Vénus qui a donné son nom à Ennejma Ezzahra.",
                "استكشف أرجاء الحديقة لاكتشاف رمز كوكب الزهرة الذي استلهم منه قصر النجمة الزاهرة اسمه.",
                "Observez les abords du kiosque aux faïences andalouses.",
                new Vector3(-54.5f, 0.3f, 54.5f),
                autoProximity: true,
                proxDist: 4.5f
            ));

            // Étape 5 : Réunir les Traces — Le Portail du Palais
            objectives.Add(new QuestObjective(
                "Réunir les Traces : Le Portail du Palais",
                "جمع الآثار: بوابة القصر",
                "Montez sous la galerie aux 11 arcades de marbre et approchez-vous du grand portail sculpté pour pénétrer au cœur du palais.",
                "اصعد نحو رواق الأقواس الرخامية واقترب من البوابة الكبرى للاستعداد لدخول بهو القصر.",
                "La grande porte en bois clouté se trouve au centre de la galerie de marbre.",
                new Vector3(-39f, 0.6f, 78f),
                autoProximity: true,
                proxDist: 4.5f
            ));
        }

        void Update()
        {
            // Vérifier raccourci pour ouvrir/fermer le journal de quête (Tab ou N)
            if (InputBridge.QuestJournalPressed())
            {
                ToggleJournal();
            }
            else if (isJournalOpen && InputBridge.EscapePressed())
            {
                ToggleJournal();
            }

            // Vérification automatique de proximité pour les objectifs d'exploration
            CheckProximityObjectives();
        }

        void CheckProximityObjectives()
        {
            if (playerTransform == null)
            {
                var p = FindAnyObjectByType<FirstPersonController>();
                if (p != null) playerTransform = p.transform;
                if (playerTransform == null) return;
            }

            if (currentStepIndex >= objectives.Count) return;

            var cur = objectives[currentStepIndex];

            // Validation de proximité pour les étapes d'exploration automatique
            if (cur.autoCompleteOnProximity && cur.targetPosition != Vector3.zero)
            {
                float d = Vector3.Distance(playerTransform.position, cur.targetPosition);
                if (d <= cur.proximityDistance)
                {
                    CompleteCurrentStep();
                }
            }
        }

        public void CompleteCurrentStep()
        {
            if (currentStepIndex < objectives.Count)
            {
                objectives[currentStepIndex].isCompleted = true;
                completedStepTitle = objectives[currentStepIndex].titleFR;
                stepCompletedBannerUntil = Time.time + 4.5f;

                TunisianAudioService.PlayNotebookUnlockSound();

                currentStepIndex++;
                Debug.Log($"[Ennejma] Quête avancée à l'étape {currentStepIndex}");
            }
        }

        public void SetStep(int stepIndex)
        {
            if (stepIndex > currentStepIndex && stepIndex < objectives.Count)
            {
                for (int i = 0; i < stepIndex; i++) objectives[i].isCompleted = true;
                currentStepIndex = stepIndex;
                stepCompletedBannerUntil = Time.time + 4.0f;
                completedStepTitle = objectives[stepIndex - 1].titleFR;
            }
        }

        public void ToggleJournal()
        {
            isJournalOpen = !isJournalOpen;

            if (playerController == null) playerController = FindAnyObjectByType<FirstPersonController>();
            if (playerController != null)
            {
                playerController.canMove = !isJournalOpen;
                playerController.canLook = !isJournalOpen;
                playerController.SetCursorLocked(!isJournalOpen);
            }
        }

        void OnGUI()
        {
            DrawPermanentObjectiveBar();
            DrawStepCompletedBanner();

            if (isJournalOpen)
            {
                DrawQuestJournalModal();
            }
        }

        /// <summary>Bandeau supérieur permanent indiquant la mission et la distance.</summary>
        void DrawPermanentObjectiveBar()
        {
            if (Cursor.lockState != CursorLockMode.Locked && !isJournalOpen) return;
            if (currentStepIndex >= objectives.Count) return;
            // Les objectifs (et leurs distances) sont ceux du jardin : rien à afficher dans les autres scènes
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != PalaceExteriorGameplay.SceneExterieur) return;

            var cur = objectives[currentStepIndex];

            float w = Mathf.Min(760f, Screen.width - 40f);
            float h = 66f;
            float x = (Screen.width - w) * 0.5f;
            float y = 12f;

            AndalusianTheme.DrawAndalusianParchment(new Rect(x, y, w, h), "", "");

            var titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                richText = true,
                wordWrap = false,
                clipping = TextClipping.Clip,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(0.48f, 0.12f, 0.10f) } // Encre vermillon
            };

            var descStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                richText = true,
                wordWrap = true,
                clipping = TextClipping.Clip,
                alignment = TextAnchor.UpperCenter,
                normal = { textColor = new Color(0.18f, 0.12f, 0.08f) } // Encre sépia
            };

            // Marges de 36 px : les étoiles des coins du cadre ne chevauchent plus le texte. Pas de distance en mètres.
            float tx = x + 36f, tw = w - 72f;
            GUI.Label(new Rect(tx, y + 14f, tw, 20f), $"<b>{cur.titleFR}</b>", titleStyle);
            GUI.Label(new Rect(tx, y + 34f, tw, 28f), cur.descriptionFR, descStyle);
        }

        void DrawStepCompletedBanner()
        {
            if (Time.time > stepCompletedBannerUntil) return;

            float w = 520f;
            float h = 48f;
            float x = (Screen.width - w) * 0.5f;
            float y = 74f;

            var oldBg = GUI.backgroundColor;
            GUI.backgroundColor = new Color(0.12f, 0.45f, 0.28f, 0.96f);
            GUI.Box(new Rect(x, y, w, h), "");

            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 15,
                richText = true,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(1f, 0.96f, 0.85f) }
            };
            GUI.Label(new Rect(x, y, w, h), $"<b>✨ INDICE DÉCOUVERT : {completedStepTitle} !</b>", style);
            GUI.backgroundColor = oldBg;
        }

        void DrawQuestJournalModal()
        {
            float w = Mathf.Min(820f, Screen.width - 40f);
            float h = Mathf.Min(620f, Screen.height - 40f);
            float x = (Screen.width - w) * 0.5f;
            float y = (Screen.height - h) * 0.5f;

            AndalusianTheme.DrawAndalusianParchment(
                new Rect(x, y, w, h),
                "PARCHEMIN DU TRÉSOR — PALAIS ENNEJMA EZZAHRA",
                "مخطوطة البحث عن كنز النجمة الزاهرة — سيدي بوسعيد"
            );

            GUILayout.BeginArea(new Rect(x + 32, y + 62, w - 64, h - 86));

            var headerStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 15,
                richText = true,
                normal = { textColor = new Color(0.48f, 0.12f, 0.10f) }
            };
            GUILayout.Label("<b>Légende du Baron d'Erlanger : Le Secret de l'Étoile de Vénus</b>", headerStyle);
            
            var subStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                richText = true,
                wordWrap = true,
                normal = { textColor = new Color(0.22f, 0.16f, 0.10f) }
            };
            GUILayout.Label("<i>« Quatre reliques ouvrent le coffre secret : le jasmin des jardins, la vue sur l'horizon de Carthage, la clé cachée dans la vasque, et le coffre en cèdre sous les faïences. »</i>", subStyle);
            GUILayout.Space(8);

            // Liste des étapes de la Chasse au Trésor
            for (int i = 0; i < objectives.Count; i++)
            {
                var obj = objectives[i];
                bool isCurrent = i == currentStepIndex;

                var oldBg = GUI.backgroundColor;
                if (isCurrent)
                    GUI.backgroundColor = new Color(0.98f, 0.90f, 0.65f, 0.95f); // Dorure
                else if (obj.isCompleted)
                    GUI.backgroundColor = new Color(0.88f, 0.95f, 0.88f, 0.8f); // Vert succès
                else
                    GUI.backgroundColor = new Color(0.93f, 0.90f, 0.82f, 0.6f); // Parchemin neutre

                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.BeginHorizontal();

                string statusIcon = obj.isCompleted ? "<color=#185528>[✔ DÉCOUVERT]</color>" : (isCurrent ? "<color=#8B2500>[▶ EN COURS]</color>" : "<color=#887766>[ ]</color>");
                string colorTitle = obj.isCompleted ? "#185528" : (isCurrent ? "#8B2500" : "#554433");

                GUILayout.Label($"<b>{statusIcon} <color={colorTitle}>Étape {i + 1} : {obj.titleFR}</color></b>", GUI.skin.label);
                GUILayout.FlexibleSpace();
                GUILayout.Label($"<color={colorTitle}>{TexteArabe.Affiche(obj.titleAR)}</color>", GUI.skin.label);
                GUILayout.EndHorizontal();

                GUILayout.Label($"<size=12><color=#2A1E14>{obj.descriptionFR}</color></size>", new GUIStyle(GUI.skin.label) { wordWrap = true, richText = true });

                if (isCurrent && !string.IsNullOrEmpty(obj.hintFR))
                {
                    GUILayout.Label($"<b>💡 Indice :</b> <color=#0A3D28>{obj.hintFR}</color>", new GUIStyle(GUI.skin.label) { richText = true });
                }

                GUILayout.EndVertical();
                GUI.backgroundColor = oldBg;
                GUILayout.Space(2);
            }

            GUILayout.FlexibleSpace();

            // BARRE D'ACTIONS : Démo Professeur & Fermeture
            GUILayout.BeginHorizontal();

            // Bouton de démonstration pour le professeur
            var profBg = GUI.backgroundColor;
            GUI.backgroundColor = new Color(0.20f, 0.40f, 0.65f, 0.95f);
            if (GUILayout.Button("⏩ Démo Professeur : Valider l'étape en cours", GUILayout.Height(36), GUILayout.Width(340)))
            {
                CompleteCurrentStep();
            }
            GUI.backgroundColor = profBg;

            GUILayout.FlexibleSpace();

            if (GUILayout.Button("Fermer le Journal [Tab / Échap]", GUILayout.Height(36), GUILayout.Width(220)))
            {
                ToggleJournal();
            }

            GUILayout.EndHorizontal();

            GUILayout.EndArea();
        }
    }
}