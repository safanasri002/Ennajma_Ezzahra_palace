using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Énigme interactive « La palette mystérieuse » dans la chambre de peinture (03_Etage_Chambres / Z6_Atelier_Baron).
    /// 1. Effet lumineux discret à l'approche de Palette_Peintre.
    /// 2. Lecture du parchemin ancien via FloatingDocumentPresenter.
    /// 3. Sélection de la combinaison de 4 couleurs dans l'ordre, avec retour visuel et sonore discret.
    /// 4. Ouverture progressive du compartiment secret (Boite_Couleurs) et révélation d'une note ancienne du Baron.
    /// </summary>
    public class MysteriousPaletteDiscovery : MonoBehaviour, IInteractable
    {
        public const string DiscoveryKey         = "decouverte_atelier_palette_mysterieuse";
        public const string MessageReadKey       = "decouverte_atelier_palette_message_lu";
        public const string PuzzleSolvedKey      = "decouverte_atelier_palette_enigme_resolue";
        public const string NoteCollectedKey     = "decouverte_atelier_palette_note_decouverte";
        public const string NoteNarrationKey     = "decouverte_atelier_palette_narration_jouee";

        private struct PigmentSpec
        {
            public string id;
            public string displayName;
            public string poeticHint;
            public Color  color;
            public Vector3 localOffsetOnPalette;
        }

        private static readonly PigmentSpec[] Pigments = new[]
        {
            new PigmentSpec
            {
                id = "bleu",
                displayName = "Bleu de Sidi Bou Saïd",
                poeticHint = "La mer et le ciel du promontoire",
                color = new Color(0.11f, 0.39f, 0.72f),
                localOffsetOnPalette = new Vector3(-0.28f, 0.8f, 0.22f)
            },
            new PigmentSpec
            {
                id = "ocre",
                displayName = "Ocre doré",
                poeticHint = "Les murailles baignées de soleil",
                color = new Color(0.78f, 0.54f, 0.20f),
                localOffsetOnPalette = new Vector3(0.02f, 0.8f, 0.28f)
            },
            new PigmentSpec
            {
                id = "vert",
                displayName = "Vert Zellige",
                poeticHint = "Les céramiques et jardins du palais",
                color = new Color(0.11f, 0.48f, 0.35f),
                localOffsetOnPalette = new Vector3(0.28f, 0.8f, 0.16f)
            },
            new PigmentSpec
            {
                id = "pourpre",
                displayName = "Pourpre d'atelier",
                poeticHint = "L'étoffe et le secret du peintre",
                color = new Color(0.54f, 0.14f, 0.22f),
                localOffsetOnPalette = new Vector3(0.26f, 0.8f, -0.18f)
            },
            new PigmentSpec
            {
                id = "ivoire",
                displayName = "Ivoire de chaux",
                poeticHint = "La blancheur des façades",
                color = new Color(0.91f, 0.87f, 0.77f),
                localOffsetOnPalette = new Vector3(-0.04f, 0.8f, -0.26f)
            },
            new PigmentSpec
            {
                id = "ombre",
                displayName = "Terre d'ombre",
                poeticHint = "Le bois ancien des boiseries",
                color = new Color(0.31f, 0.22f, 0.16f),
                localOffsetOnPalette = new Vector3(-0.28f, 0.8f, -0.12f)
            }
        };

        private static readonly string[] TargetSequence = { "bleu", "ocre", "vert", "pourpre" };

        [Header("Références de la scène")]
        [Tooltip("Objet Boite_Couleurs ou coffret servant de compartiment secret.")]
        public Transform secretCompartmentTarget;

        [Header("Paramètres d'approche et d'animation")]
        public float triggerRadius = 4.2f;
        public float compartmentOpenDuration = 1.45f;

        private Transform playerTransform;
        private Light     paletteGlowLight;
        private Light     compartmentGlowLight;
        private readonly List<Renderer> pigmentSpotRenderers = new List<Renderer>();
        private readonly List<int>      selectedIndices      = new List<int>();

        private DiscoveryDocumentSet   parchmentMessageSet;
        private FirstPersonController  playerController;
        private MysteriousPaletteNote  secretNoteInteractable;

        private bool   isPuzzleOpen;
        private bool   isSolved;
        private bool   compartmentOpened;
        private bool   errorState;
        private string feedbackMessage = "";
        private float  feedbackTimer;

        private Vector3    compartmentClosedLocalPos;
        private Quaternion compartmentClosedLocalRot;
        private bool       compartmentPoseCached;

        private GUIStyle titleStyle;
        private GUIStyle subtitleStyle;
        private GUIStyle bodyStyle;
        private GUIStyle slotStyle;
        private GUIStyle pigmentNameStyle;
        private GUIStyle pigmentHintStyle;
        private GUIStyle feedbackStyle;
        private GUIStyle buttonStyle;

        void Start()
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTransform = p.transform;

            ResolveSceneReferences();
            EnsurePaletteCollider();
            BuildVisualAccents();
            BuildParchmentMessage();
            BuildSecretNoteObject();
            RestorePersistedState();
        }

        void ResolveSceneReferences()
        {
            if (secretCompartmentTarget == null && transform.parent != null)
            {
                var sibling = transform.parent.Find("Boite_Couleurs");
                if (sibling != null) secretCompartmentTarget = sibling;
            }
            if (secretCompartmentTarget == null)
            {
                var found = GameObject.Find("Boite_Couleurs");
                if (found != null) secretCompartmentTarget = found.transform;
            }

            if (secretCompartmentTarget != null && !compartmentPoseCached)
            {
                compartmentClosedLocalPos = secretCompartmentTarget.localPosition;
                compartmentClosedLocalRot = secretCompartmentTarget.localRotation;
                compartmentPoseCached = true;
            }
        }

        void EnsurePaletteCollider()
        {
            if (GetComponentInChildren<Collider>() != null) return;

            var col = gameObject.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.center = new Vector3(0f, 3f, 0f);
            col.size = new Vector3(1.6f, 24f, 1.6f);
        }

        void BuildVisualAccents()
        {
            var lightGo = new GameObject("Palette_Lueur_Attirance");
            lightGo.transform.SetParent(transform, false);
            lightGo.transform.localPosition = new Vector3(0f, 35f, 0f);
            paletteGlowLight = lightGo.AddComponent<Light>();
            paletteGlowLight.type = LightType.Point;
            paletteGlowLight.color = new Color(1.0f, 0.84f, 0.48f);
            paletteGlowLight.range = 1.9f;
            paletteGlowLight.intensity = 0f;

            // Petites touches de pigments discrètes posées sur la palette existante
            for (int i = 0; i < Pigments.Length; i++)
            {
                var spot = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                spot.name = $"Pigment_{Pigments[i].id}";
                Destroy(spot.GetComponent<Collider>());
                spot.transform.SetParent(transform, false);
                spot.transform.localPosition = Pigments[i].localOffsetOnPalette;
                spot.transform.localScale = new Vector3(0.14f, 0.55f, 0.14f);

                var rend = spot.GetComponent<Renderer>();
                var mat = new Material(Shader.Find("Standard"));
                mat.color = Pigments[i].color;
                mat.SetFloat("_Glossiness", 0.55f);
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", Pigments[i].color * 0.08f);
                rend.material = mat;
                pigmentSpotRenderers.Add(rend);
            }
        }

        void BuildParchmentMessage()
        {
            parchmentMessageSet = new DiscoveryDocumentSet
            {
                discoveryId      = DiscoveryKey,
                collectionHeader = "ATELIER DU BARON  ·  LA PALETTE MYSTÉRIEUSE",
                sheets           = new List<HistoricalSheetSpec>
                {
                    new HistoricalSheetSpec
                    {
                        documentType = HistoricalDocumentType.Principal,
                        sheetNumber  = "08",
                        title        = "Lettre glissée sous la palette",
                        subtitle     = "À qui saura lire les couleurs d'Ennejma Ezzahra",
                        bodyText     =
                            "Mes pinceaux se sont tus, mais ces pigments gardent la trace de mon dernier secret.\n\n" +
                            "Pour ouvrir le coffret de couleurs scellé sur cette table, retrace dans l'ordre l'harmonie de mon palais, du promontoire jusqu'au cœur de l'atelier :\n\n" +
                            "« D'abord le Bleu profond de Sidi Bou Saïd qui épouse la mer,\n" +
                            "Puis l'Ocre doré des murailles baignées de soleil,\n" +
                            "Ensuite le Vert émeraude des zelliges du jardin,\n" +
                            "Et enfin le Pourpre de l'atelier où repose ma mémoire. »",
                        annotation   = "« Quatre touches de couleur, dans l'ordre du chemin, éveilleront le mécanisme ancien. »"
                    }
                }
            };
        }

        void BuildSecretNoteObject()
        {
            Transform anchorParent = secretCompartmentTarget != null && secretCompartmentTarget.parent != null
                ? secretCompartmentTarget.parent
                : transform.parent;

            Vector3 noteLocalPos = secretCompartmentTarget != null
                ? secretCompartmentTarget.localPosition + new Vector3(0f, 0.012f, 0f)
                : transform.localPosition + new Vector3(0.42f, 0.02f, 0.08f);

            var noteGo = new GameObject("Note_Secrete_Baron");
            noteGo.transform.SetParent(anchorParent, false);
            noteGo.transform.localPosition = noteLocalPos;
            noteGo.transform.localRotation = Quaternion.Euler(0f, -18f, 0f);

            // Parchemin ancien plié (visuel discret sur la table, révélé à l'ouverture du coffret)
            var sheet = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sheet.name = "Parchemin_Plie";
            Destroy(sheet.GetComponent<Collider>());
            sheet.transform.SetParent(noteGo.transform, false);
            sheet.transform.localScale = new Vector3(0.16f, 0.008f, 0.11f);
            var sheetMat = new Material(Shader.Find("Standard"));
            sheetMat.color = new Color(0.93f, 0.86f, 0.71f);
            sheetMat.EnableKeyword("_EMISSION");
            sheetMat.SetColor("_EmissionColor", new Color(0.35f, 0.28f, 0.12f));
            sheet.GetComponent<Renderer>().material = sheetMat;

            var seal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            seal.name = "Sceau_Cire";
            Destroy(seal.GetComponent<Collider>());
            seal.transform.SetParent(noteGo.transform, false);
            seal.transform.localPosition = new Vector3(0.03f, 0.006f, -0.02f);
            seal.transform.localScale = new Vector3(0.032f, 0.004f, 0.032f);
            var sealMat = new Material(Shader.Find("Standard"));
            sealMat.color = new Color(0.62f, 0.14f, 0.16f);
            seal.GetComponent<Renderer>().material = sealMat;

            var glowGo = new GameObject("Note_Lueur_Doree");
            glowGo.transform.SetParent(noteGo.transform, false);
            glowGo.transform.localPosition = new Vector3(0f, 0.18f, 0f);
            compartmentGlowLight = glowGo.AddComponent<Light>();
            compartmentGlowLight.type = LightType.Point;
            compartmentGlowLight.color = new Color(1.0f, 0.86f, 0.52f);
            compartmentGlowLight.range = 1.6f;
            compartmentGlowLight.intensity = 0f;

            var col = noteGo.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.center = new Vector3(0f, 0.04f, 0f);
            col.size = new Vector3(0.34f, 0.18f, 0.30f);

            secretNoteInteractable = noteGo.AddComponent<MysteriousPaletteNote>();
            secretNoteInteractable.SetUnlocked(false);
            noteGo.SetActive(false);
        }

        void RestorePersistedState()
        {
            var state = GameState.Ensure();
            if (state.cluesFound.Contains(PuzzleSolvedKey))
            {
                isSolved = true;
                compartmentOpened = true;
                if (secretCompartmentTarget != null)
                {
                    secretCompartmentTarget.localPosition = compartmentClosedLocalPos + new Vector3(0.16f, 0.01f, -0.14f);
                    secretCompartmentTarget.localRotation = compartmentClosedLocalRot * Quaternion.Euler(0f, 22f, -12f);
                }
                if (secretNoteInteractable != null)
                {
                    secretNoteInteractable.gameObject.SetActive(true);
                    secretNoteInteractable.SetUnlocked(true);
                }
                if (compartmentGlowLight != null)
                {
                    compartmentGlowLight.intensity = state.cluesFound.Contains(NoteCollectedKey) ? 0.35f : 1.15f;
                }
            }
        }

        void Update()
        {
            if (paletteGlowLight != null)
            {
                bool attract = !isSolved && !isPuzzleOpen && !FloatingDocumentPresenter.IsOpen && playerTransform != null
                    && Vector3.Distance(playerTransform.position, transform.position) <= triggerRadius;

                float targetIntensity = attract
                    ? 0.85f + Mathf.Sin(Time.time * 2.4f) * 0.35f
                    : 0f;
                paletteGlowLight.intensity = Mathf.MoveTowards(paletteGlowLight.intensity, targetIntensity, Time.deltaTime * 2.5f);
            }

            if (feedbackTimer > 0f)
            {
                feedbackTimer -= Time.deltaTime;
                if (feedbackTimer <= 0f && !isSolved)
                {
                    errorState = false;
                }
            }

            if (isPuzzleOpen && InputBridge.EscapePressed())
            {
                CloseColorPuzzle();
            }
        }

        public string GetInteractionPrompt()
        {
            if (isSolved) return "Relire le parchemin de la palette";
            return GameState.Ensure().cluesFound.Contains(MessageReadKey)
                ? "Composer l'harmonie des couleurs"
                : "Examiner la palette mystérieuse";
        }

        public bool CanInteract() => !FloatingDocumentPresenter.IsOpen && !isPuzzleOpen;

        public void Interact(PlayerInteractor interactor)
        {
            if (!CanInteract()) return;

            if (isSolved || !GameState.Ensure().cluesFound.Contains(MessageReadKey))
            {
                OpenParchmentMessage(openPuzzleAfterClose: !isSolved);
            }
            else
            {
                OpenColorPuzzle();
            }
        }

        void OpenParchmentMessage(bool openPuzzleAfterClose)
        {
            TunisianAudioService.PlayBookOpenSound();
            FloatingDocumentPresenter.Ensure().Open(parchmentMessageSet, () =>
            {
                GameState.Ensure().cluesFound.Add(MessageReadKey);
                if (openPuzzleAfterClose && !isSolved)
                {
                    OpenColorPuzzle();
                }
            });
        }

        void OpenColorPuzzle()
        {
            if (isSolved) return;

            isPuzzleOpen = true;
            if (playerController == null) playerController = FindAnyObjectByType<FirstPersonController>();
            if (playerController != null)
            {
                playerController.canMove = false;
                playerController.canLook = false;
                playerController.SetCursorLocked(false);
            }
        }

        void CloseColorPuzzle()
        {
            isPuzzleOpen = false;
            if (playerController == null) playerController = FindAnyObjectByType<FirstPersonController>();
            if (playerController != null)
            {
                playerController.canMove = true;
                playerController.canLook = true;
                playerController.SetCursorLocked(true);
            }
        }

        void SelectPigment(int index)
        {
            if (isSolved) return;

            // Si l'essai précédent était erroné, on repart proprement sur un nouvel essai sans perdre la progression
            if (errorState || selectedIndices.Count >= TargetSequence.Length)
            {
                selectedIndices.Clear();
                errorState = false;
                feedbackMessage = "";
            }

            selectedIndices.Add(index);
            TunisianAudioService.PlayItemDiscoverySound();
            Update3DPigmentHighlights();

            if (selectedIndices.Count == TargetSequence.Length)
            {
                ValidateSequence();
            }
        }

        void UndoLastPigment()
        {
            if (isSolved || selectedIndices.Count == 0) return;

            selectedIndices.RemoveAt(selectedIndices.Count - 1);
            errorState = false;
            feedbackMessage = "";
            TunisianAudioService.PlayItemDiscoverySound();
            Update3DPigmentHighlights();
        }

        void Update3DPigmentHighlights()
        {
            for (int i = 0; i < pigmentSpotRenderers.Count; i++)
            {
                if (pigmentSpotRenderers[i] == null) continue;
                bool active = selectedIndices.Contains(i);
                float boost = active ? 0.85f : 0.08f;
                pigmentSpotRenderers[i].material.SetColor("_EmissionColor", Pigments[i].color * boost);
            }
        }

        void ValidateSequence()
        {
            bool matches = selectedIndices.Count == TargetSequence.Length;
            for (int i = 0; i < TargetSequence.Length && matches; i++)
            {
                if (Pigments[selectedIndices[i]].id != TargetSequence[i])
                    matches = false;
            }

            if (matches)
            {
                isSolved = true;
                errorState = false;
                GameState.Ensure().cluesFound.Add(PuzzleSolvedKey);
                feedbackMessage = "L'harmonie est juste… Un mécanisme ancien cède dans le coffret.";
                feedbackTimer = 4f;
                TunisianAudioService.PlayNotebookUnlockSound();
                StartCoroutine(SolveAndRevealRoutine());
            }
            else
            {
                errorState = true;
                feedbackMessage = "Ces teintes ne s'accordent pas encore… Laissez le parchemin guider votre main et réessayez.";
                feedbackTimer = 4.5f;
            }
        }

        IEnumerator SolveAndRevealRoutine()
        {
            yield return new WaitForSeconds(0.9f);
            CloseColorPuzzle();
            yield return StartCoroutine(OpenSecretCompartmentRoutine());
        }

        IEnumerator OpenSecretCompartmentRoutine()
        {
            if (compartmentOpened) yield break;
            compartmentOpened = true;

            TunisianAudioService.PlayDoorUnlockSound();

            if (secretNoteInteractable != null)
            {
                secretNoteInteractable.gameObject.SetActive(true);
            }

            Vector3 startPos = compartmentClosedLocalPos;
            Vector3 endPos   = compartmentClosedLocalPos + new Vector3(0.16f, 0.01f, -0.14f);
            Quaternion startRot = compartmentClosedLocalRot;
            Quaternion endRot   = compartmentClosedLocalRot * Quaternion.Euler(0f, 22f, -12f);

            float elapsed = 0f;
            while (elapsed < compartmentOpenDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / compartmentOpenDuration));

                if (secretCompartmentTarget != null)
                {
                    secretCompartmentTarget.localPosition = Vector3.Lerp(startPos, endPos, t);
                    secretCompartmentTarget.localRotation = Quaternion.Slerp(startRot, endRot, t);
                }
                if (compartmentGlowLight != null)
                {
                    compartmentGlowLight.intensity = Mathf.Lerp(0f, 1.35f, t);
                }

                yield return null;
            }

            if (secretNoteInteractable != null)
            {
                secretNoteInteractable.SetUnlocked(true);
            }
        }

        void OnGUI()
        {
            if (!isPuzzleOpen) return;

            EnsureStyles();

            float w = Mathf.Min(780f, Screen.width - 48f);
            float h = Mathf.Min(610f, Screen.height - 48f);
            float x = (Screen.width - w) * 0.5f;
            float y = (Screen.height - h) * 0.5f;

            // Voile discret pour la lisibilité VR
            var oldColor = GUI.color;
            GUI.color = new Color(0.03f, 0.04f, 0.06f, 0.62f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = oldColor;

            AndalusianTheme.DrawAndalusianParchment(
                new Rect(x, y, w, h),
                "LA PALETTE MYSTÉRIEUSE",
                "لوحة الألوان الغامضة");

            GUI.Label(new Rect(x + 28f, y + 66f, w - 56f, 26f),
                "<color=#5C3E22>Composez les quatre couleurs du palais dans l'ordre du parchemin</color>", subtitleStyle);

            // Séquence des 4 emplacements
            float slotW = 148f;
            float slotGap = 14f;
            float slotsTotalW = slotW * TargetSequence.Length + slotGap * (TargetSequence.Length - 1);
            float slotStartX = x + (w - slotsTotalW) * 0.5f;
            float slotY = y + 102f;

            for (int i = 0; i < TargetSequence.Length; i++)
            {
                Rect slotRect = new Rect(slotStartX + i * (slotW + slotGap), slotY, slotW, 66f);
                bool filled = i < selectedIndices.Count;
                Color bg = filled ? Pigments[selectedIndices[i]].color : new Color(0.86f, 0.80f, 0.68f, 0.75f);
                Color border = errorState ? new Color(0.68f, 0.16f, 0.16f) : AndalusianTheme.OrAndalou;

                DrawFramedRect(slotRect, bg, border);
                string label = filled
                    ? $"<color=#FFF8EC><b>{i + 1}.</b> {Pigments[selectedIndices[i]].displayName}</color>"
                    : $"<color=#6A5842>{i + 1}. · · ·</color>";
                GUI.Label(slotRect, label, slotStyle);
            }

            // Grille des 6 pigments (3 x 2) avec larges cibles lisibles en VR
            float cardW = (w - 96f) / 3f;
            float cardH = 104f;
            float gridStartX = x + 32f;
            float gridStartY = y + 190f;

            for (int i = 0; i < Pigments.Length; i++)
            {
                int col = i % 3;
                int row = i / 3;
                Rect cardRect = new Rect(gridStartX + col * (cardW + 16f), gridStartY + row * (cardH + 16f), cardW, cardH);

                bool isSelected = selectedIndices.Contains(i);
                Color cardBg = isSelected
                    ? new Color(0.97f, 0.92f, 0.80f)
                    : new Color(0.94f, 0.89f, 0.78f);

                DrawFramedRect(cardRect, cardBg, isSelected ? AndalusianTheme.BleuSidiBouSaid : AndalusianTheme.OrAndalou);

                // Pastille de pigment peinte
                Rect swatchRect = new Rect(cardRect.x + 14f, cardRect.y + 18f, 38f, 38f);
                var prev = GUI.color;
                GUI.color = Pigments[i].color;
                GUI.DrawTexture(swatchRect, Texture2D.whiteTexture);
                GUI.color = prev;

                GUI.Label(new Rect(cardRect.x + 62f, cardRect.y + 14f, cardRect.width - 72f, 36f),
                    $"<color=#2A1B0E><b>{Pigments[i].displayName}</b></color>", pigmentNameStyle);
                GUI.Label(new Rect(cardRect.x + 62f, cardRect.y + 48f, cardRect.width - 72f, 44f),
                    $"<color=#5D4A35><i>{Pigments[i].poeticHint}</i></color>", pigmentHintStyle);

                if (GUI.Button(cardRect, GUIContent.none, GUIStyle.none))
                {
                    SelectPigment(i);
                }
            }

            // Message de retour élégant
            if (!string.IsNullOrEmpty(feedbackMessage))
            {
                string colHex = isSolved ? "#1C6B43" : (errorState ? "#8C2222" : "#4A3520");
                GUI.Label(new Rect(x + 36f, y + h - 134f, w - 72f, 54f),
                    $"<color={colHex}><i>{feedbackMessage}</i></color>", feedbackStyle);
            }
            else
            {
                GUI.Label(new Rect(x + 36f, y + h - 134f, w - 72f, 54f),
                    "<color=#5D4A35><i>Choisissez chaque teinte dans l'ordre évoqué par la lettre du Baron.</i></color>", feedbackStyle);
            }

            // Actions sobres en bas du parchemin
            float btnY = y + h - 64f;
            float btnW = 205f;
            if (GUI.Button(new Rect(x + 36f, btnY, btnW, 42f), "Relire le parchemin", buttonStyle))
            {
                CloseColorPuzzle();
                OpenParchmentMessage(openPuzzleAfterClose: true);
            }

            if (GUI.Button(new Rect(x + (w - btnW) * 0.5f, btnY, btnW, 42f), "Retirer la dernière touche", buttonStyle))
            {
                UndoLastPigment();
            }

            if (GUI.Button(new Rect(x + w - btnW - 36f, btnY, btnW, 42f), "Refermer", buttonStyle))
            {
                CloseColorPuzzle();
            }
        }

        static void DrawFramedRect(Rect rect, Color fillColor, Color borderColor)
        {
            var prev = GUI.color;
            GUI.color = fillColor;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);

            float t = 2f;
            GUI.color = borderColor;
            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, t), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.x, rect.y + rect.height - t, rect.width, t), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.x, rect.y, t, rect.height), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.x + rect.width - t, rect.y, t, rect.height), Texture2D.whiteTexture);
            GUI.color = prev;
        }

        void EnsureStyles()
        {
            if (titleStyle != null) return;

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 25,
                fontStyle = FontStyle.Bold,
                richText = true,
                alignment = TextAnchor.MiddleCenter
            };
            subtitleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                fontStyle = FontStyle.Italic,
                richText = true,
                alignment = TextAnchor.MiddleCenter
            };
            bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                richText = true,
                wordWrap = true,
                alignment = TextAnchor.MiddleCenter
            };
            slotStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 15,
                richText = true,
                wordWrap = true,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(6, 6, 4, 4)
            };
            pigmentNameStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                richText = true,
                wordWrap = true,
                alignment = TextAnchor.UpperLeft
            };
            pigmentHintStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                richText = true,
                wordWrap = true,
                alignment = TextAnchor.UpperLeft
            };
            feedbackStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 17,
                richText = true,
                wordWrap = true,
                alignment = TextAnchor.MiddleCenter
            };
            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 16,
                fontStyle = FontStyle.Bold
            };
        }
    }

    /// <summary>
    /// Note ancienne révélée dans le compartiment secret après résolution de « La palette mystérieuse ».
    /// </summary>
    public class MysteriousPaletteNote : MonoBehaviour, IInteractable
    {
        private bool isUnlocked;
        private DiscoveryDocumentSet secretNoteSet;

        public void SetUnlocked(bool unlocked)
        {
            isUnlocked = unlocked;
            if (secretNoteSet == null) BuildNoteSet();
        }

        void BuildNoteSet()
        {
            secretNoteSet = new DiscoveryDocumentSet
            {
                discoveryId      = MysteriousPaletteDiscovery.DiscoveryKey,
                collectionHeader = "ATELIER DU BARON  ·  MÉMOIRE SECRÈTE",
                sheets           = new List<HistoricalSheetSpec>
                {
                    new HistoricalSheetSpec
                    {
                        documentType = HistoricalDocumentType.Manuscrite,
                        sheetNumber  = "08-A",
                        title        = "La lumière derrière les couleurs",
                        subtitle     = "Mémoire secrète de Rodolphe d'Erlanger",
                        bodyText     =
                            "Si tu lis ces lignes, c'est que tu as su retrouver l'accord juste que mes pinceaux tentaient de préserver.\n\n" +
                            "Face aux toiles de Sidi Bou Saïd, j'ai compris que la peinture et la musique obéissent à la même harmonie : quelques teintes choisies avec patience suffisent à ouvrir la mémoire d'un lieu.\n\n" +
                            "Garde ce souvenir : Ennejma Ezzahra n'est pas qu'un palais de pierre et de stuc, c'est une partition vivante où chaque couleur répond à une note.",
                        annotation   = "« Fragment de mémoire du Baron — Atelier de peinture d'Ennejma Ezzahra »"
                    }
                }
            };
        }

        public string GetInteractionPrompt() => "Lire la note secrète du Baron";

        public bool CanInteract() => isUnlocked && !FloatingDocumentPresenter.IsOpen;

        public void Interact(PlayerInteractor interactor)
        {
            if (!CanInteract()) return;
            if (secretNoteSet == null) BuildNoteSet();

            TunisianAudioService.PlayBookOpenSound();
            TriggerPaletteNoteNarrationOnce();

            FloatingDocumentPresenter.Ensure().Open(secretNoteSet, () =>
            {
                var state = GameState.Ensure();
                state.cluesFound.Add(MysteriousPaletteDiscovery.DiscoveryKey);
                if (state.cluesFound.Add(MysteriousPaletteDiscovery.NoteCollectedKey))
                {
                    UnlockNotebookMemory();
                }
            });
        }

        void TriggerPaletteNoteNarrationOnce()
        {
            var state = GameState.Ensure();
            if (!state.cluesFound.Add(MysteriousPaletteDiscovery.NoteNarrationKey)) return;

            var audioService = TunisianAudioService.Ensure();
            if (audioService.IsNarrationPlaying) return;

            AudioClip clip = Resources.Load<AudioClip>("Audio/Narration_Palette_Mysterieuse_Derja");
            if (clip != null)
            {
                audioService.PlayNarrationWithDucking(clip, 0.25f, 0.05f, 1.0f);
            }
        }

        void UnlockNotebookMemory()
        {
            var notebook = CulturalNotebook.Ensure();
            if (notebook.IsEntryUnlocked("atelier_palette_mysterieuse")) return;

            var entry = ScriptableObject.CreateInstance<CulturalEntryData>();
            entry.entryID = "atelier_palette_mysterieuse";
            entry.category = CulturalCategory.Histoire;
            entry.titleFR = "La palette mystérieuse — L'accord des couleurs";
            entry.titleAR = "لوحة الألوان الغامضة — انسجام الألوان";
            entry.subtitleFR = "Mémoire secrète de l'atelier du Baron";
            entry.subtitleAR = "ذكرى سرية من مرسم البارون";
            entry.historicalTextFR =
                "Dans l'atelier de peinture d'Ennejma Ezzahra, le baron Rodolphe d'Erlanger unissait son regard de peintre " +
                "à sa passion pour la musique arabe : bleu de Sidi Bou Saïd, ocre des murailles, vert des zelliges et pourpre de l'atelier.";
            entry.historicalTextAR =
                "في مرسم قصر النجمة الزاهرة، جمع البارون رودولف ديرلانجي بين نظرته كرسّام وشغفه بالموسيقى العربية.";

            notebook.UnlockEntry(entry);
        }
    }
}
