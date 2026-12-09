using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Ennejma
{
    /// <summary>
    /// Fiche éditoriale immersive — « Première découverte : La façade du palais Ennejma Ezzahra ».
    /// Présentée comme une page précieuse d'un carnet historique du début du XXe siècle :
    /// papier ivoire patiné, bordures dorées fines, ornements arabo-andalous, photographie
    /// authentique de la façade et typographie aérée et parfaitement lisible.
    /// </summary>
    public class FacadeDiscoverySheetUI : MonoBehaviour
    {
        public static FacadeDiscoverySheetUI Instance { get; private set; }
        public static bool IsOpen { get; private set; }

        Canvas rootCanvas;
        CanvasGroup backdropGroup;
        CanvasGroup paperGroup;
        CanvasGroup ornamentGroup;
        CanvasGroup titleGroup;
        CanvasGroup bodyGroup;
        CanvasGroup glowGroup;

        FirstPersonController playerController;
        AudioSource uiAudio;
        Coroutine animRoutine;

        CulturalEntryData linkedEntry;
        System.Action onClosedCallback;

        Font serifFont;
        Font bodyFont;

        // Palette historique raffinée (ivoire, or ancien, brun foncé, bleu Sidi Bou Saïd, vert profond)
        static readonly Color ColIvory      = new Color(0.965f, 0.937f, 0.875f, 1f);
        static readonly Color ColGold       = new Color(0.66f,  0.50f,  0.18f,  1f);
        static readonly Color ColGoldSoft   = new Color(0.76f,  0.60f,  0.26f,  0.55f);
        static readonly Color ColDarkBrown  = new Color(0.16f,  0.10f,  0.06f,  1f);
        static readonly Color ColMutedBrown = new Color(0.36f,  0.27f,  0.18f,  1f);
        static readonly Color ColBlueSBS    = new Color(0.11f,  0.33f,  0.53f,  1f);
        static readonly Color ColDeepGreen  = new Color(0.12f,  0.34f,  0.24f,  1f);

        public static FacadeDiscoverySheetUI Ensure()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("FacadeDiscoverySheetUI");
            Instance = go.AddComponent<FacadeDiscoverySheetUI>();
            return Instance;
        }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            uiAudio = gameObject.AddComponent<AudioSource>();
            uiAudio.playOnAwake  = false;
            uiAudio.spatialBlend = 0f;

            LoadFonts();
            BuildUI();
            SetAllAlpha(0f);
            rootCanvas.gameObject.SetActive(false);
        }

        void Update()
        {
            if (!IsOpen) return;
            if (InputBridge.EscapePressed())
            {
                Close();
            }
        }

        void LoadFonts()
        {
            serifFont = Font.CreateDynamicFontFromOSFont(
                new[] { "Palatino Linotype", "Book Antiqua", "Georgia", "Times New Roman" }, 64);
            bodyFont = Font.CreateDynamicFontFromOSFont(
                new[] { "Segoe UI", "Calibri", "Arial", "Georgia" }, 44);

            if (serifFont == null) serifFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (bodyFont  == null) bodyFont  = serifFont;

            foreach (var f in new[] { serifFont, bodyFont })
            {
                if (f != null && f.material != null && f.material.mainTexture != null)
                {
                    f.material.mainTexture.anisoLevel = 8;
                    f.material.mainTexture.filterMode = FilterMode.Trilinear;
                }
            }
        }

        public void Open(CulturalEntryData entry = null, System.Action onClosed = null)
        {
            if (IsOpen) return;

            linkedEntry      = entry;
            onClosedCallback = onClosed;
            IsOpen           = true;

            if (playerController == null) playerController = FindAnyObjectByType<FirstPersonController>();
            if (playerController != null)
            {
                playerController.canMove = false;
                playerController.canLook = false;
                playerController.SetCursorLocked(false);
            }

            rootCanvas.gameObject.SetActive(true);
            if (animRoutine != null) StopCoroutine(animRoutine);
            animRoutine = StartCoroutine(AnimateOpen());
        }

        public void Close()
        {
            if (!IsOpen) return;
            IsOpen = false;

            if (uiAudio != null)
                uiAudio.PlayOneShot(TunisianAudioService.GetSinglePageFlipClip(), 0.35f);

            if (animRoutine != null) StopCoroutine(animRoutine);
            animRoutine = StartCoroutine(AnimateClose());
        }

        IEnumerator AnimateOpen()
        {
            SetAllAlpha(0f);

            // Son discret de papier ancien / ouverture de carnet
            if (uiAudio != null)
                uiAudio.PlayOneShot(TunisianAudioService.GetBookFloatLeatherClip(), 0.42f);

            float t = 0f;
            float total = 1.25f;
            bool chimePlayed = false;

            while (t < total)
            {
                t += Time.unscaledDeltaTime;
                backdropGroup.alpha = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.45f));
                paperGroup.alpha    = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.48f));
                glowGroup.alpha     = Mathf.Sin(Mathf.Clamp01(t / 1.15f) * Mathf.PI) * 0.65f;
                ornamentGroup.alpha = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.18f) / 0.45f));
                titleGroup.alpha    = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.32f) / 0.45f));
                bodyGroup.alpha     = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.52f) / 0.55f));

                if (t > 0.35f && !chimePlayed)
                {
                    chimePlayed = true;
                    if (uiAudio != null)
                        uiAudio.PlayOneShot(TunisianAudioService.GetFacadeDiscoveryChimeClip(), 0.32f);
                }
                yield return null;
            }

            backdropGroup.alpha = 1f;
            paperGroup.alpha    = 1f;
            ornamentGroup.alpha = 1f;
            titleGroup.alpha    = 1f;
            bodyGroup.alpha     = 1f;
            glowGroup.alpha     = 0f;
        }

        IEnumerator AnimateClose()
        {
            float startBack  = backdropGroup.alpha;
            float startPaper = paperGroup.alpha;
            float t = 0f;
            float dur = 0.42f;

            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float k = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / dur));
                backdropGroup.alpha = startBack * k;
                paperGroup.alpha    = startPaper * k;
                ornamentGroup.alpha = k;
                titleGroup.alpha    = k;
                bodyGroup.alpha     = k;
                yield return null;
            }

            SetAllAlpha(0f);
            rootCanvas.gameObject.SetActive(false);

            if (playerController == null) playerController = FindAnyObjectByType<FirstPersonController>();
            if (playerController != null)
            {
                playerController.canMove = true;
                playerController.canLook = true;
                playerController.SetCursorLocked(true);
            }

            if (linkedEntry != null)
                CulturalNotebook.Ensure().UnlockEntry(linkedEntry);

            onClosedCallback?.Invoke();
        }

        void SetAllAlpha(float a)
        {
            if (backdropGroup) backdropGroup.alpha = a;
            if (paperGroup)    paperGroup.alpha    = a;
            if (ornamentGroup) ornamentGroup.alpha = a;
            if (titleGroup)    titleGroup.alpha    = a;
            if (bodyGroup)     bodyGroup.alpha     = a;
            if (glowGroup)     glowGroup.alpha     = a;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  CONSTRUCTION DE LA PAGE ÉDITORIALE (UGUI HAUTE RÉSOLUTION)
        // ─────────────────────────────────────────────────────────────────────

        void BuildUI()
        {
            var canvasGo = new GameObject("Canvas_Fiche_Facade");
            canvasGo.transform.SetParent(transform, false);
            rootCanvas = canvasGo.AddComponent<Canvas>();
            rootCanvas.renderMode   = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = 120;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight  = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            // 1. Voile discret laissant le palais visible autour de la page
            var backGo = CreateUIObject("Backdrop", canvasGo.transform);
            StretchFull(backGo);
            var backImg = backGo.AddComponent<Image>();
            backImg.color = new Color(0.05f, 0.04f, 0.03f, 0.44f);
            backdropGroup = backGo.AddComponent<CanvasGroup>();

            // 2. Légère lueur dorée périphérique lors de l'apparition
            var glowGo = CreateUIObject("GoldenGlow", canvasGo.transform);
            var glowRt = glowGo.GetComponent<RectTransform>();
            glowRt.sizeDelta = new Vector2(1380f, 940f);
            var glowImg = glowGo.AddComponent<Image>();
            glowImg.sprite  = SpriteFromTexture(CreateRadialGlowTex(128));
            glowImg.color   = new Color(0.95f, 0.80f, 0.40f, 0.35f);
            glowImg.raycastTarget = false;
            glowGroup = glowGo.AddComponent<CanvasGroup>();

            // 3. Page de carnet ivoire (1240 x 840 px)
            var pageGo = CreateUIObject("Page_Carnet", canvasGo.transform);
            var pageRt = pageGo.GetComponent<RectTransform>();
            pageRt.sizeDelta = new Vector2(1240f, 840f);
            paperGroup = pageGo.AddComponent<CanvasGroup>();

            var pageBg = pageGo.AddComponent<Image>();
            var parchTex = Resources.Load<Texture2D>("Textures/Tex_Andalusian_Parchment");
            if (parchTex != null)
            {
                pageBg.sprite = SpriteFromTexture(parchTex);
                pageBg.type   = Image.Type.Simple;
                pageBg.color  = new Color(1.0f, 0.985f, 0.945f, 0.985f);
            }
            else
            {
                pageBg.color = ColIvory;
            }

            // Voile ivoire doux pour garantir une lisibilité parfaite
            var paperTint = CreateUIObject("IvoryWash", pageGo.transform);
            StretchFull(paperTint);
            var tintImg = paperTint.AddComponent<Image>();
            tintImg.color = new Color(0.97f, 0.945f, 0.89f, 0.52f);
            tintImg.raycastTarget = false;

            // 4. Ornements & bordures dorées
            var ornGo = CreateUIObject("Ornements", pageGo.transform);
            StretchFull(ornGo);
            ornamentGroup = ornGo.AddComponent<CanvasGroup>();
            BuildOrnaments(ornGo.transform);

            // 5. En-tête, titre et citation
            var titleContainer = CreateUIObject("Zone_Titres", pageGo.transform);
            var titleRt = titleContainer.GetComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0f, 1f);
            titleRt.anchorMax = new Vector2(1f, 1f);
            titleRt.pivot     = new Vector2(0.5f, 1f);
            titleRt.anchoredPosition = new Vector2(0f, -38f);
            titleRt.sizeDelta = new Vector2(-110f, 200f);
            titleGroup = titleContainer.AddComponent<CanvasGroup>();
            BuildHeaderAndTitle(titleContainer.transform);

            // 6. Contenu principal (Photographie à gauche + Récit à droite + Pied de page)
            var bodyContainer = CreateUIObject("Zone_Contenu", pageGo.transform);
            var bodyRt = bodyContainer.GetComponent<RectTransform>();
            bodyRt.anchorMin = Vector2.zero;
            bodyRt.anchorMax = Vector2.one;
            bodyRt.offsetMin = new Vector2(58f, 36f);
            bodyRt.offsetMax = new Vector2(-58f, -242f);
            bodyGroup = bodyContainer.AddComponent<CanvasGroup>();
            BuildBodyAndFooter(bodyContainer.transform);
        }

        void BuildOrnaments(Transform parent)
        {
            // Double bordure fine dorée
            AddBorderFrame(parent, 16f, 1.8f, ColGold);
            AddBorderFrame(parent, 23f, 1.0f, ColGoldSoft);

            // Coins arabo-andalous étoilés
            Sprite cornerSprite = SpriteFromTexture(CreateCornerFiligreeTex(64));
            Vector2[] anchors = {
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, 0f), new Vector2(1f, 0f)
            };
            Vector2[] offsets = {
                new Vector2(30f, -30f), new Vector2(-30f, -30f),
                new Vector2(30f,  30f), new Vector2(-30f,  30f)
            };
            float[] rots = { 0f, -90f, 90f, 180f };

            for (int i = 0; i < 4; i++)
            {
                var cGo = CreateUIObject($"Coin_{i}", parent);
                var rt  = cGo.GetComponent<RectTransform>();
                rt.anchorMin = anchors[i];
                rt.anchorMax = anchors[i];
                rt.pivot     = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = offsets[i];
                rt.sizeDelta = new Vector2(34f, 34f);
                rt.localEulerAngles = new Vector3(0f, 0f, rots[i]);
                var img = cGo.AddComponent<Image>();
                img.sprite = cornerSprite;
                img.color  = ColGold;
                img.raycastTarget = false;
            }
        }

        void BuildHeaderAndTitle(Transform parent)
        {
            // Ligne d'en-tête éditoriale
            var headerLeft = AddText(parent, "HeaderLeft", "ENNEJMA EZZAHRA · CARNET DE VISITE",
                14, FontStyle.Bold, ColGold, TextAnchor.UpperLeft, bodyFont);
            SetRect(headerLeft.rectTransform, new Vector2(0f, 1f), new Vector2(0.55f, 1f), new Vector2(0f, 0f), new Vector2(0f, 24f));

            var headerRight = AddText(parent, "HeaderRight", "PREMIÈRE DÉCOUVERTE — 01",
                14, FontStyle.Bold, ColBlueSBS, TextAnchor.UpperRight, bodyFont);
            SetRect(headerRight.rectTransform, new Vector2(0.45f, 1f), new Vector2(1f, 1f), new Vector2(0f, 0f), new Vector2(0f, 24f));

            // Filet séparateur fin sous l'en-tête
            AddHorizontalRule(parent, -28f, ColGoldSoft, 1f);

            // Titre principal
            var mainTitle = AddText(parent, "MainTitle", "Une demeure née d'un rêve",
                38, FontStyle.Bold, ColDarkBrown, TextAnchor.MiddleCenter, serifFont);
            SetRect(mainTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -60f), new Vector2(0f, 48f));

            // Sous-titre
            var subTitle = AddText(parent, "SubTitle", "Aux portes du palais",
                17, FontStyle.Italic, ColDeepGreen, TextAnchor.MiddleCenter, serifFont);
            SetRect(subTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -94f), new Vector2(0f, 26f));

            // Citation introductive aérée
            var quote = AddText(parent, "Quote",
                "« Certaines demeures sont construites pour être habitées. D'autres, pour traverser le temps... »",
                19, FontStyle.Italic, ColMutedBrown, TextAnchor.MiddleCenter, serifFont);
            SetRect(quote.rectTransform, new Vector2(0.06f, 1f), new Vector2(0.94f, 1f), new Vector2(0f, -138f), new Vector2(0f, 44f));

            AddHorizontalRule(parent, -184f, ColGoldSoft, 1f);
        }

        void BuildBodyAndFooter(Transform parent)
        {
            // ── COLONNE GAUCHE : PHOTOGRAPHIE AUTHENTIQUE DE LA FAÇADE (proportions préservées)
            var leftCol = CreateUIObject("Colonne_Photo", parent);
            var leftRt  = leftCol.GetComponent<RectTransform>();
            leftRt.anchorMin = new Vector2(0f, 0.14f);
            leftRt.anchorMax = new Vector2(0.47f, 1f);
            leftRt.offsetMin = new Vector2(0f, 8f);
            leftRt.offsetMax = new Vector2(-18f, -4f);

            var frameGo = CreateUIObject("Photo_Cadre", leftCol.transform);
            var frameRt = frameGo.GetComponent<RectTransform>();
            frameRt.anchorMin = new Vector2(0f, 0.10f);
            frameRt.anchorMax = new Vector2(1f, 0.96f);
            frameRt.offsetMin = Vector2.zero;
            frameRt.offsetMax = Vector2.zero;
            var frameBg = frameGo.AddComponent<Image>();
            frameBg.color = new Color(0.84f, 0.77f, 0.62f, 0.55f);

            var photoGo = CreateUIObject("Photo_Facade", frameGo.transform);
            var photoRt = photoGo.GetComponent<RectTransform>();
            photoRt.anchorMin = Vector2.zero;
            photoRt.anchorMax = Vector2.one;
            photoRt.offsetMin = new Vector2(6f, 6f);
            photoRt.offsetMax = new Vector2(-6f, -6f);

            var photoImg = photoGo.AddComponent<Image>();
            var tex = Resources.Load<Texture2D>("Textures/Photo_Facade_Ennejma_Ezzahra");
            if (tex != null)
            {
                photoImg.sprite         = SpriteFromTexture(tex);
                photoImg.preserveAspect = true; // Préserve strictement les proportions
                photoImg.color          = Color.white;
            }

            var caption = AddText(leftCol.transform, "PhotoCaption",
                "La façade extérieure et les ouvertures bleues d'Ennejma Ezzahra — Sidi Bou Saïd",
                13, FontStyle.Italic, ColMutedBrown, TextAnchor.UpperCenter, serifFont);
            SetRect(caption.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0.09f), Vector2.zero, Vector2.zero);

            // ── COLONNE DROITE : RÉCIT HISTORIQUE + ENCART 1912-1922 + DÉTAIL À OBSERVER
            var rightCol = CreateUIObject("Colonne_Recit", parent);
            var rightRt  = rightCol.GetComponent<RectTransform>();
            rightRt.anchorMin = new Vector2(0.49f, 0.14f);
            rightRt.anchorMax = new Vector2(1f, 1f);
            rightRt.offsetMin = new Vector2(12f, 4f);
            rightRt.offsetMax = Vector2.zero;

            var vLayout = rightCol.AddComponent<VerticalLayoutGroup>();
            vLayout.spacing               = 12f;
            vLayout.childControlWidth     = true;
            vLayout.childControlHeight    = false;
            vLayout.childForceExpandWidth = true;
            vLayout.childForceExpandHeight = false;

            string[] paragraphs = {
                "Au début du XXe siècle, un homme tombe sous le charme de Sidi Bou Saïd. Cet homme est le Baron Rodolphe d'Erlanger.",
                "Fasciné par la beauté du lieu et par les traditions artistiques de la région, il entreprend d'y faire construire une demeure qui reflète ses passions.",
                "Entre 1912 et 1922, pierre après pierre, prend forme Ennejma Ezzahra, un palais où se rencontrent élégance tunisienne et inspirations arabo-andalouses.",
                "Regardez attentivement sa façade : ses murs immaculés, ses ouvertures bleues et ses ornements racontent déjà une partie de son histoire."
            };

            for (int i = 0; i < paragraphs.Length; i++)
            {
                var p = AddText(rightCol.transform, $"Para_{i}", paragraphs[i],
                    16, FontStyle.Normal, ColDarkBrown, TextAnchor.UpperLeft, bodyFont);
                p.lineSpacing = 1.24f;
                var le = p.gameObject.AddComponent<LayoutElement>();
                le.preferredHeight = (i == 0 || i == 3) ? 44f : 56f;
            }

            // Encart mis en valeur : 1912 — 1922
            var dateBox = CreateUIObject("Encart_Dates", rightCol.transform);
            var dateLe  = dateBox.AddComponent<LayoutElement>();
            dateLe.preferredHeight = 58f;
            var dateBg = dateBox.AddComponent<Image>();
            dateBg.color = new Color(0.92f, 0.87f, 0.76f, 0.65f);
            AddBorderFrame(dateBox.transform, 0f, 1.2f, ColGoldSoft);

            var dateText = AddText(dateBox.transform, "DateLabel",
                "✦  <b>1912 — 1922</b>   ·   Période de construction du palais",
                17, FontStyle.Normal, ColBlueSBS, TextAnchor.MiddleCenter, serifFont);
            StretchFull(dateText.gameObject);

            // Section : UN DÉTAIL À OBSERVER
            var obsBox = CreateUIObject("Section_Observer", rightCol.transform);
            var obsLe  = obsBox.AddComponent<LayoutElement>();
            obsLe.preferredHeight = 76f;
            var obsLayout = obsBox.AddComponent<VerticalLayoutGroup>();
            obsLayout.spacing = 4f;
            obsLayout.childControlWidth  = true;
            obsLayout.childControlHeight = false;

            var obsHead = AddText(obsBox.transform, "ObsTitle", "UN DÉTAIL À OBSERVER",
                13, FontStyle.Bold, ColDeepGreen, TextAnchor.UpperLeft, bodyFont);
            obsHead.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;

            var obsBody = AddText(obsBox.transform, "ObsBody",
                "Observez les ouvertures bleues et les ornements de la façade. Chaque détail participe à l'identité du palais.",
                15, FontStyle.Italic, ColDarkBrown, TextAnchor.UpperLeft, serifFont);
            obsBody.lineSpacing = 1.2f;
            obsBody.gameObject.AddComponent<LayoutElement>().preferredHeight = 46f;

            // ── PIED DE PAGE : PENSÉE FINALE + INVITATION DISCRÈTE « Poursuivre votre promenade »
            var footer = CreateUIObject("Pied_De_Page", parent);
            var fRt = footer.GetComponent<RectTransform>();
            fRt.anchorMin = new Vector2(0f, 0f);
            fRt.anchorMax = new Vector2(1f, 0.13f);
            fRt.offsetMin = Vector2.zero;
            fRt.offsetMax = Vector2.zero;

            AddHorizontalRule(footer.transform, 64f, ColGoldSoft, 1f);

            var finalThought = AddText(footer.transform, "FinalThought",
                "« Le palais a encore bien des histoires à vous confier... »",
                16, FontStyle.Italic, ColMutedBrown, TextAnchor.MiddleLeft, serifFont);
            SetRect(finalThought.rectTransform, new Vector2(0f, 0f), new Vector2(0.62f, 0.85f), Vector2.zero, Vector2.zero);

            // Lien narratif discret (aucun gros bouton moderne « Fermer »)
            var closeBtnGo = CreateUIObject("Bouton_Poursuivre", footer.transform);
            SetRect(closeBtnGo.GetComponent<RectTransform>(), new Vector2(0.65f, 0.08f), new Vector2(1f, 0.82f), Vector2.zero, Vector2.zero);
            var closeBg = closeBtnGo.AddComponent<Image>();
            closeBg.color = new Color(0.88f, 0.81f, 0.66f, 0.35f);
            AddBorderFrame(closeBtnGo.transform, 0f, 1.0f, ColGoldSoft);

            var btn = closeBtnGo.AddComponent<Button>();
            var colors = btn.colors;
            colors.normalColor      = Color.white;
            colors.highlightedColor = new Color(1.0f, 0.96f, 0.86f, 1f);
            btn.colors = colors;
            btn.onClick.AddListener(Close);

            var closeLabel = AddText(closeBtnGo.transform, "Label_Poursuivre",
                "Poursuivre votre promenade  →",
                16, FontStyle.Bold, ColGold, TextAnchor.MiddleCenter, serifFont);
            StretchFull(closeLabel.gameObject);
        }

        // ─────────────────────────────────────────────────────────────────────
        //  HELPERS UI & ORNEMENTS PROCÉDURAUX
        // ─────────────────────────────────────────────────────────────────────

        static GameObject CreateUIObject(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            return go;
        }

        static void StretchFull(GameObject go)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        static void SetRect(RectTransform rt, Vector2 min, Vector2 max, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        static Text AddText(Transform parent, string name, string content, int size, FontStyle style, Color col, TextAnchor anchor, Font font)
        {
            var go = CreateUIObject(name, parent);
            var t  = go.AddComponent<Text>();
            t.text               = content;
            t.fontSize           = size;
            t.fontStyle          = style;
            t.color              = col;
            t.alignment          = anchor;
            t.font               = font;
            t.supportRichText    = true;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow   = VerticalWrapMode.Overflow;
            return t;
        }

        static void AddHorizontalRule(Transform parent, float yPos, Color col, float thickness)
        {
            var go = CreateUIObject("Rule", parent);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(0f, yPos);
            rt.sizeDelta = new Vector2(0f, thickness);
            var img = go.AddComponent<Image>();
            img.color = col;
            img.raycastTarget = false;
        }

        static void AddBorderFrame(Transform parent, float inset, float thickness, Color col)
        {
            string[] names = { "B_Top", "B_Bot", "B_Left", "B_Right" };
            for (int i = 0; i < 4; i++)
            {
                var go = CreateUIObject(names[i], parent);
                var rt = go.GetComponent<RectTransform>();
                if (i == 0) { rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(1, 1); rt.offsetMin = new Vector2(inset, -inset - thickness); rt.offsetMax = new Vector2(-inset, -inset); }
                if (i == 1) { rt.anchorMin = new Vector2(0, 0); rt.anchorMax = new Vector2(1, 0); rt.offsetMin = new Vector2(inset, inset); rt.offsetMax = new Vector2(-inset, inset + thickness); }
                if (i == 2) { rt.anchorMin = new Vector2(0, 0); rt.anchorMax = new Vector2(0, 1); rt.offsetMin = new Vector2(inset, inset); rt.offsetMax = new Vector2(inset + thickness, -inset); }
                if (i == 3) { rt.anchorMin = new Vector2(1, 0); rt.anchorMax = new Vector2(1, 1); rt.offsetMin = new Vector2(-inset - thickness, inset); rt.offsetMax = new Vector2(-inset, -inset); }
                var img = go.AddComponent<Image>();
                img.color = col;
                img.raycastTarget = false;
            }
        }

        static Sprite SpriteFromTexture(Texture2D tex) =>
            Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));

        static Texture2D CreateRadialGlowTex(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float c = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / c;
                    float a = Mathf.Pow(Mathf.Clamp01(1f - d), 1.8f);
                    tex.SetPixel(x, y, new Color(1f, 0.9f, 0.6f, a));
                }
            tex.Apply();
            return tex;
        }

        static Texture2D CreateCornerFiligreeTex(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / (size - 1);
                    float v = 1f - (float)y / (size - 1); // 0 en haut à gauche
                    float lineH = (v < 0.08f && u < 0.85f) ? 1f : 0f;
                    float lineV = (u < 0.08f && v < 0.85f) ? 1f : 0f;
                    float diag  = (Mathf.Abs(u - v) < 0.045f && u < 0.45f) ? 0.8f : 0f;
                    float starD = Vector2.Distance(new Vector2(u, v), new Vector2(0.28f, 0.28f));
                    float star  = starD < 0.12f ? (1f - starD / 0.12f) : 0f;
                    float a = Mathf.Clamp01(Mathf.Max(Mathf.Max(lineH, lineV), Mathf.Max(diag, star)));
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            return tex;
        }
    }
}
