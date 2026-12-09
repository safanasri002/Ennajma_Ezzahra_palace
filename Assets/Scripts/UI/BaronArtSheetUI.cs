using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Ennejma
{
    /// <summary>
    /// Fiche éditoriale — « Troisième découverte : À travers les yeux du Baron ».
    /// Conserve exactement l'identité visuelle du carnet historique (papier ivoire,
    /// bordures dorées, ornements arabo-andalous, typographie serif/corps) et présente
    /// la reproduction vérifiée de l'œuvre de Rodolphe d'Erlanger ainsi que l'accès
    /// aux 4 cartes flottantes autour du chevalet.
    /// </summary>
    public class BaronArtSheetUI : MonoBehaviour
    {
        public static BaronArtSheetUI Instance { get; private set; }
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
        System.Action onExploreCardsCallback;
        System.Action onFinishCallback;

        Font serifFont;
        Font bodyFont;

        static readonly Color ColIvory      = new Color(0.965f, 0.937f, 0.875f, 1f);
        static readonly Color ColGold       = new Color(0.66f,  0.50f,  0.18f,  1f);
        static readonly Color ColGoldSoft   = new Color(0.76f,  0.60f,  0.26f,  0.55f);
        static readonly Color ColDarkBrown  = new Color(0.16f,  0.10f,  0.06f,  1f);
        static readonly Color ColMutedBrown = new Color(0.36f,  0.27f,  0.18f,  1f);
        static readonly Color ColBlueSBS    = new Color(0.11f,  0.33f,  0.53f,  1f);
        static readonly Color ColDeepGreen  = new Color(0.12f,  0.34f,  0.24f,  1f);

        public static BaronArtSheetUI Ensure()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("BaronArtSheetUI");
            Instance = go.AddComponent<BaronArtSheetUI>();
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
            if (InputBridge.EscapePressed()) Close(exploreCards: false);
        }

        void LoadFonts()
        {
            serifFont = Font.CreateDynamicFontFromOSFont(
                new[] { "Palatino Linotype", "Book Antiqua", "Georgia", "Times New Roman" }, 64);
            bodyFont = Font.CreateDynamicFontFromOSFont(
                new[] { "Segoe UI", "Calibri", "Arial", "Georgia" }, 44);
            if (serifFont == null) serifFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (bodyFont  == null) bodyFont  = serifFont;
        }

        public void Open(CulturalEntryData entry, System.Action onExploreCards, System.Action onFinish)
        {
            if (IsOpen) return;

            linkedEntry            = entry;
            onExploreCardsCallback = onExploreCards;
            onFinishCallback       = onFinish;
            IsOpen                 = true;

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

        public void Close(bool exploreCards)
        {
            if (!IsOpen) return;
            IsOpen = false;

            if (uiAudio != null)
                uiAudio.PlayOneShot(TunisianAudioService.GetSinglePageFlipClip(), 0.35f);

            if (animRoutine != null) StopCoroutine(animRoutine);
            animRoutine = StartCoroutine(AnimateClose(exploreCards));
        }

        IEnumerator AnimateOpen()
        {
            SetAllAlpha(0f);
            if (uiAudio != null)
                uiAudio.PlayOneShot(TunisianAudioService.GetBookFloatLeatherClip(), 0.40f);

            float t = 0f, total = 1.20f;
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
                        uiAudio.PlayOneShot(TunisianAudioService.GetFacadeDiscoveryChimeClip(), 0.28f);
                }
                yield return null;
            }

            backdropGroup.alpha = 1f; paperGroup.alpha = 1f; ornamentGroup.alpha = 1f;
            titleGroup.alpha = 1f; bodyGroup.alpha = 1f; glowGroup.alpha = 0f;
        }

        IEnumerator AnimateClose(bool exploreCards)
        {
            float t = 0f, dur = 0.40f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float k = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / dur));
                backdropGroup.alpha = k; paperGroup.alpha = k;
                ornamentGroup.alpha = k; titleGroup.alpha = k; bodyGroup.alpha = k;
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

            if (exploreCards) onExploreCardsCallback?.Invoke();
            else              onFinishCallback?.Invoke();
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

        void BuildUI()
        {
            var canvasGo = new GameObject("Canvas_Fiche_Baron_Peintre");
            canvasGo.transform.SetParent(transform, false);
            rootCanvas = canvasGo.AddComponent<Canvas>();
            rootCanvas.renderMode   = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = 120;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight  = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            var backGo = CreateUIObject("Backdrop", canvasGo.transform);
            StretchFull(backGo);
            backGo.AddComponent<Image>().color = new Color(0.05f, 0.04f, 0.03f, 0.40f);
            backdropGroup = backGo.AddComponent<CanvasGroup>();

            var glowGo = CreateUIObject("GoldenGlow", canvasGo.transform);
            glowGo.GetComponent<RectTransform>().sizeDelta = new Vector2(1380f, 940f);
            var glowImg = glowGo.AddComponent<Image>();
            glowImg.sprite = SpriteFromTexture(CreateRadialGlowTex(128));
            glowImg.color  = new Color(0.95f, 0.80f, 0.40f, 0.35f);
            glowImg.raycastTarget = false;
            glowGroup = glowGo.AddComponent<CanvasGroup>();

            var pageGo = CreateUIObject("Page_Carnet_Art", canvasGo.transform);
            pageGo.GetComponent<RectTransform>().sizeDelta = new Vector2(1260f, 860f);
            paperGroup = pageGo.AddComponent<CanvasGroup>();

            var pageBg = pageGo.AddComponent<Image>();
            var parchTex = Resources.Load<Texture2D>("Textures/Tex_Andalusian_Parchment");
            if (parchTex != null)
            {
                pageBg.sprite = SpriteFromTexture(parchTex);
                pageBg.color  = new Color(1.0f, 0.985f, 0.945f, 0.985f);
            }
            else pageBg.color = ColIvory;

            var paperTint = CreateUIObject("IvoryWash", pageGo.transform);
            StretchFull(paperTint);
            var tintImg = paperTint.AddComponent<Image>();
            tintImg.color = new Color(0.97f, 0.945f, 0.89f, 0.52f);
            tintImg.raycastTarget = false;

            var ornGo = CreateUIObject("Ornements", pageGo.transform);
            StretchFull(ornGo);
            ornamentGroup = ornGo.AddComponent<CanvasGroup>();
            BuildOrnaments(ornGo.transform);

            var titleContainer = CreateUIObject("Zone_Titres", pageGo.transform);
            var titleRt = titleContainer.GetComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0f, 1f);
            titleRt.anchorMax = new Vector2(1f, 1f);
            titleRt.pivot     = new Vector2(0.5f, 1f);
            titleRt.anchoredPosition = new Vector2(0f, -38f);
            titleRt.sizeDelta = new Vector2(-110f, 148f);
            titleGroup = titleContainer.AddComponent<CanvasGroup>();
            BuildHeaderAndTitle(titleContainer.transform);

            var bodyContainer = CreateUIObject("Zone_Contenu", pageGo.transform);
            var bodyRt = bodyContainer.GetComponent<RectTransform>();
            bodyRt.anchorMin = Vector2.zero;
            bodyRt.anchorMax = Vector2.one;
            bodyRt.offsetMin = new Vector2(58f, 34f);
            bodyRt.offsetMax = new Vector2(-58f, -190f);
            bodyGroup = bodyContainer.AddComponent<CanvasGroup>();
            BuildBodyAndFooter(bodyContainer.transform);
        }

        void BuildOrnaments(Transform parent)
        {
            AddBorderFrame(parent, 16f, 1.8f, ColGold);
            AddBorderFrame(parent, 23f, 1.0f, ColGoldSoft);

            Sprite cornerSprite = SpriteFromTexture(CreateCornerFiligreeTex(64));
            Vector2[] anchors = { new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 0f), new Vector2(1f, 0f) };
            Vector2[] offsets = { new Vector2(30f, -30f), new Vector2(-30f, -30f), new Vector2(30f, 30f), new Vector2(-30f, 30f) };
            float[] rots = { 0f, -90f, 90f, 180f };

            for (int i = 0; i < 4; i++)
            {
                var cGo = CreateUIObject($"Coin_{i}", parent);
                var rt  = cGo.GetComponent<RectTransform>();
                rt.anchorMin = anchors[i]; rt.anchorMax = anchors[i];
                rt.anchoredPosition = offsets[i]; rt.sizeDelta = new Vector2(34f, 34f);
                rt.localEulerAngles = new Vector3(0f, 0f, rots[i]);
                var img = cGo.AddComponent<Image>();
                img.sprite = cornerSprite; img.color = ColGold; img.raycastTarget = false;
            }
        }

        void BuildHeaderAndTitle(Transform parent)
        {
            var headerLeft = AddText(parent, "HeaderLeft", "ENNEJMA EZZAHRA · CARNET DE VISITE",
                14, FontStyle.Bold, ColGold, TextAnchor.UpperLeft, bodyFont);
            SetRect(headerLeft.rectTransform, new Vector2(0f, 1f), new Vector2(0.55f, 1f), Vector2.zero, new Vector2(0f, 24f));

            var headerRight = AddText(parent, "HeaderRight", "TROISIÈME DÉCOUVERTE — 03",
                14, FontStyle.Bold, ColBlueSBS, TextAnchor.UpperRight, bodyFont);
            SetRect(headerRight.rectTransform, new Vector2(0.45f, 1f), new Vector2(1f, 1f), Vector2.zero, new Vector2(0f, 24f));

            AddHorizontalRule(parent, -28f, ColGoldSoft, 1f);

            var mainTitle = AddText(parent, "MainTitle", "À travers les yeux du Baron",
                37, FontStyle.Bold, ColDarkBrown, TextAnchor.MiddleCenter, serifFont);
            SetRect(mainTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -60f), new Vector2(0f, 48f));

            var subTitle = AddText(parent, "SubTitle", "La passion de la peinture et le regard d'un artiste sur Sidi Bou Saïd",
                16, FontStyle.Italic, ColDeepGreen, TextAnchor.MiddleCenter, serifFont);
            SetRect(subTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -96f), new Vector2(0f, 26f));

            AddHorizontalRule(parent, -130f, ColGoldSoft, 1f);
        }

        void BuildBodyAndFooter(Transform parent)
        {
            // Colonne gauche : Reproduction vérifiée du tableau + cartel + mention scénographique
            var leftCol = CreateUIObject("Colonne_Tableau", parent);
            var leftRt  = leftCol.GetComponent<RectTransform>();
            leftRt.anchorMin = new Vector2(0f, 0.14f);
            leftRt.anchorMax = new Vector2(0.46f, 1f);
            leftRt.offsetMin = new Vector2(0f, 6f);
            leftRt.offsetMax = new Vector2(-18f, -4f);

            var frameGo = CreateUIObject("Tableau_Cadre", leftCol.transform);
            var frameRt = frameGo.GetComponent<RectTransform>();
            frameRt.anchorMin = new Vector2(0f, 0.28f);
            frameRt.anchorMax = new Vector2(1f, 0.96f);
            frameRt.offsetMin = Vector2.zero; frameRt.offsetMax = Vector2.zero;
            frameGo.AddComponent<Image>().color = new Color(0.68f, 0.54f, 0.28f, 0.65f);

            var artGo = CreateUIObject("Tableau_Image", frameGo.transform);
            var artRt = artGo.GetComponent<RectTransform>();
            artRt.anchorMin = Vector2.zero; artRt.anchorMax = Vector2.one;
            artRt.offsetMin = new Vector2(7f, 7f); artRt.offsetMax = new Vector2(-7f, -7f);

            var artImg = artGo.AddComponent<Image>();
            var tex = Resources.Load<Texture2D>("Textures/Tableau_Baron_SidiBouSaid");
            if (tex != null)
            {
                artImg.sprite         = SpriteFromTexture(tex);
                artImg.preserveAspect = true;
                artImg.color          = Color.white;
            }

            var cartel = AddText(leftCol.transform, "Cartel_Oeuvre",
                "<b>Le Phare et le cimetière marin de Sidi Bou Saïd</b>\n" +
                "Artiste : <b>Rodolphe d'Erlanger</b>\n" +
                "Vue lumineuse du promontoire de Sidi Bou Saïd et du golfe de Tunis sous la clarté méditerranéenne.\n" +
                "<color=#6B5439><i>Reproduction d'une œuvre de Rodolphe d'Erlanger — présentation scénographique réalisée pour cette expérience.</i></color>",
                13, FontStyle.Normal, ColDarkBrown, TextAnchor.UpperCenter, serifFont);
            cartel.lineSpacing = 1.18f;
            SetRect(cartel.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0.26f), Vector2.zero, Vector2.zero);

            // Colonne droite : Récit artistique
            var rightCol = CreateUIObject("Colonne_Recit", parent);
            var rightRt  = rightCol.GetComponent<RectTransform>();
            rightRt.anchorMin = new Vector2(0.48f, 0.14f);
            rightRt.anchorMax = new Vector2(1f, 1f);
            rightRt.offsetMin = new Vector2(12f, 4f);
            rightRt.offsetMax = Vector2.zero;

            var vLayout = rightCol.AddComponent<VerticalLayoutGroup>();
            vLayout.spacing = 12f;
            vLayout.childControlWidth = true; vLayout.childControlHeight = false;
            vLayout.childForceExpandWidth = true; vLayout.childForceExpandHeight = false;

            var lead = AddText(rightCol.transform, "Lead",
                "<b>Derrière l'homme qui fit naître Ennejma Ezzahra se cachait également un artiste.</b>",
                16, FontStyle.Normal, ColBlueSBS, TextAnchor.UpperLeft, serifFont);
            lead.lineSpacing = 1.22f;
            lead.gameObject.AddComponent<LayoutElement>().preferredHeight = 46f;

            string[] paragraphs = {
                "Rodolphe d'Erlanger était passionné par la peinture. Son regard était particulièrement sensible aux paysages, aux couleurs et à la lumière de la Tunisie.",
                "Sidi Bou Saïd et ses environs occupaient une place dans son univers artistique. Les maisons blanches, les ouvertures bleues, les ruelles et les paysages méditerranéens constituaient autant de sujets dignes de son attention.",
                "À travers ses œuvres, le Baron nous transmet une autre manière de découvrir ce lieu : non plus seulement comme un paysage à contempler, mais comme une beauté à observer, à interpréter et à préserver.",
                "Devant cette toile, prenez un instant pour découvrir Sidi Bou Saïd à travers le regard de celui qui a imaginé ce palais."
            };
            float[] heights = { 58f, 78f, 78f, 54f };

            for (int i = 0; i < paragraphs.Length; i++)
            {
                var p = AddText(rightCol.transform, $"Para_{i}", paragraphs[i],
                    15, FontStyle.Normal, ColDarkBrown, TextAnchor.UpperLeft, bodyFont);
                p.lineSpacing = 1.24f;
                p.gameObject.AddComponent<LayoutElement>().preferredHeight = heights[i];
            }

            // Pied de page : Explorer les cartes flottantes + Poursuivre votre promenade
            var footer = CreateUIObject("Pied_De_Page", parent);
            var fRt = footer.GetComponent<RectTransform>();
            fRt.anchorMin = new Vector2(0f, 0f); fRt.anchorMax = new Vector2(1f, 0.13f);
            fRt.offsetMin = Vector2.zero; fRt.offsetMax = Vector2.zero;

            AddHorizontalRule(footer.transform, 64f, ColGoldSoft, 1f);

            var cardsBtnGo = CreateUIObject("Bouton_Cartes_Flottantes", footer.transform);
            SetRect(cardsBtnGo.GetComponent<RectTransform>(), new Vector2(0f, 0.08f), new Vector2(0.56f, 0.82f), Vector2.zero, Vector2.zero);
            cardsBtnGo.AddComponent<Image>().color = new Color(0.11f, 0.33f, 0.53f, 0.12f);
            AddBorderFrame(cardsBtnGo.transform, 0f, 1.0f, ColBlueSBS);
            var cBtn = cardsBtnGo.AddComponent<Button>();
            cBtn.onClick.AddListener(() => Close(exploreCards: true));
            var cLbl = AddText(cardsBtnGo.transform, "Label_Cartes",
                "✦  Observer les cartes flottantes autour du chevalet",
                15, FontStyle.Bold, ColBlueSBS, TextAnchor.MiddleCenter, serifFont);
            StretchFull(cLbl.gameObject);

            var closeBtnGo = CreateUIObject("Bouton_Poursuivre", footer.transform);
            SetRect(closeBtnGo.GetComponent<RectTransform>(), new Vector2(0.60f, 0.08f), new Vector2(1f, 0.82f), Vector2.zero, Vector2.zero);
            closeBtnGo.AddComponent<Image>().color = new Color(0.88f, 0.81f, 0.66f, 0.35f);
            AddBorderFrame(closeBtnGo.transform, 0f, 1.0f, ColGoldSoft);
            var btn = closeBtnGo.AddComponent<Button>();
            btn.onClick.AddListener(() => Close(exploreCards: false));
            var closeLabel = AddText(closeBtnGo.transform, "Label_Poursuivre",
                "Poursuivre votre promenade  →",
                16, FontStyle.Bold, ColGold, TextAnchor.MiddleCenter, serifFont);
            StretchFull(closeLabel.gameObject);
        }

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
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }

        static void SetRect(RectTransform rt, Vector2 min, Vector2 max, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = min; rt.anchorMax = max;
            rt.anchoredPosition = pos; rt.sizeDelta = size;
        }

        static Text AddText(Transform parent, string name, string content, int size, FontStyle style, Color col, TextAnchor anchor, Font font)
        {
            var go = CreateUIObject(name, parent);
            var t  = go.AddComponent<Text>();
            t.text = content; t.fontSize = size; t.fontStyle = style;
            t.color = col; t.alignment = anchor; t.font = font;
            t.supportRichText = true;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow   = VerticalWrapMode.Overflow;
            return t;
        }

        static void AddHorizontalRule(Transform parent, float yPos, Color col, float thickness)
        {
            var go = CreateUIObject("Rule", parent);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f); rt.anchorMax = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(0f, yPos); rt.sizeDelta = new Vector2(0f, thickness);
            var img = go.AddComponent<Image>(); img.color = col; img.raycastTarget = false;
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
                var img = go.AddComponent<Image>(); img.color = col; img.raycastTarget = false;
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
                    tex.SetPixel(x, y, new Color(1f, 0.9f, 0.6f, Mathf.Pow(Mathf.Clamp01(1f - d), 1.8f)));
                }
            tex.Apply();
            return tex;
        }

        static Texture2D CreateCornerFiligreeTex(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / (size - 1);
                    float v = 1f - (float)y / (size - 1);
                    float lineH = (v < 0.08f && u < 0.85f) ? 1f : 0f;
                    float lineV = (u < 0.08f && v < 0.85f) ? 1f : 0f;
                    float diag  = (Mathf.Abs(u - v) < 0.045f && u < 0.45f) ? 0.8f : 0f;
                    float starD = Vector2.Distance(new Vector2(u, v), new Vector2(0.28f, 0.28f));
                    float star  = starD < 0.12f ? (1f - starD / 0.12f) : 0f;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(Mathf.Max(Mathf.Max(lineH, lineV), Mathf.Max(diag, star)))));
                }
            tex.Apply();
            return tex;
        }
    }
}
