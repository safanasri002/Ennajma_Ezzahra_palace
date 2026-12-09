using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.TextCore.LowLevel;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Ennejma
{
    /// <summary>
    /// Gestionnaire centralisé des documents historiques flottants.
    /// Déploie devant la caméra du joueur un ensemble organique de feuilles 3D en papier ancien
    /// (1 feuille principale + jusqu'à 4 feuilles complémentaires), permet de les sélectionner
    /// individuellement (clic ou touches 1..5 / flèches) tout en laissant le palais visible autour.
    /// </summary>
    public class FloatingDocumentPresenter : MonoBehaviour
    {
        public static FloatingDocumentPresenter Instance { get; private set; }
        public static bool IsOpen { get; private set; }

        Transform cameraAnchor;
        Light     paperLight;
        AudioSource audioSource;

        readonly List<FloatingDocumentSheet> activeSheets = new List<FloatingDocumentSheet>();
        DiscoveryDocumentSet currentSet;
        System.Action onClosedCallback;

        int selectedIndex = -1;
        bool isClosing;
        float openedAtTime;

        Font serifFont;
        Font bodyFont;
        Font italicFont;
        TMP_FontAsset tmpSerifFont;
        TMP_FontAsset tmpBodyFont;
        TMP_FontAsset tmpItalicFont;

        GUIStyle navStyle;

        public static FloatingDocumentPresenter Ensure()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("FloatingDocumentPresenter");
            Instance = go.AddComponent<FloatingDocumentPresenter>();
            return Instance;
        }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake  = false;
            audioSource.spatialBlend = 0f;

            // Polices haute résolution (128pt, Trilinear + Aniso 16x) pour netteté parfaite en 3D
            serifFont  = CreateCrispFont(new[] { "Palatino Linotype", "Book Antiqua", "Georgia", "Times New Roman" }, 128);
            bodyFont   = CreateCrispFont(new[] { "Segoe UI", "Calibri", "Arial", "Georgia" }, 128);
            italicFont = CreateCrispFont(new[] { "Georgia", "Palatino Linotype", "Times New Roman" }, 128);

            // Si TMP Essential Resources est importé, générer des atlas SDF 2048x2048 haute précision
            if (Resources.Load<TMP_Settings>("TMP Settings") != null)
            {
                tmpSerifFont  = CreateCrispTMP(serifFont);
                tmpBodyFont   = CreateCrispTMP(bodyFont);
                tmpItalicFont = CreateCrispTMP(italicFont);
            }
        }

        static Font CreateCrispFont(string[] names, int size)
        {
            var f = Font.CreateDynamicFontFromOSFont(names, size);
            if (f == null) f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f != null && f.material != null && f.material.mainTexture != null)
            {
                f.material.mainTexture.anisoLevel = 16;
                f.material.mainTexture.filterMode = FilterMode.Trilinear;
            }
            return f;
        }

        static TMP_FontAsset CreateCrispTMP(Font src)
        {
            if (src == null) return null;
            return TMP_FontAsset.CreateFontAsset(src, 90, 9, GlyphRenderMode.SDFAA, 2048, 2048);
        }

        void EnsureAnchor()
        {
            var cam = Camera.main;
            if (cam == null)
            {
                var fp = FindAnyObjectByType<FirstPersonController>();
                if (fp != null) cam = fp.GetComponentInChildren<Camera>();
            }
            if (cam == null) return;

            if (cameraAnchor == null || cameraAnchor.parent != cam.transform)
            {
                var existing = cam.transform.Find("FloatingDocumentsAnchor");
                if (existing == null)
                {
                    var go = new GameObject("FloatingDocumentsAnchor");
                    go.transform.SetParent(cam.transform, false);
                    existing = go.transform;
                }
                cameraAnchor = existing;
            }

            if (paperLight == null)
            {
                var lGo = new GameObject("Lumiere_Documents_Flottants");
                lGo.transform.SetParent(cameraAnchor, false);
                lGo.transform.localPosition = new Vector3(0f, 0.22f, 0.15f);
                paperLight = lGo.AddComponent<Light>();
                paperLight.type      = LightType.Point;
                paperLight.color     = new Color(1.0f, 0.92f, 0.76f);
                paperLight.range     = 2.2f;
                paperLight.intensity = 1.4f;
                paperLight.shadows   = LightShadows.None;
            }
        }

        public void Open(DiscoveryDocumentSet docSet, System.Action onClosed = null)
        {
            if (IsOpen || docSet == null || docSet.sheets.Count == 0) return;

            EnsureAnchor();
            if (cameraAnchor == null) return;

            currentSet       = docSet;
            onClosedCallback = onClosed;
            IsOpen           = true;
            isClosing        = false;
            selectedIndex    = -1;
            openedAtTime     = Time.unscaledTime;

            var fp = FindAnyObjectByType<FirstPersonController>();
            if (fp != null)
            {
                fp.canMove = false;
                fp.canLook = false;
                fp.SetCursorLocked(false);
            }

            ClearSheets();
            BuildSheets(docSet);

            if (paperLight != null) paperLight.enabled = true;

            if (audioSource != null)
            {
                audioSource.PlayOneShot(TunisianAudioService.GetBookFloatLeatherClip(), 0.42f);
                audioSource.PlayOneShot(TunisianAudioService.GetFacadeDiscoveryChimeClip(), 0.24f);
            }
        }

        void BuildSheets(DiscoveryDocumentSet docSet)
        {
            int count = docSet.sheets.Count;
            // Dispositions organiques devant la caméra (laissant l'environnement visible autour)
            for (int i = 0; i < count; i++)
            {
                GetSlotTransform(i, count, out Vector3 restPos, out Quaternion restRot, out Vector3 recededPos);

                var sGo = new GameObject($"Feuille_Historique_{i + 1}");
                sGo.transform.SetParent(cameraAnchor, false);
                var sheet = sGo.AddComponent<FloatingDocumentSheet>();

                Vector3 focusPos = new Vector3(0f, -0.01f, 0.37f);
                Quaternion focusRot = Quaternion.Euler(1.5f, 0f, 0f);

                sheet.Initialize(
                    this,
                    i,
                    docSet.sheets[i],
                    docSet.collectionHeader,
                    restPos,
                    restRot,
                    recededPos,
                    focusPos,
                    focusRot,
                    delay: i * 0.14f,
                    phase: i * 1.35f,
                    serifFont,
                    bodyFont,
                    italicFont,
                    tmpSerifFont,
                    tmpBodyFont,
                    tmpItalicFont
                );
                sheet.BeginOpen();
                activeSheets.Add(sheet);
            }
        }

        static void GetSlotTransform(int index, int total, out Vector3 restPos, out Quaternion restRot, out Vector3 recededPos)
        {
            if (total == 1)
            {
                restPos    = new Vector3(0f, -0.01f, 0.50f);
                restRot    = Quaternion.Euler(3f, 0f, 0f);
                recededPos = restPos;
                return;
            }

            // Feuille 0 au centre légèrement en avant ; les suivantes en éventail organique proche et lisible
            if (index == 0)
            {
                restPos    = new Vector3(0f, -0.01f, 0.48f);
                restRot    = Quaternion.Euler(2.0f, 0f, -0.4f);
                recededPos = new Vector3(0f, -0.03f, 0.64f);
                return;
            }

            int sideIdx = index - 1;
            int sideCount = total - 1;
            Vector3[] slots = {
                new Vector3(-0.31f,  0.03f, 0.53f),
                new Vector3( 0.31f,  0.02f, 0.52f),
                new Vector3(-0.52f, -0.03f, 0.59f),
                new Vector3( 0.52f, -0.04f, 0.58f),
            };
            Vector3[] eulers = {
                new Vector3( 2f, -10f,  1.2f),
                new Vector3( 2f,  10f, -1.1f),
                new Vector3( 3f, -14f,  1.6f),
                new Vector3( 3f,  14f, -1.5f),
            };

            int s = Mathf.Clamp(sideIdx, 0, slots.Length - 1);
            if (sideCount == 2 && sideIdx == 0) slots[s] = new Vector3(-0.35f, 0.02f, 0.64f);
            if (sideCount == 2 && sideIdx == 1) slots[s] = new Vector3( 0.35f, 0.01f, 0.64f);

            restPos    = slots[s];
            restRot    = Quaternion.Euler(eulers[s]);
            recededPos = restPos + new Vector3(Mathf.Sign(restPos.x) * 0.06f, -0.03f, 0.14f);
        }

        public void SelectSheet(int index)
        {
            if (!IsOpen || isClosing || index < 0 || index >= activeSheets.Count) return;

            selectedIndex = (selectedIndex == index) ? -1 : index;

            for (int i = 0; i < activeSheets.Count; i++)
                activeSheets[i].SetSelected(i == selectedIndex);

            if (audioSource != null)
                audioSource.PlayOneShot(TunisianAudioService.GetSinglePageFlipClip(), 0.38f);
        }

        public void Close()
        {
            if (!IsOpen || isClosing) return;
            isClosing     = true;
            selectedIndex = -1;

            foreach (var s in activeSheets)
                s.BeginClose();

            if (audioSource != null)
                audioSource.PlayOneShot(TunisianAudioService.GetSinglePageFlipClip(), 0.35f);
        }

        void Update()
        {
            if (!IsOpen) return;

            bool anyVisible = false;
            bool anySel = selectedIndex >= 0;
            for (int i = 0; i < activeSheets.Count; i++)
            {
                activeSheets[i].Tick(anySel);
                if (activeSheets[i].gameObject.activeSelf) anyVisible = true;
            }

            if (isClosing && !anyVisible)
            {
                FinishClose();
                return;
            }

            if (isClosing || Time.unscaledTime - openedAtTime < 0.25f) return;

            if (InputBridge.EscapePressed())
            {
                if (selectedIndex >= 0) SelectSheet(selectedIndex);
                else Close();
                return;
            }

            if (InputBridge.LeftClickPressed())
                HandleMouseClickSelection();

            HandleNumberAndArrowKeys();
        }

        void HandleMouseClickSelection()
        {
            var cam = cameraAnchor != null ? cameraAnchor.GetComponentInParent<Camera>() : Camera.main;
            if (cam == null) return;

#if ENABLE_INPUT_SYSTEM
            Vector2 mousePos = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#else
            Vector2 mousePos = Input.mousePosition;
#endif
            Ray ray = cam.ScreenPointToRay(mousePos);
            var hits = Physics.RaycastAll(ray, 4.0f, ~0, QueryTriggerInteraction.Collide);
            if (hits == null || hits.Length == 0) return;

            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (var h in hits)
            {
                var sheet = h.collider.GetComponentInParent<FloatingDocumentSheet>();
                if (sheet != null)
                {
                    SelectSheet(sheet.SheetIndex);
                    return;
                }
            }
        }

        void HandleNumberAndArrowKeys()
        {
#if ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            if (k == null) return;
            if (k.digit1Key.wasPressedThisFrame && activeSheets.Count >= 1) SelectSheet(0);
            if (k.digit2Key.wasPressedThisFrame && activeSheets.Count >= 2) SelectSheet(1);
            if (k.digit3Key.wasPressedThisFrame && activeSheets.Count >= 3) SelectSheet(2);
            if (k.digit4Key.wasPressedThisFrame && activeSheets.Count >= 4) SelectSheet(3);
            if (k.digit5Key.wasPressedThisFrame && activeSheets.Count >= 5) SelectSheet(4);
            if (k.rightArrowKey.wasPressedThisFrame) SelectSheet((selectedIndex + 1) % activeSheets.Count);
            if (k.leftArrowKey.wasPressedThisFrame)  SelectSheet(selectedIndex <= 0 ? activeSheets.Count - 1 : selectedIndex - 1);
#endif
        }

        void FinishClose()
        {
            ClearSheets();
            if (paperLight != null) paperLight.enabled = false;

            IsOpen    = false;
            isClosing = false;

            var fp = FindAnyObjectByType<FirstPersonController>();
            if (fp != null)
            {
                fp.canMove = true;
                fp.canLook = true;
                fp.SetCursorLocked(true);
            }

            if (currentSet?.culturalEntry != null)
                CulturalNotebook.Ensure().UnlockEntry(currentSet.culturalEntry);

            onClosedCallback?.Invoke();
        }

        void ClearSheets()
        {
            foreach (var s in activeSheets)
            {
                if (s != null) Destroy(s.gameObject);
            }
            activeSheets.Clear();
        }

        void OnGUI()
        {
            if (!IsOpen || isClosing) return;

            if (navStyle == null)
            {
                navStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize  = 15,
                    richText  = true,
                    alignment = TextAnchor.MiddleCenter
                };
            }

            float w = 780f;
            float x = (Screen.width - w) * 0.5f;
            float y = Screen.height - 44f;

            string msg = selectedIndex >= 0
                ? "<color=#F5E8CE>✦  <b>[Clic / 1-5 / ← →]</b> Changer de feuille   ·   <b>[Échap]</b> Vue d'ensemble  ✦</color>"
                : $"<color=#F5E8CE>✦  <b>[Clic sur une feuille / 1-{activeSheets.Count}]</b> Consulter   ·   <b>[Échap]</b> {currentSet?.closingPrompt ?? "Poursuivre votre promenade"}  ✦</color>";

            GUI.color = new Color(0f, 0f, 0f, 0.55f);
            GUI.Label(new Rect(x + 1, y + 1, w, 28f), msg, navStyle);
            GUI.color = Color.white;
            GUI.Label(new Rect(x, y, w, 28f), msg, navStyle);

            // Discret lien cliquable « Poursuivre votre promenade → » en bas à droite
            var closeRect = new Rect(Screen.width - 290f, Screen.height - 46f, 265f, 30f);
            if (GUI.Button(closeRect, $"<color=#E8C76A><b>{currentSet?.closingPrompt ?? "Poursuivre votre promenade"}  →</b></color>", navStyle))
            {
                Close();
            }
        }
    }
}
