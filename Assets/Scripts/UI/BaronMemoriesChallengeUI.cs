using System;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Interface du défi final « Les cinq mémoires du Baron ».
    /// Présente séquentiellement 5 énigmes liées aux 5 découvertes extérieures,
    /// avec validation tolérante (casse, accents, ponctuation) et indices progressifs.
    /// </summary>
    public class BaronMemoriesChallengeUI : MonoBehaviour
    {
        public static BaronMemoriesChallengeUI Instance { get; private set; }
        public static bool IsOpen => Instance != null && Instance.isOpen;

        struct RiddleSpec
        {
            public string title;
            public string discoveryRef;
            public string question;
            public string hint;
            public string[] acceptedAnswers;
        }

        private readonly RiddleSpec[] riddles =
        {
            new RiddleSpec
            {
                title = "Mémoire I — La demeure du rêve",
                discoveryRef = "Découverte I · Une demeure née d'un rêve",
                question = "Quel nom porte ce palais édifié par Rodolphe d'Erlanger entre 1912 et 1922, dont le nom signifie « L'Étoile Resplendissante » ?",
                hint = "Indice : Observez la première découverte près de la façade. Son nom arabe comporte deux mots commençant par E.",
                acceptedAnswers = new[]
                {
                    "ennejma ezzahra", "ennejmaezzahra", "nejma ezzahra",
                    "ennejma", "etoile resplendissante"
                }
            },
            new RiddleSpec
            {
                title = "Mémoire II — Le rivage et l'horizon",
                discoveryRef = "Découverte II · Là où le regard rencontre la mer",
                question = "Sur les hauteurs de quel village blanc et bleu, tourné vers le golfe de Tunis et la Méditerranée, le Baron s'est-il installé en 1911 ?",
                hint = "Indice : Trois mots célèbres de la côte tunisienne, évoqués face au panorama marin.",
                acceptedAnswers = new[]
                {
                    "sidi bou said", "sidibousaid", "sidi bousaid"
                }
            },
            new RiddleSpec
            {
                title = "Mémoire III — Le regard de l'artiste",
                discoveryRef = "Découverte III · À travers les yeux du Baron",
                question = "Avant d'être bâtisseur et musicologue, quel art majeur Rodolphe d'Erlanger pratiquait-il sur son chevalet face aux paysages tunisiens ?",
                hint = "Indice : Pensez au chevalet, à la palette et aux pinceaux découverts sur la terrasse.",
                acceptedAnswers = new[]
                {
                    "peinture", "peindre", "tableau", "tableaux",
                    "toile", "toiles", "aquarelle", "art pictural"
                }
            },
            new RiddleSpec
            {
                title = "Mémoire IV — La mémoire des pierres bleues",
                discoveryRef = "Découverte IV · La mémoire des pierres bleues",
                question = "Quel patrimoine façonné de façades blanches, de portes cloutées et de fenêtres bleues incarne la mémoire collective du village ?",
                hint = "Indice : Il s'agit de l'architecture traditionnelle de Sidi Bou Saïd (ou de ses portes bleues) observée dans le carnet d'esquisses.",
                acceptedAnswers = new[]
                {
                    "architecture", "architecture de sidi bou said", "architecture traditionnelle",
                    "patrimoine", "patrimoine architectural",
                    "porte", "portes", "porte bleue", "portes bleues", "portes traditionnelles",
                    "pierres bleues", "memoire des pierres bleues", "blanc et bleu"
                }
            },
            new RiddleSpec
            {
                title = "Mémoire V — Les parfums du jardin",
                discoveryRef = "Découverte V · Les parfums du jardin",
                question = "Parmi les quatre essences du jardin — romarin, thym, jasmin et myrte — laquelle déploie des fleurs blanches étoilées au parfum doux à la tombée du jour ?",
                hint = "Indice : Ses petites fleurs blanches en étoile parfument traditionnellement les soirées tunisiennes (en 6 lettres, commençant par J).",
                acceptedAnswers = new[]
                {
                    "jasmin", "fleur de jasmin", "jasminum", "jasminum officinale"
                }
            }
        };

        public const int RequiredCorrectAnswers = 3;

        private bool isOpen;
        private bool challengeSolved;
        private int currentIndex;
        private int correctCount;
        private readonly bool[] questionSolved = new bool[5];
        private int wrongAttemptsOnCurrent;
        private string answerInput = "";
        private string feedbackMessage = "";
        private bool feedbackIsSuccess;
        private Action onSolvedCallback;

        private FirstPersonController cachedPlayerController;
        private CursorLockMode prevLockMode;
        private bool prevCursorVisible;

        private float openAnim;
        private float questionFade = 1f;
        private float feedbackFlash;
        private bool  focusInputNextFrame;

        private Texture2D backdropTex;
        private Texture2D cardTex;
        private Texture2D questionBoxTex;
        private Texture2D goldLineTex;
        private Texture2D blueLineTex;
        private Texture2D sealDoneTex;
        private Texture2D sealActiveTex;
        private Texture2D sealPendingTex;
        private Texture2D feedbackOkBgTex;
        private Texture2D feedbackErrBgTex;
        private Texture2D inputBgTex;
        private Texture2D btnTex;
        private Texture2D btnHoverTex;

        private GUIStyle titleStyle;
        private GUIStyle subtitleStyle;
        private GUIStyle progressStyle;
        private GUIStyle sealLabelStyle;
        private GUIStyle questionStyle;
        private GUIStyle hintStyle;
        private GUIStyle feedbackStyle;
        private GUIStyle inputStyle;
        private GUIStyle btnStyle;
        private GUIStyle footerStyle;

        public static BaronMemoriesChallengeUI Ensure()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("BaronMemoriesChallengeUI");
            DontDestroyOnLoad(go);
            Instance = go.AddComponent<BaronMemoriesChallengeUI>();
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
        }

        public void Open(Action onSolved)
        {
            if (isOpen) return;
            onSolvedCallback = onSolved;
            isOpen = true;
            openAnim = 0f;
            questionFade = 1f;
            feedbackFlash = 0f;
            focusInputNextFrame = true;
            feedbackMessage = "";
            feedbackIsSuccess = false;
            answerInput = "";

            if (GameState.Ensure().unlockedPuzzles.Contains("cinq_memoires_baron"))
            {
                challengeSolved = true;
                currentIndex = riddles.Length - 1;
            }

            TunisianAudioService.PlayBookOpenSound();

            cachedPlayerController = FindObjectOfType<FirstPersonController>();
            if (cachedPlayerController != null)
                cachedPlayerController.enabled = false;

            prevLockMode = Cursor.lockState;
            prevCursorVisible = Cursor.visible;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void Close()
        {
            if (!isOpen) return;
            isOpen = false;

            if (cachedPlayerController != null)
                cachedPlayerController.enabled = true;

            Cursor.lockState = prevLockMode;
            Cursor.visible = prevCursorVisible;
        }

        void Update()
        {
            if (!isOpen) return;
            openAnim = Mathf.MoveTowards(openAnim, 1f, Time.deltaTime * 3.4f);
            questionFade = Mathf.MoveTowards(questionFade, 1f, Time.deltaTime * 2.8f);
            if (feedbackFlash > 0f)
                feedbackFlash = Mathf.MoveTowards(feedbackFlash, 0f, Time.deltaTime * 1.4f);
        }

        void OnGUI()
        {
            if (!isOpen) return;
            EnsureAssets();

            Event ev = Event.current;
            if (ev.type == EventType.KeyDown)
            {
                if (ev.keyCode == KeyCode.Escape)
                {
                    Close();
                    ev.Use();
                    return;
                }
                if ((ev.keyCode == KeyCode.Return || ev.keyCode == KeyCode.KeypadEnter) && !challengeSolved)
                {
                    ValidateCurrentAnswer();
                    ev.Use();
                }
            }

            float smoothOpen = Mathf.SmoothStep(0f, 1f, openAnim);
            var oldGuiColor = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, smoothOpen);

            // Fond assombri chaleureux
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), backdropTex);

            float cardW = Mathf.Min(800f, Screen.width - 60f);
            float cardH = Mathf.Min(600f, Screen.height - 50f);
            float x = (Screen.width - cardW) * 0.5f;
            float y = (Screen.height - cardH) * 0.5f + (1f - smoothOpen) * 26f;

            // Double encadrement doré et liseré andalou bleu de Sidi Bou Saïd
            GUI.DrawTexture(new Rect(x - 4f, y - 4f, cardW + 8f, cardH + 8f), goldLineTex);
            GUI.DrawTexture(new Rect(x - 1f, y - 1f, cardW + 2f, cardH + 2f), blueLineTex);
            GUI.DrawTexture(new Rect(x, y, cardW, cardH), cardTex);

            // Coins ornementaux dorés
            DrawCornerOrnaments(x, y, cardW, cardH);

            float pad = 44f;
            float innerW = cardW - pad * 2f;
            float curY = y + 24f;

            GUI.Label(new Rect(x + pad, curY, innerW, 22f),
                "ENNEJMA EZZAHRA  ·  MANUSCRIT DE L'ÉPREUVE FINALE", progressStyle);
            curY += 24f;

            GUI.Label(new Rect(x + pad, curY, innerW, 38f),
                "Les cinq mémoires du Baron", titleStyle);
            curY += 42f;

            // 5 sceaux andalous de progression
            DrawMemorySeals(x + pad, curY, innerW);
            curY += 36f;

            GUI.DrawTexture(new Rect(x + pad + 60f, curY, innerW - 120f, 2f), goldLineTex);
            curY += 16f;

            if (challengeSolved)
            {
                GUI.Label(new Rect(x + pad, curY + 14f, innerW, 30f),
                    $"✦  Mémoires validées  ·  {Mathf.Max(correctCount, RequiredCorrectAnswers)} / {riddles.Length}  ✦", subtitleStyle);

                Rect solvedBox = new Rect(x + pad, curY + 56f, innerW, 148f);
                GUI.DrawTexture(solvedBox, questionBoxTex);
                GUI.DrawTexture(new Rect(solvedBox.x, solvedBox.y, 4f, solvedBox.height), goldLineTex);
                GUI.Label(new Rect(solvedBox.x + 18f, solvedBox.y + 16f, solvedBox.width - 32f, solvedBox.height - 28f),
                    "Vous avez suffisamment percé les secrets du Baron pour obtenir la clé.\n\n" +
                    "Le coffret de cèdre scellé près des marches du palais vient de s'ouvrir dans une lueur dorée.\n" +
                    "Approchez-vous du coffret et saisissez la clé pour déverrouiller les portes d'Ennejma Ezzahra.",
                    questionStyle);

                if (GUI.Button(new Rect(x + cardW * 0.5f - 120f, y + cardH - 76f, 240f, 44f), "Rejoindre le coffret", btnStyle))
                {
                    Close();
                }
                GUI.color = oldGuiColor;
                return;
            }

            var spec = riddles[currentIndex];
            float qAlpha = Mathf.SmoothStep(0f, 1f, questionFade) * smoothOpen;
            GUI.color = new Color(1f, 1f, 1f, qAlpha);

            GUI.Label(new Rect(x + pad, curY, innerW, 22f),
                $"Bonnes réponses : {correctCount} / {riddles.Length} ({RequiredCorrectAnswers} requises)   —   Question {currentIndex + 1} / {riddles.Length}", progressStyle);
            curY += 26f;

            GUI.Label(new Rect(x + pad, curY, innerW, 28f),
                spec.title, subtitleStyle);
            curY += 34f;

            // Cartouche parchemin pour la question avec liseré bleu andalou
            Rect qBox = new Rect(x + pad, curY, innerW, 98f);
            GUI.DrawTexture(new Rect(qBox.x - 1f, qBox.y - 1f, qBox.width + 2f, qBox.height + 2f), goldLineTex);
            GUI.DrawTexture(qBox, questionBoxTex);
            GUI.DrawTexture(new Rect(qBox.x, qBox.y, 4f, qBox.height), blueLineTex);
            GUI.Label(new Rect(qBox.x + 16f, qBox.y + 12f, qBox.width - 28f, qBox.height - 20f),
                spec.question, questionStyle);
            curY += 108f;

            if (wrongAttemptsOnCurrent >= 2)
            {
                GUI.Label(new Rect(x + pad, curY, innerW, 42f),
                    spec.hint, hintStyle);
                curY += 46f;
            }
            else
            {
                curY += 14f;
            }

            GUI.color = oldGuiColor;
            GUI.color = new Color(1f, 1f, 1f, smoothOpen);

            // Champ de saisie mis en valeur
            GUI.SetNextControlName("BaronAnswerField");
            Rect inputRect = new Rect(x + pad, curY, innerW - 170f, 44f);
            GUI.DrawTexture(new Rect(inputRect.x - 2f, inputRect.y - 2f, inputRect.width + 4f, inputRect.height + 4f), goldLineTex);
            GUI.DrawTexture(inputRect, inputBgTex);
            answerInput = GUI.TextField(inputRect, answerInput, 80, inputStyle);

            if (focusInputNextFrame && Event.current.type == EventType.Repaint)
            {
                GUI.FocusControl("BaronAnswerField");
                focusInputNextFrame = false;
            }

            Rect submitRect = new Rect(x + pad + innerW - 154f, curY, 154f, 44f);
            if (GUI.Button(submitRect, "Sceller la réponse", btnStyle))
            {
                ValidateCurrentAnswer();
            }
            curY += 56f;

            if (!string.IsNullOrEmpty(feedbackMessage))
            {
                Rect fbRect = new Rect(x + pad, curY, innerW, 46f);
                GUI.DrawTexture(fbRect, feedbackIsSuccess ? feedbackOkBgTex : feedbackErrBgTex);
                feedbackStyle.normal.textColor = feedbackIsSuccess
                    ? new Color(0.11f, 0.36f, 0.16f)
                    : new Color(0.56f, 0.14f, 0.12f);
                GUI.Label(new Rect(fbRect.x + 12f, fbRect.y + 6f, fbRect.width - 24f, fbRect.height - 10f),
                    feedbackMessage, feedbackStyle);
            }

            // Pied de carte
            GUI.Label(new Rect(x + pad, y + cardH - 54f, innerW - 295f, 34f),
                "Entrée pour valider · Échap pour consulter vos découvertes [J].",
                footerStyle);

            if (GUI.Button(new Rect(x + cardW - pad - 280f, y + cardH - 54f, 150f, 34f), "Question suivante →", btnStyle))
            {
                wrongAttemptsOnCurrent = 0;
                answerInput = "";
                feedbackMessage = "";
                focusInputNextFrame = true;
                AdvanceToNextUnsolvedQuestion();
            }

            if (GUI.Button(new Rect(x + cardW - pad - 120f, y + cardH - 54f, 120f, 34f), "Fermer", btnStyle))
            {
                Close();
            }

            GUI.color = oldGuiColor;
        }

        void DrawCornerOrnaments(float x, float y, float w, float h)
        {
            float s = 12f;
            float m = 10f;
            GUI.DrawTexture(new Rect(x + m, y + m, s, 2f), goldLineTex);
            GUI.DrawTexture(new Rect(x + m, y + m, 2f, s), goldLineTex);
            GUI.DrawTexture(new Rect(x + w - m - s, y + m, s, 2f), goldLineTex);
            GUI.DrawTexture(new Rect(x + w - m - 2f, y + m, 2f, s), goldLineTex);
            GUI.DrawTexture(new Rect(x + m, y + h - m - 2f, s, 2f), goldLineTex);
            GUI.DrawTexture(new Rect(x + m, y + h - m - s, 2f, s), goldLineTex);
            GUI.DrawTexture(new Rect(x + w - m - s, y + h - m - 2f, s, 2f), goldLineTex);
            GUI.DrawTexture(new Rect(x + w - m - 2f, y + h - m - s, 2f, s), goldLineTex);
        }

        void DrawMemorySeals(float startX, float y, float width)
        {
            string[] numerals = { "I", "II", "III", "IV", "V" };
            float sealSize = 28f;
            float spacing = (width - numerals.Length * sealSize) / (numerals.Length + 1);

            for (int i = 0; i < numerals.Length; i++)
            {
                float sx = startX + spacing * (i + 1) + i * sealSize;
                bool done = questionSolved[i];
                bool active = !challengeSolved && i == currentIndex;

                Texture2D tex = done ? sealDoneTex : (active ? sealActiveTex : sealPendingTex);
                GUI.DrawTexture(new Rect(sx, y, sealSize, sealSize), tex);
                sealLabelStyle.normal.textColor = (done || active)
                    ? new Color(0.98f, 0.95f, 0.86f)
                    : new Color(0.45f, 0.36f, 0.25f);
                GUI.Label(new Rect(sx, y, sealSize, sealSize), numerals[i], sealLabelStyle);
            }
        }

        void ValidateCurrentAnswer()
        {
            string normalized = NormalizeAnswer(answerInput);
            if (string.IsNullOrEmpty(normalized))
            {
                feedbackIsSuccess = false;
                feedbackMessage = "Inscrivez votre réponse avant de valider.";
                return;
            }

            var spec = riddles[currentIndex];
            bool matched = false;
            foreach (string candidate in spec.acceptedAnswers)
            {
                if (normalized == NormalizeAnswer(candidate))
                {
                    matched = true;
                    break;
                }
            }

            if (matched)
            {
                wrongAttemptsOnCurrent = 0;
                answerInput = "";
                feedbackIsSuccess = true;
                feedbackFlash = 1f;
                focusInputNextFrame = true;

                if (!questionSolved[currentIndex])
                {
                    questionSolved[currentIndex] = true;
                    correctCount++;
                }

                if (correctCount >= RequiredCorrectAnswers)
                {
                    if (!challengeSolved)
                    {
                        challengeSolved = true;
                        TunisianAudioService.PlayItemDiscoverySound();
                        feedbackMessage = $"Bravo ({correctCount} / {riddles.Length}) ! La clé d'Ennejma Ezzahra est révélée.";
                        GameState.Ensure().unlockedPuzzles.Add("cinq_memoires_baron");
                        onSolvedCallback?.Invoke();
                    }
                }
                else
                {
                    AdvanceToNextUnsolvedQuestion();
                    TunisianAudioService.PlayNotebookUnlockSound();
                    feedbackMessage = $"Juste ! Bonnes réponses : {correctCount} / {riddles.Length} ({RequiredCorrectAnswers} requises).";
                }
            }
            else
            {
                wrongAttemptsOnCurrent++;
                feedbackIsSuccess = false;
                feedbackFlash = 1f;
                focusInputNextFrame = true;
                feedbackMessage = wrongAttemptsOnCurrent >= 2
                    ? "Ce souvenir semble encore incomplet... Un indice vient d'apparaître ci-dessus (ou passez à la question suivante)."
                    : "Ce souvenir semble encore incomplet... Réessayez ou passez à la question suivante.";
            }
        }

        void AdvanceToNextUnsolvedQuestion()
        {
            for (int offset = 1; offset <= riddles.Length; offset++)
            {
                int candidate = (currentIndex + offset) % riddles.Length;
                if (!questionSolved[candidate])
                {
                    currentIndex = candidate;
                    questionFade = 0f;
                    return;
                }
            }
        }

        public static string NormalizeAnswer(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return string.Empty;

            string decomposed = raw.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(decomposed.Length);
            bool lastSpace = false;

            foreach (char c in decomposed)
            {
                var cat = CharUnicodeInfo.GetUnicodeCategory(c);
                if (cat == UnicodeCategory.NonSpacingMark) continue;

                if (char.IsLetterOrDigit(c))
                {
                    sb.Append(c);
                    lastSpace = false;
                }
                else if (!lastSpace)
                {
                    sb.Append(' ');
                    lastSpace = true;
                }
            }

            string cleaned = sb.ToString().Trim();
            string[] prefixes = { "l ", "le ", "la ", "les ", "un ", "une ", "des ", "du ", "de la ", "d " };
            foreach (string prefix in prefixes)
            {
                if (cleaned.StartsWith(prefix, StringComparison.Ordinal))
                {
                    cleaned = cleaned.Substring(prefix.Length).Trim();
                    break;
                }
            }

            return cleaned;
        }

        void EnsureAssets()
        {
            if (backdropTex != null) return;

            backdropTex     = MakeTex(new Color(0.05f, 0.04f, 0.03f, 0.76f));
            cardTex         = CreateParchmentTexture();
            questionBoxTex  = MakeTex(new Color(0.99f, 0.96f, 0.89f, 0.95f));
            goldLineTex     = MakeTex(new Color(0.78f, 0.60f, 0.22f, 1f));
            blueLineTex     = MakeTex(new Color(0.11f, 0.31f, 0.56f, 1f));
            sealDoneTex     = MakeTex(new Color(0.76f, 0.57f, 0.19f, 1f));
            sealActiveTex   = MakeTex(new Color(0.12f, 0.34f, 0.60f, 1f));
            sealPendingTex  = MakeTex(new Color(0.86f, 0.80f, 0.68f, 1f));
            feedbackOkBgTex = MakeTex(new Color(0.84f, 0.93f, 0.84f, 0.92f));
            feedbackErrBgTex= MakeTex(new Color(0.95f, 0.85f, 0.83f, 0.92f));
            inputBgTex      = MakeTex(new Color(0.99f, 0.98f, 0.94f, 1f));
            btnTex          = MakeTex(new Color(0.22f, 0.14f, 0.09f, 1f));
            btnHoverTex     = MakeTex(new Color(0.34f, 0.22f, 0.13f, 1f));

            Color ink = new Color(0.16f, 0.11f, 0.07f);
            Color muted = new Color(0.42f, 0.31f, 0.20f);

            sealLabelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 26,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            titleStyle.normal.textColor = ink;

            subtitleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            };
            subtitleStyle.normal.textColor = new Color(0.48f, 0.30f, 0.12f);

            progressStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            progressStyle.normal.textColor = muted;

            questionStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 17,
                wordWrap = true,
                alignment = TextAnchor.UpperLeft
            };
            questionStyle.normal.textColor = ink;

            hintStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                fontStyle = FontStyle.Italic,
                wordWrap = true,
                alignment = TextAnchor.UpperLeft
            };
            hintStyle.normal.textColor = new Color(0.20f, 0.34f, 0.52f);

            feedbackStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 15,
                fontStyle = FontStyle.Bold,
                wordWrap = true,
                alignment = TextAnchor.UpperLeft
            };

            inputStyle = new GUIStyle(GUI.skin.textField)
            {
                fontSize = 17,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(12, 12, 8, 8)
            };
            inputStyle.normal.background = null;
            inputStyle.focused.background = null;
            inputStyle.normal.textColor = ink;
            inputStyle.focused.textColor = ink;

            btnStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 15,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            btnStyle.normal.background = btnTex;
            btnStyle.hover.background = btnHoverTex;
            btnStyle.normal.textColor = new Color(0.96f, 0.92f, 0.82f);
            btnStyle.hover.textColor = Color.white;

            footerStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                fontStyle = FontStyle.Italic,
                wordWrap = true,
                alignment = TextAnchor.MiddleLeft
            };
            footerStyle.normal.textColor = muted;
        }

        static Texture2D CreateParchmentTexture()
        {
            const int W = 128, H = 128;
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var cols = new Color[W * H];
            Color center = new Color(0.96f, 0.92f, 0.82f, 0.98f);
            Color edge   = new Color(0.89f, 0.82f, 0.69f, 0.98f);
            for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                float nx = (x / (float)(W - 1)) * 2f - 1f;
                float ny = (y / (float)(H - 1)) * 2f - 1f;
                float vig = Mathf.Clamp01((nx * nx + ny * ny) * 0.45f);
                float grain = (((x * 37 + y * 91) % 13) - 6) * 0.002f;
                Color c = Color.Lerp(center, edge, vig);
                c.r = Mathf.Clamp01(c.r + grain);
                c.g = Mathf.Clamp01(c.g + grain);
                c.b = Mathf.Clamp01(c.b + grain);
                cols[y * W + x] = c;
            }
            t.SetPixels(cols);
            t.Apply();
            return t;
        }

        static Texture2D MakeTex(Color c)
        {
            var t = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            t.SetPixel(0, 0, c);
            t.Apply();
            return t;
        }
    }
}
