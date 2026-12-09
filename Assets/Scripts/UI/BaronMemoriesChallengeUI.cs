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

        private bool isOpen;
        private bool challengeSolved;
        private int currentIndex;
        private int wrongAttemptsOnCurrent;
        private string answerInput = "";
        private string feedbackMessage = "";
        private bool feedbackIsSuccess;
        private Action onSolvedCallback;

        private FirstPersonController cachedPlayerController;
        private CursorLockMode prevLockMode;
        private bool prevCursorVisible;

        private Texture2D backdropTex;
        private Texture2D cardTex;
        private Texture2D goldLineTex;
        private Texture2D inputBgTex;
        private Texture2D btnTex;
        private Texture2D btnHoverTex;

        private GUIStyle titleStyle;
        private GUIStyle subtitleStyle;
        private GUIStyle progressStyle;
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
            feedbackMessage = "";
            feedbackIsSuccess = false;
            answerInput = "";

            if (GameState.Ensure().unlockedPuzzles.Contains("cinq_memoires_baron"))
            {
                challengeSolved = true;
                currentIndex = riddles.Length - 1;
            }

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

            // Fond assombri
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), backdropTex);

            float cardW = Mathf.Min(760f, Screen.width - 60f);
            float cardH = Mathf.Min(540f, Screen.height - 60f);
            float x = (Screen.width - cardW) * 0.5f;
            float y = (Screen.height - cardH) * 0.5f;

            GUI.DrawTexture(new Rect(x - 3f, y - 3f, cardW + 6f, cardH + 6f), goldLineTex);
            GUI.DrawTexture(new Rect(x, y, cardW, cardH), cardTex);

            float pad = 42f;
            float innerW = cardW - pad * 2f;
            float curY = y + 26f;

            GUI.Label(new Rect(x + pad, curY, innerW, 24f),
                "ENNEJMA EZZAHRA  ·  ÉPREUVE FINALE", progressStyle);
            curY += 24f;

            GUI.Label(new Rect(x + pad, curY, innerW, 38f),
                "Les cinq mémoires du Baron", titleStyle);
            curY += 40f;

            GUI.DrawTexture(new Rect(x + pad + 80f, curY, innerW - 160f, 2f), goldLineTex);
            curY += 16f;

            if (challengeSolved)
            {
                GUI.Label(new Rect(x + pad, curY + 20f, innerW, 30f),
                    "Énigmes résolues  ·  5 / 5", subtitleStyle);

                GUI.Label(new Rect(x + pad, curY + 70f, innerW, 120f),
                    "Les cinq mémoires du Baron sont désormais réunies.\n\n" +
                    "Le coffret scellé près des marches du palais vient de s'ouvrir : approchez-vous pour y recueillir la clé d'Ennejma Ezzahra.",
                    questionStyle);

                if (GUI.Button(new Rect(x + cardW * 0.5f - 110f, y + cardH - 80f, 220f, 44f), "Refermer", btnStyle))
                {
                    Close();
                }
                return;
            }

            var spec = riddles[currentIndex];

            GUI.Label(new Rect(x + pad, curY, innerW, 24f),
                $"Énigme  {currentIndex + 1} / {riddles.Length}   —   {spec.discoveryRef}", progressStyle);
            curY += 28f;

            GUI.Label(new Rect(x + pad, curY, innerW, 28f),
                spec.title, subtitleStyle);
            curY += 36f;

            GUI.Label(new Rect(x + pad, curY, innerW, 95f),
                spec.question, questionStyle);
            curY += 102f;

            if (wrongAttemptsOnCurrent >= 2)
            {
                GUI.Label(new Rect(x + pad, curY, innerW, 44f),
                    spec.hint, hintStyle);
                curY += 48f;
            }
            else
            {
                curY += 20f;
            }

            // Champ de saisie
            GUI.SetNextControlName("BaronAnswerField");
            Rect inputRect = new Rect(x + pad, curY, innerW - 165f, 42f);
            GUI.DrawTexture(new Rect(inputRect.x - 1f, inputRect.y - 1f, inputRect.width + 2f, inputRect.height + 2f), goldLineTex);
            GUI.DrawTexture(inputRect, inputBgTex);
            answerInput = GUI.TextField(inputRect, answerInput, 80, inputStyle);

            Rect submitRect = new Rect(x + pad + innerW - 150f, curY, 150f, 42f);
            if (GUI.Button(submitRect, "Valider", btnStyle))
            {
                ValidateCurrentAnswer();
            }
            curY += 54f;

            if (!string.IsNullOrEmpty(feedbackMessage))
            {
                feedbackStyle.normal.textColor = feedbackIsSuccess
                    ? new Color(0.14f, 0.42f, 0.18f)
                    : new Color(0.62f, 0.16f, 0.14f);
                GUI.Label(new Rect(x + pad, curY, innerW, 52f), feedbackMessage, feedbackStyle);
            }

            // Pied de carte
            GUI.Label(new Rect(x + pad, y + cardH - 58f, innerW - 130f, 34f),
                "Appuyez sur Échap pour fermer et consulter vos découvertes ou votre carnet [J].",
                footerStyle);

            if (GUI.Button(new Rect(x + cardW - pad - 115f, y + cardH - 58f, 115f, 34f), "Fermer", btnStyle))
            {
                Close();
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

                if (currentIndex + 1 < riddles.Length)
                {
                    currentIndex++;
                    feedbackMessage = $"Juste ! Une mémoire du Baron s'éclaire ({currentIndex} / {riddles.Length}).";
                }
                else
                {
                    challengeSolved = true;
                    feedbackMessage = "Les cinq mémoires du Baron sont réunies !";
                    GameState.Ensure().unlockedPuzzles.Add("cinq_memoires_baron");
                    onSolvedCallback?.Invoke();
                }
            }
            else
            {
                wrongAttemptsOnCurrent++;
                feedbackIsSuccess = false;
                feedbackMessage = wrongAttemptsOnCurrent >= 2
                    ? "Ce souvenir semble encore incomplet... Un indice vient d'apparaître ci-dessus."
                    : "Ce souvenir semble encore incomplet... Relisez vos découvertes ou votre carnet avant de répondre à nouveau.";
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

            backdropTex = MakeTex(new Color(0.05f, 0.04f, 0.03f, 0.72f));
            cardTex     = MakeTex(new Color(0.96f, 0.92f, 0.82f, 0.98f));
            goldLineTex = MakeTex(new Color(0.76f, 0.59f, 0.23f, 1f));
            inputBgTex  = MakeTex(new Color(0.99f, 0.97f, 0.92f, 1f));
            btnTex      = MakeTex(new Color(0.24f, 0.16f, 0.10f, 1f));
            btnHoverTex = MakeTex(new Color(0.35f, 0.24f, 0.14f, 1f));

            Color ink = new Color(0.16f, 0.11f, 0.07f);
            Color muted = new Color(0.42f, 0.31f, 0.20f);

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

        static Texture2D MakeTex(Color c)
        {
            var t = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            t.SetPixel(0, 0, c);
            t.Apply();
            return t;
        }
    }
}
