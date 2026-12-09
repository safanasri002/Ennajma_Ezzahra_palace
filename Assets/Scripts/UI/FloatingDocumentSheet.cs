using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Ennejma
{
    /// <summary>
    /// Feuille historique 3D flottante et interactive.
    /// Papier 3D courbé à fibres fines (ParchmentMeshBuilder) + rendu texte haute définition
    /// (TextMeshProUGUI SDF 2048x2048 si TMP Settings est présent, ou Canvas World-Space 1140x1560 px
    /// avec polices 128pt Trilinear + Anisotropic 16x pour une netteté irréprochable).
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class FloatingDocumentSheet : MonoBehaviour
    {
        public HistoricalSheetSpec Spec { get; private set; }
        public int SheetIndex { get; private set; }

        Vector3    restLocalPos;
        Quaternion restLocalRot;
        Vector3    recededLocalPos;
        Vector3    focusedLocalPos;
        Quaternion focusedLocalRot;

        float appearDelay;
        float phaseOffset;
        float appearProgress;
        float selectProgress;
        bool  isSelected;
        bool  isOpening;

        FloatingDocumentPresenter presenter;
        CanvasGroup contentGroup;
        Image highlightBorder;

        static readonly Color ColGold       = new Color(0.64f, 0.48f, 0.16f, 1f);
        static readonly Color ColGoldSoft   = new Color(0.75f, 0.59f, 0.25f, 0.55f);
        static readonly Color ColDarkBrown  = new Color(0.11f, 0.06f, 0.03f, 1f);
        static readonly Color ColMutedBrown = new Color(0.32f, 0.22f, 0.14f, 1f);
        static readonly Color ColBlueSBS    = new Color(0.10f, 0.31f, 0.52f, 1f);
        static readonly Color ColDeepGreen  = new Color(0.11f, 0.32f, 0.22f, 1f);

        public void Initialize(
            FloatingDocumentPresenter owner,
            int index,
            HistoricalSheetSpec spec,
            string collectionHeader,
            Vector3 restPos,
            Quaternion restRot,
            Vector3 recededPos,
            Vector3 focusPos,
            Quaternion focusRot,
            float delay,
            float phase,
            Font serifFont,
            Font bodyFont,
            Font italicFont,
            TMP_FontAsset tmpSerif,
            TMP_FontAsset tmpBody,
            TMP_FontAsset tmpItalic)
        {
            presenter       = owner;
            SheetIndex      = index;
            Spec            = spec;
            restLocalPos    = restPos;
            restLocalRot    = restRot;
            recededLocalPos = recededPos;
            focusedLocalPos = focusPos;
            focusedLocalRot = focusRot;
            appearDelay     = delay;
            phaseOffset     = phase;

            var col = GetComponent<BoxCollider>();
            col.size      = new Vector3(0.30f, 0.41f, 0.025f);
            col.isTrigger = true;

            BuildPaperMesh();
            BuildSheetCanvas(collectionHeader, serifFont, bodyFont, italicFont, tmpSerif, tmpBody, tmpItalic);
        }

        void BuildPaperMesh()
        {
            var meshGo = new GameObject("Papier_3D_Courbe");
            meshGo.transform.SetParent(transform, false);
            var mf = meshGo.AddComponent<MeshFilter>();
            // Courbure douce (4 mm) : aspect feuille réelle tout en gardant le texte parfaitement plaqué sans parallaxe
            mf.sharedMesh = ParchmentMeshBuilder.CreateCurvedParchmentMesh(0.305f, 0.422f, 0.0022f, archDepth: 0.004f);
            var mr = meshGo.AddComponent<MeshRenderer>();
            mr.material = HistoricalPaperAssets.GetAgedPaperMaterial();
        }

        const float DpiScale = 3f; // Sur-échantillonnage x3 (Canvas 3420x4680, glyphes 105-276px)

        void BuildSheetCanvas(string collectionHeader, Font serif, Font body, Font italic,
            TMP_FontAsset tmpSerif, TMP_FontAsset tmpBody, TMP_FontAsset tmpItalic)
        {
            const float cw = 1140f * DpiScale;
            const float ch = 1560f * DpiScale;
            float scale = 0.285f / cw;

            var canvasGo = new GameObject("Canvas_Feuille");
            canvasGo.transform.SetParent(transform, false);
            canvasGo.transform.localPosition = new Vector3(0f, 0f, -0.0065f);
            canvasGo.transform.localRotation = Quaternion.identity;
            canvasGo.transform.localScale    = new Vector3(scale, scale, scale);

            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode   = RenderMode.WorldSpace;
            canvas.sortingOrder = 15 + SheetIndex;
            canvasGo.GetComponent<RectTransform>().sizeDelta = new Vector2(cw, ch);
            canvasGo.AddComponent<GraphicRaycaster>();
            contentGroup = canvasGo.AddComponent<CanvasGroup>();

            bool useTMP = tmpSerif != null && tmpBody != null;

            // Bordures fines dorées + coins arabo-andalous
            AddBorderFrame(canvasGo.transform, 20f * DpiScale, 2.5f * DpiScale, ColGoldSoft);
            highlightBorder = AddBorderFrame(canvasGo.transform, 11f * DpiScale, 4f * DpiScale, new Color(ColGold.r, ColGold.g, ColGold.b, 0f));

            var cornerSprite = HistoricalPaperAssets.GetCornerOrnamentSprite();
            Vector2[] anchors = { new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 0), new Vector2(1, 0) };
            Vector2[] offsets = { new Vector2(40, -40), new Vector2(-40, -40), new Vector2(40, 40), new Vector2(-40, 40) };
            float[] rots = { 0f, -90f, 90f, 180f };
            for (int i = 0; i < 4; i++)
            {
                var cGo = CreateUI("Coin", canvasGo.transform);
                var rt  = cGo.GetComponent<RectTransform>();
                rt.anchorMin = anchors[i]; rt.anchorMax = anchors[i];
                rt.anchoredPosition = offsets[i] * DpiScale; rt.sizeDelta = new Vector2(52, 52) * DpiScale;
                rt.localEulerAngles = new Vector3(0, 0, rots[i]);
                var img = cGo.AddComponent<Image>();
                img.sprite = cornerSprite; img.color = ColGold; img.raycastTarget = false;
            }

            // En-tête discret + numérotation
            AddLabel(canvasGo.transform, "HdrL", collectionHeader, 24, FontStyle.Bold, ColGold, TextAnchor.UpperLeft,
                body, tmpBody, useTMP, new Vector2(0, 1), new Vector2(0.75f, 1), new Vector2(0, -50), new Vector2(-128, 38));

            AddLabel(canvasGo.transform, "HdrR", $"N° {Spec.sheetNumber}", 24, FontStyle.Bold, ColBlueSBS, TextAnchor.UpperRight,
                serif, tmpSerif, useTMP, new Vector2(0.75f, 1), new Vector2(1, 1), new Vector2(0, -50), new Vector2(-128, 38));

            AddRule(canvasGo.transform, -100f, ColGoldSoft);

            switch (Spec.documentType)
            {
                case HistoricalDocumentType.Illustree:
                    BuildIllustratedLayout(canvasGo.transform, serif, body, italic, tmpSerif, tmpBody, tmpItalic, useTMP);
                    break;
                case HistoricalDocumentType.Chronologique:
                    BuildChronologicalLayout(canvasGo.transform, serif, body, italic, tmpSerif, tmpBody, tmpItalic, useTMP);
                    break;
                case HistoricalDocumentType.Manuscrite:
                    BuildManuscriptLayout(canvasGo.transform, serif, body, italic, tmpSerif, tmpBody, tmpItalic, useTMP);
                    break;
                default:
                    BuildPrincipalLayout(canvasGo.transform, serif, body, italic, tmpSerif, tmpBody, tmpItalic, useTMP);
                    break;
            }

            var btn = canvasGo.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(() => presenter?.SelectSheet(SheetIndex));
        }

        void BuildPrincipalLayout(Transform root, Font serif, Font body, Font italic,
            TMP_FontAsset tmpS, TMP_FontAsset tmpB, TMP_FontAsset tmpI, bool useTMP)
        {
            AddLabel(root, "Titre", Spec.title, 62, FontStyle.Bold, ColDarkBrown, TextAnchor.UpperCenter,
                serif, tmpS, useTMP, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -170), new Vector2(-136, 150));

            if (!string.IsNullOrEmpty(Spec.subtitle))
            {
                AddLabel(root, "Sub", Spec.subtitle, 34, FontStyle.Italic, ColDeepGreen, TextAnchor.UpperCenter,
                    italic, tmpI, useTMP, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -310), new Vector2(-148, 92));
            }

            AddLabel(root, "Body", Spec.bodyText, 35, FontStyle.Normal, ColDarkBrown, TextAnchor.UpperLeft,
                body, tmpB, useTMP, new Vector2(0, 0.14f), new Vector2(1, 0.72f), Vector2.zero, new Vector2(-150, 0), 1.26f);

            if (!string.IsNullOrEmpty(Spec.annotation))
            {
                AddLabel(root, "Ann", Spec.annotation, 28, FontStyle.Italic, ColBlueSBS, TextAnchor.LowerCenter,
                    italic, tmpI, useTMP, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 82), new Vector2(-140, 100));
            }
        }

        void BuildIllustratedLayout(Transform root, Font serif, Font body, Font italic,
            TMP_FontAsset tmpS, TMP_FontAsset tmpB, TMP_FontAsset tmpI, bool useTMP)
        {
            AddLabel(root, "Titre", Spec.title, 52, FontStyle.Bold, ColDarkBrown, TextAnchor.UpperCenter,
                serif, tmpS, useTMP, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -155), new Vector2(-128, 124));

            var frame = CreateUI("PhotoFrame", root);
            var fRt = frame.GetComponent<RectTransform>();
            fRt.anchorMin = new Vector2(0.08f, 0.42f); fRt.anchorMax = new Vector2(0.92f, 0.81f);
            fRt.offsetMin = Vector2.zero; fRt.offsetMax = Vector2.zero;
            frame.AddComponent<Image>().color = new Color(0.68f, 0.54f, 0.28f, 0.55f);

            var imgGo = CreateUI("Photo", frame.transform);
            var iRt = imgGo.GetComponent<RectTransform>();
            iRt.anchorMin = Vector2.zero; iRt.anchorMax = Vector2.one;
            iRt.offsetMin = new Vector2(10, 10) * DpiScale; iRt.offsetMax = new Vector2(-10, -10) * DpiScale;
            var img = imgGo.AddComponent<Image>();
            if (!string.IsNullOrEmpty(Spec.imageResourcePath))
            {
                var tex = Resources.Load<Texture2D>(Spec.imageResourcePath);
                if (tex != null)
                {
                    tex.anisoLevel = 8;
                    tex.filterMode = FilterMode.Trilinear;
                    img.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                    img.preserveAspect = true;
                }
            }

            if (!string.IsNullOrEmpty(Spec.imageCaption))
            {
                AddLabel(root, "Cap", Spec.imageCaption, 26, FontStyle.Italic, ColMutedBrown, TextAnchor.UpperCenter,
                    italic, tmpI, useTMP, new Vector2(0, 0.34f), new Vector2(1, 0.41f), Vector2.zero, new Vector2(-130, 0));
            }

            AddLabel(root, "Body", Spec.bodyText, 32, FontStyle.Normal, ColDarkBrown, TextAnchor.UpperLeft,
                body, tmpB, useTMP, new Vector2(0, 0.12f), new Vector2(1, 0.33f), Vector2.zero, new Vector2(-140, 0), 1.24f);

            if (!string.IsNullOrEmpty(Spec.bottomMention))
            {
                AddLabel(root, "Mention", Spec.bottomMention, 23, FontStyle.Italic, ColMutedBrown, TextAnchor.LowerCenter,
                    italic, tmpI, useTMP, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 62), new Vector2(-140, 76));
            }
        }

        void BuildManuscriptLayout(Transform root, Font serif, Font body, Font italic,
            TMP_FontAsset tmpS, TMP_FontAsset tmpB, TMP_FontAsset tmpI, bool useTMP)
        {
            AddLabel(root, "Titre", Spec.title, 54, FontStyle.Bold, ColBlueSBS, TextAnchor.UpperCenter,
                serif, tmpS, useTMP, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -170), new Vector2(-136, 136));

            if (!string.IsNullOrEmpty(Spec.subtitle))
            {
                AddLabel(root, "Sub", $"« {Spec.subtitle} »", 32, FontStyle.Italic, ColDeepGreen, TextAnchor.UpperCenter,
                    italic, tmpI, useTMP, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -305), new Vector2(-148, 88));
            }

            AddLabel(root, "Body", Spec.bodyText, 35, FontStyle.Normal, ColDarkBrown, TextAnchor.UpperLeft,
                body, tmpB, useTMP, new Vector2(0, 0.15f), new Vector2(1, 0.71f), Vector2.zero, new Vector2(-150, 0), 1.28f);

            if (!string.IsNullOrEmpty(Spec.annotation))
            {
                AddLabel(root, "Ann", Spec.annotation, 26, FontStyle.Italic, ColGold, TextAnchor.LowerCenter,
                    italic, tmpI, useTMP, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 74), new Vector2(-140, 74));
            }
        }

        void BuildChronologicalLayout(Transform root, Font serif, Font body, Font italic,
            TMP_FontAsset tmpS, TMP_FontAsset tmpB, TMP_FontAsset tmpI, bool useTMP)
        {
            AddLabel(root, "DateBig", Spec.dateHighlight, 92, FontStyle.Bold, ColGold, TextAnchor.MiddleCenter,
                serif, tmpS, useTMP, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -240), new Vector2(-120, 140));

            AddLabel(root, "Titre", Spec.title, 48, FontStyle.Bold, ColBlueSBS, TextAnchor.UpperCenter,
                serif, tmpS, useTMP, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -370), new Vector2(-140, 115));

            AddLabel(root, "Body", Spec.bodyText, 35, FontStyle.Normal, ColDarkBrown, TextAnchor.UpperCenter,
                body, tmpB, useTMP, new Vector2(0, 0.14f), new Vector2(1, 0.61f), Vector2.zero, new Vector2(-150, 0), 1.28f);

            if (!string.IsNullOrEmpty(Spec.annotation))
            {
                AddLabel(root, "Ann", Spec.annotation, 27, FontStyle.Italic, ColDeepGreen, TextAnchor.LowerCenter,
                    italic, tmpI, useTMP, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 82), new Vector2(-140, 84));
            }
        }

        public void BeginOpen()
        {
            isOpening      = true;
            isSelected     = false;
            appearProgress = -appearDelay;
            selectProgress = 0f;
            gameObject.SetActive(true);
        }

        public void BeginClose()
        {
            isOpening  = false;
            isSelected = false;
        }

        public void SetSelected(bool selected) => isSelected = selected;

        public void Tick(bool anySelected)
        {
            if (isOpening)
            {
                appearProgress = Mathf.Min(1f, appearProgress + Time.deltaTime * 1.45f);
            }
            else
            {
                appearProgress = Mathf.Max(0f, appearProgress - Time.deltaTime * 2.4f);
                if (appearProgress <= 0.001f)
                {
                    gameObject.SetActive(false);
                    return;
                }
            }

            float visT = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(appearProgress));
            selectProgress = Mathf.MoveTowards(selectProgress, isSelected ? 1f : 0f, Time.deltaTime * 3.4f);
            float selT = Mathf.SmoothStep(0f, 1f, selectProgress);

            float bobY  = Mathf.Sin(Time.time * 1.05f + phaseOffset) * 0.0040f * visT;
            float swayX = Mathf.Cos(Time.time * 0.72f + phaseOffset) * 0.0018f * visT;
            float rotZ  = Mathf.Sin(Time.time * 0.85f + phaseOffset) * 0.6f * visT;

            Vector3 baseSlot    = (anySelected && !isSelected) ? recededLocalPos : restLocalPos;
            Vector3 entryOffset = new Vector3(0f, Mathf.Lerp(-0.05f, 0f, visT), Mathf.Lerp(0.12f, 0f, visT));

            Vector3 targetPos = Vector3.Lerp(baseSlot + entryOffset, focusedLocalPos, selT)
                              + new Vector3(swayX * (1f - selT * 0.6f), bobY * (1f - selT * 0.6f), 0f);
            Quaternion targetRot = Quaternion.Slerp(restLocalRot * Quaternion.Euler(0f, 0f, rotZ), focusedLocalRot, selT);

            transform.localPosition = targetPos;
            transform.localRotation = targetRot;

            float s = Mathf.Lerp(0.88f, 1.0f, visT) * Mathf.Lerp(1.0f, 1.30f, selT);
            transform.localScale = Vector3.one * s;

            if (contentGroup != null)
            {
                float recededDim = (anySelected && !isSelected) ? 0.72f : 1.0f;
                contentGroup.alpha = visT * Mathf.Lerp(recededDim, 1.0f, selT);
            }

            if (highlightBorder != null)
            {
                Color c = ColGold;
                c.a = selT * 0.85f;
                highlightBorder.color = c;
            }
        }

        static GameObject CreateUI(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            return go;
        }

        static void SetRect(RectTransform rt, Vector2 min, Vector2 max, Vector2 pos, Vector2 sizeDelta)
        {
            rt.anchorMin = min; rt.anchorMax = max;
            rt.anchoredPosition = pos * DpiScale; rt.sizeDelta = sizeDelta * DpiScale;
        }

        static void AddLabel(Transform parent, string name, string content, int size, FontStyle style, Color col,
            TextAnchor anchor, Font uiFont, TMP_FontAsset tmpFont, bool useTMP,
            Vector2 min, Vector2 max, Vector2 pos, Vector2 sizeDelta, float lineSpacing = 1.15f)
        {
            var go = CreateUI(name, parent);
            var rt = go.GetComponent<RectTransform>();
            SetRect(rt, min, max, pos, sizeDelta);

            int scaledSize = Mathf.RoundToInt(size * DpiScale);

            if (useTMP && tmpFont != null)
            {
                var tmp = go.AddComponent<TextMeshProUGUI>();
                tmp.font      = tmpFont;
                tmp.text      = content;
                tmp.fontSize  = scaledSize;
                tmp.color     = col;
                tmp.richText  = true;
                tmp.lineSpacing = (lineSpacing - 1f) * 28f;
                tmp.textWrappingMode = TextWrappingModes.Normal;
                tmp.overflowMode     = TextOverflowModes.Overflow;
                tmp.fontStyle = style == FontStyle.Bold ? FontStyles.Bold
                              : (style == FontStyle.Italic ? FontStyles.Italic : FontStyles.Normal);
                tmp.alignment = anchor == TextAnchor.UpperCenter || anchor == TextAnchor.MiddleCenter || anchor == TextAnchor.LowerCenter
                    ? TextAlignmentOptions.Top
                    : (anchor == TextAnchor.UpperRight ? TextAlignmentOptions.TopRight : TextAlignmentOptions.TopLeft);
                if (anchor == TextAnchor.MiddleCenter) tmp.alignment = TextAlignmentOptions.Center;
                if (anchor == TextAnchor.LowerCenter)  tmp.alignment = TextAlignmentOptions.Bottom;
            }
            else
            {
                var t = go.AddComponent<Text>();
                t.text = content; t.fontSize = scaledSize; t.fontStyle = style;
                t.color = col; t.alignment = anchor; t.font = uiFont;
                t.lineSpacing = lineSpacing;
                t.supportRichText = true;
                t.horizontalOverflow = HorizontalWrapMode.Wrap;
                t.verticalOverflow   = VerticalWrapMode.Overflow;
            }
        }

        static void AddRule(Transform parent, float yPos, Color col)
        {
            var go = CreateUI("Rule", parent);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(1, 1);
            rt.anchoredPosition = new Vector2(0, yPos * DpiScale); rt.sizeDelta = new Vector2(-128f * DpiScale, 2f * DpiScale);
            var img = go.AddComponent<Image>(); img.color = col; img.raycastTarget = false;
        }

        static Image AddBorderFrame(Transform parent, float inset, float thickness, Color col)
        {
            Image first = null;
            string[] names = { "B_Top", "B_Bot", "B_Left", "B_Right" };
            for (int i = 0; i < 4; i++)
            {
                var go = CreateUI(names[i], parent);
                var rt = go.GetComponent<RectTransform>();
                if (i == 0) { rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(1, 1); rt.offsetMin = new Vector2(inset, -inset - thickness); rt.offsetMax = new Vector2(-inset, -inset); }
                if (i == 1) { rt.anchorMin = new Vector2(0, 0); rt.anchorMax = new Vector2(1, 0); rt.offsetMin = new Vector2(inset, inset); rt.offsetMax = new Vector2(-inset, inset + thickness); }
                if (i == 2) { rt.anchorMin = new Vector2(0, 0); rt.anchorMax = new Vector2(0, 1); rt.offsetMin = new Vector2(inset, inset); rt.offsetMax = new Vector2(inset + thickness, -inset); }
                if (i == 3) { rt.anchorMin = new Vector2(1, 0); rt.anchorMax = new Vector2(1, 1); rt.offsetMin = new Vector2(-inset - thickness, inset); rt.offsetMax = new Vector2(-inset, -inset); }
                var img = go.AddComponent<Image>(); img.color = col; img.raycastTarget = false;
                if (first == null) first = img;
            }
            return first;
        }
    }
}
