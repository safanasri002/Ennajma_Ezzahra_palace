using System.Collections;
using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Cinquième découverte — « Les parfums du jardin ».
    /// Table de jardin en bois ancien dans le Jardin Persan avec un carnet botanique
    /// ouvert, deux feuilles séchées, une loupe en laiton et quatre pots en terre cuite
    /// (Romarin, Thym, Jasmin, Myrte).
    /// </summary>
    public class GardenScentsDiscovery : MonoBehaviour, IInteractable
    {
        public const string DiscoveryKey = "decouverte_05_parfums_jardin";

        [Header("Paramètres")]
        public float triggerRadius = 4.6f;
        public float fadeSpeed     = 2.2f;

        [Header("Voice-over — Les parfums du jardin")]
        [Tooltip("Narration masculine en derja tunisienne (chargée depuis Resources/Audio/Narration_Parfums_Jardin_Derja si vide).")]
        public AudioClip gardenNarrationClip;
        [Range(0.20f, 0.30f)] public float ambientSoloVolume   = 0.22f;
        [Range(0.04f, 0.08f)] public float ambientDuckedVolume = 0.05f;
        [Range(0.85f, 1.00f)] public float narrationVolume     = 0.95f;
        public float narrationDelayOnOpen = 0.35f;

        const string NarrationPlayedKey = "decouverte_05_parfums_jardin_narration_played";

        private Transform              playerTransform;
        private DiscoveryDocumentSet   documentSet;
        private float                  promptAlpha;
        private bool                   isReadingGarden;
        private GUIStyle               quoteStyle;
        private GUIStyle               decoStyle;
        private Light                  gardenWarmLight;

        void Start()
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTransform = p.transform;

            BuildDocumentSet();
            BuildGardenTable3D();
        }

        void BuildDocumentSet()
        {
            documentSet = new DiscoveryDocumentSet
            {
                discoveryId      = DiscoveryKey,
                collectionHeader = "DÉCOUVERTE V  ·  LES PARFUMS DU JARDIN",
                sheets           = new System.Collections.Generic.List<HistoricalSheetSpec>
                {
                    new HistoricalSheetSpec
                    {
                        documentType = HistoricalDocumentType.Principal,
                        sheetNumber  = "05",
                        title        = "Les parfums du jardin",
                        subtitle     = "Essences méditerranéennes autour d'Ennejma Ezzahra",
                        bodyText     =
                            "Autour du palais, les terrasses et les jardins descendent doucement vers la mer, mêlant l'ombre des feuillages à la lumière de Sidi Bou Saïd.\n\n" +
                            "Ce carnet rassemble quatre plantes emblématiques de l'environnement méditerranéen et tunisien : le romarin, le thym, le jasmin et le myrte.\n\n" +
                            "Par leurs parfums et leurs usages traditionnels, ces essences rappellent combien la nature prolonge l'architecture et participe à la sérénité du lieu.",
                        annotation   = "« Les plantes présentées ici illustrent la flore méditerranéenne caractéristique de la région. »"
                    },
                    new HistoricalSheetSpec
                    {
                        documentType      = HistoricalDocumentType.Illustree,
                        sheetNumber       = "05-A",
                        title             = "Le Romarin",
                        imageResourcePath = "Textures/Botanical_Romarin",
                        imageCaption      = "Rosmarinus officinalis — rameaux ligneux et fleurs bleu-violet",
                        bodyText          =
                            "Arbrisseau méditerranéen par excellence, le romarin se reconnaît à ses feuilles en fines aiguilles et à son parfum résineux porté par la brise marine.",
                        bottomMention     = "Planche botanique I · Flore méditerranéenne"
                    },
                    new HistoricalSheetSpec
                    {
                        documentType      = HistoricalDocumentType.Illustree,
                        sheetNumber       = "05-B",
                        title             = "Le Thym",
                        imageResourcePath = "Textures/Botanical_Thym",
                        imageCaption      = "Thymus vulgaris — touffes aromatiques et petites fleurs lilas",
                        bodyText          =
                            "Plante rustique des coteaux ensoleillés, le thym libère une fragrance chaude et sèche dès que le soleil réchauffe la pierre et la terre.",
                        bottomMention     = "Planche botanique II · Flore méditerranéenne"
                    },
                    new HistoricalSheetSpec
                    {
                        documentType      = HistoricalDocumentType.Illustree,
                        sheetNumber       = "05-C",
                        title             = "Le Jasmin",
                        imageResourcePath = "Textures/Botanical_Jasmin",
                        imageCaption      = "Jasminum officinale — tiges grimpantes et étoiles blanches",
                        bodyText          =
                            "Emblème des jardins tunisiens et des soirées d'été, le jasmin déploie de délicates fleurs blanches au parfum doux et enveloppant à la tombée du jour.",
                        bottomMention     = "Planche botanique III · Flore méditerranéenne"
                    },
                    new HistoricalSheetSpec
                    {
                        documentType      = HistoricalDocumentType.Illustree,
                        sheetNumber       = "05-D",
                        title             = "Le Myrte",
                        imageResourcePath = "Textures/Botanical_Myrte",
                        imageCaption      = "Myrtus communis — feuillage persistant luisant et fleurs blanches",
                        bodyText          =
                            "Arbuste persistant aux feuilles vernissées et aux fleurs blanches étoilées, le myrte accompagne depuis l'Antiquité les jardins méditerranéens par sa fraîcheur aromatique.",
                        bottomMention     = "Planche botanique IV · Flore méditerranéenne"
                    }
                }
            };
        }

        void Update()
        {
            bool shouldShow = false;
            float dist = 999f;

            if (playerTransform != null)
            {
                dist = Vector3.Distance(playerTransform.position, transform.position);
                if (!FloatingDocumentPresenter.IsOpen && !BaronMemoriesChallengeUI.IsOpen)
                    shouldShow = dist <= triggerRadius;
            }

            float targetAlpha = shouldShow ? 1f : 0f;
            promptAlpha = Mathf.MoveTowards(promptAlpha, targetAlpha, Time.deltaTime * fadeSpeed);

            if (gardenWarmLight != null)
            {
                float targetLight = FloatingDocumentPresenter.IsOpen
                    ? 2.2f
                    : Mathf.SmoothStep(0.35f, 1.35f, Mathf.InverseLerp(triggerRadius + 4f, 2.2f, dist));
                gardenWarmLight.intensity = Mathf.MoveTowards(gardenWarmLight.intensity, targetLight, Time.deltaTime * 2.0f);
            }
        }

        public string GetInteractionPrompt() => "";

        public bool CanInteract() => !FloatingDocumentPresenter.IsOpen && !BaronMemoriesChallengeUI.IsOpen;

        public void Interact(PlayerInteractor interactor)
        {
            if (FloatingDocumentPresenter.IsOpen || BaronMemoriesChallengeUI.IsOpen) return;
            isReadingGarden = true;
            GameState.Ensure().cluesFound.Add(DiscoveryKey);
            FloatingDocumentPresenter.Ensure().Open(documentSet, () =>
            {
                isReadingGarden = false;
                GameState.Ensure().cluesFound.Add(DiscoveryKey);
            });

            if (GameState.Ensure().cluesFound.Add(NarrationPlayedKey))
            {
                var audioService = TunisianAudioService.Ensure();
                if (!audioService.IsNarrationPlaying)
                    audioService.StartCoroutine(PlayGardenNarrationDelayed(audioService));
            }
        }

        IEnumerator PlayGardenNarrationDelayed(TunisianAudioService audioService)
        {
            if (narrationDelayOnOpen > 0f)
                yield return new WaitForSeconds(narrationDelayOnOpen);

            AudioClip clip = gardenNarrationClip != null
                ? gardenNarrationClip
                : Resources.Load<AudioClip>("Audio/Narration_Parfums_Jardin_Derja");

            if (clip != null)
            {
                audioService.PlayNarrationWithDucking(clip, ambientSoloVolume, ambientDuckedVolume, narrationVolume);
            }
        }

        void ReplayGardenNarration()
        {
            AudioClip clip = gardenNarrationClip != null
                ? gardenNarrationClip
                : Resources.Load<AudioClip>("Audio/Narration_Parfums_Jardin_Derja");

            if (clip != null)
            {
                TunisianAudioService.Ensure().PlayNarrationWithDucking(clip, ambientSoloVolume, ambientDuckedVolume, narrationVolume);
            }
        }

        void OnGUI()
        {
            if (isReadingGarden && FloatingDocumentPresenter.IsOpen)
            {
                if (decoStyle == null)
                {
                    decoStyle = new GUIStyle(GUI.skin.label)
                    {
                        fontSize  = 15,
                        richText  = true,
                        alignment = TextAnchor.MiddleCenter
                    };
                }

                if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.R)
                {
                    ReplayGardenNarration();
                    Event.current.Use();
                }

                float rw = 340f;
                float rx = (Screen.width - rw) * 0.5f;
                GUI.Label(new Rect(rx, Screen.height - 46f, rw, 28f),
                    "<color=#E8C76A>[R]</color> <color=#F7F0E2>Réécouter la narration</color>", decoStyle);
                return;
            }

            if (promptAlpha <= 0.01f || FloatingDocumentPresenter.IsOpen || BaronMemoriesChallengeUI.IsOpen) return;

            if (quoteStyle == null)
            {
                quoteStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize  = 19,
                    fontStyle = FontStyle.Italic,
                    richText  = true,
                    wordWrap  = true,
                    alignment = TextAnchor.MiddleCenter
                };
                decoStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize  = 15,
                    richText  = true,
                    alignment = TextAnchor.MiddleCenter
                };
            }

            float w = Mathf.Min(780f, Screen.width - 80f);
            float x = (Screen.width - w) * 0.5f;
            float baseY = Screen.height - 135f;

            var oldCol = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, promptAlpha);

            GUI.Label(new Rect(x, baseY - 24f, w, 24f),
                "<color=#D9B356>────────  ✦  ────────</color>", decoStyle);

            GUI.Label(new Rect(x, baseY, w, 58f),
                "<color=#F7F0E2>« Certaines histoires se racontent dans les livres... d'autres se devinent dans les parfums que le vent emporte à travers le jardin. »</color>",
                quoteStyle);

            GUI.color = oldCol;
        }

        void BuildGardenTable3D()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            var woodMat = new Material(urpLit) { color = new Color(0.28f, 0.17f, 0.09f) };
            if (woodMat.HasProperty("_Smoothness")) woodMat.SetFloat("_Smoothness", 0.22f);

            var terracottaMat = new Material(urpLit) { color = new Color(0.68f, 0.34f, 0.20f) };
            if (terracottaMat.HasProperty("_Smoothness")) terracottaMat.SetFloat("_Smoothness", 0.18f);

            var soilMat = new Material(urpLit) { color = new Color(0.18f, 0.12f, 0.08f) };

            var coverMat = new Material(urpLit) { color = new Color(0.16f, 0.24f, 0.15f) };
            var pageMat = new Material(urpLit) { color = new Color(0.95f, 0.90f, 0.78f) };
            pageMat.mainTexture = CreateBotanicalSketchTexture();

            var brassMat = new Material(urpLit) { color = new Color(0.76f, 0.59f, 0.24f) };
            if (brassMat.HasProperty("_Metallic"))   brassMat.SetFloat("_Metallic", 0.78f);
            if (brassMat.HasProperty("_Smoothness")) brassMat.SetFloat("_Smoothness", 0.52f);

            var lensMat = new Material(urpLit) { color = new Color(0.78f, 0.88f, 0.92f) };
            if (lensMat.HasProperty("_Smoothness")) lensMat.SetFloat("_Smoothness", 0.85f);

            var driedLeafMat = new Material(urpLit) { color = new Color(0.42f, 0.31f, 0.14f) };

            // Table de jardin en bois ancien
            CreatePart("Plateau_Table", PrimitiveType.Cube, new Vector3(0f, 0.78f, 0f), new Vector3(1.45f, 0.05f, 0.90f), Vector3.zero, woodMat, transform);
            CreatePart("Cadre_Table",   PrimitiveType.Cube, new Vector3(0f, 0.72f, 0f), new Vector3(1.34f, 0.07f, 0.78f), Vector3.zero, woodMat, transform);

            float lx = 0.60f, lz = 0.34f;
            CreatePart("Pied_NO", PrimitiveType.Cube, new Vector3(-lx, 0.38f,  lz), new Vector3(0.07f, 0.76f, 0.07f), Vector3.zero, woodMat, transform);
            CreatePart("Pied_NE", PrimitiveType.Cube, new Vector3( lx, 0.38f,  lz), new Vector3(0.07f, 0.76f, 0.07f), Vector3.zero, woodMat, transform);
            CreatePart("Pied_SO", PrimitiveType.Cube, new Vector3(-lx, 0.38f, -lz), new Vector3(0.07f, 0.76f, 0.07f), Vector3.zero, woodMat, transform);
            CreatePart("Pied_SE", PrimitiveType.Cube, new Vector3( lx, 0.38f, -lz), new Vector3(0.07f, 0.76f, 0.07f), Vector3.zero, woodMat, transform);

            // Carnet botanique ouvert
            var notebook = new GameObject("Carnet_Botanique");
            notebook.transform.SetParent(transform, false);
            notebook.transform.localPosition = new Vector3(-0.08f, 0.81f, -0.06f);
            notebook.transform.localEulerAngles = new Vector3(0f, -8f, 0f);

            CreatePart("Couverture_G", PrimitiveType.Cube, new Vector3(-0.15f, 0.006f, 0f), new Vector3(0.30f, 0.012f, 0.38f), new Vector3(0f, 0f, -4f), coverMat, notebook.transform);
            CreatePart("Couverture_D", PrimitiveType.Cube, new Vector3( 0.15f, 0.006f, 0f), new Vector3(0.30f, 0.012f, 0.38f), new Vector3(0f, 0f,  4f), coverMat, notebook.transform);
            CreatePart("Page_G",       PrimitiveType.Cube, new Vector3(-0.145f, 0.016f, 0f), new Vector3(0.28f, 0.010f, 0.35f), new Vector3(0f, 0f, -4f), pageMat, notebook.transform);
            CreatePart("Page_D",       PrimitiveType.Cube, new Vector3( 0.145f, 0.016f, 0f), new Vector3(0.28f, 0.010f, 0.35f), new Vector3(0f, 0f,  4f), pageMat, notebook.transform);

            // Deux feuilles séchées posées sur les pages
            CreatePart("Feuille_Sechee_1", PrimitiveType.Cube, new Vector3(-0.14f, 0.024f,  0.04f), new Vector3(0.045f, 0.003f, 0.11f), new Vector3(0f, 28f, -4f), driedLeafMat, notebook.transform);
            CreatePart("Feuille_Sechee_2", PrimitiveType.Cube, new Vector3( 0.17f, 0.024f, -0.05f), new Vector3(0.038f, 0.003f, 0.09f), new Vector3(0f, -34f, 4f), driedLeafMat, notebook.transform);

            // Loupe en laiton à côté du carnet
            var loupe = new GameObject("Loupe_Laiton");
            loupe.transform.SetParent(transform, false);
            loupe.transform.localPosition = new Vector3(0.36f, 0.815f, -0.14f);
            loupe.transform.localEulerAngles = new Vector3(0f, 32f, 0f);
            CreatePart("Loupe_Cercle",  PrimitiveType.Cylinder, new Vector3(0f, 0.008f, 0f), new Vector3(0.11f, 0.007f, 0.11f), Vector3.zero, brassMat, loupe.transform);
            CreatePart("Loupe_Verre",   PrimitiveType.Cylinder, new Vector3(0f, 0.009f, 0f), new Vector3(0.09f, 0.006f, 0.09f), Vector3.zero, lensMat,  loupe.transform);
            CreatePart("Loupe_Manche",  PrimitiveType.Cylinder, new Vector3(0f, 0.008f, -0.11f), new Vector3(0.022f, 0.075f, 0.022f), new Vector3(90f, 0f, 0f), brassMat, loupe.transform);

            // Quatre pots en terre cuite avec plantes méditerranéennes reconnaissables
            BuildPlantPot("Pot_Romarin", new Vector3(-0.52f, 0.805f,  0.22f), terracottaMat, soilMat, PlantKind.Romarin, urpLit);
            BuildPlantPot("Pot_Thym",    new Vector3(-0.20f, 0.805f,  0.27f), terracottaMat, soilMat, PlantKind.Thym,    urpLit);
            BuildPlantPot("Pot_Jasmin",  new Vector3( 0.22f, 0.805f,  0.26f), terracottaMat, soilMat, PlantKind.Jasmin,  urpLit);
            BuildPlantPot("Pot_Myrte",   new Vector3( 0.54f, 0.805f,  0.19f), terracottaMat, soilMat, PlantKind.Myrte,   urpLit);

            // Lumière douce sur la table botanique
            var lightGo = new GameObject("Lumiere_Table_Botanique");
            lightGo.transform.SetParent(transform, false);
            lightGo.transform.localPosition = new Vector3(0f, 1.9f, -0.25f);
            gardenWarmLight = lightGo.AddComponent<Light>();
            gardenWarmLight.type      = LightType.Point;
            gardenWarmLight.color     = new Color(1.0f, 0.90f, 0.68f);
            gardenWarmLight.range     = 7.0f;
            gardenWarmLight.intensity = 0.7f;

            var col = gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.7f, 0f);
            col.size   = new Vector3(1.8f, 1.5f, 1.4f);
        }

        enum PlantKind { Romarin, Thym, Jasmin, Myrte }

        void BuildPlantPot(string name, Vector3 localPos, Material potMat, Material soilMat, PlantKind kind, Shader urpLit)
        {
            var pot = new GameObject(name);
            pot.transform.SetParent(transform, false);
            pot.transform.localPosition = localPos;

            CreatePart("Corps_Pot",   PrimitiveType.Cylinder, new Vector3(0f, 0.08f, 0f),  new Vector3(0.17f, 0.08f, 0.17f), Vector3.zero, potMat,  pot.transform);
            CreatePart("Rebord_Pot",  PrimitiveType.Cylinder, new Vector3(0f, 0.155f, 0f), new Vector3(0.19f, 0.015f, 0.19f), Vector3.zero, potMat, pot.transform);
            CreatePart("Terre",       PrimitiveType.Cylinder, new Vector3(0f, 0.145f, 0f), new Vector3(0.155f, 0.012f, 0.155f), Vector3.zero, soilMat, pot.transform);

            if (kind == PlantKind.Romarin)
            {
                var leafMat = new Material(urpLit) { color = new Color(0.16f, 0.34f, 0.22f) };
                var flowerMat = new Material(urpLit) { color = new Color(0.55f, 0.62f, 0.88f) };
                for (int i = 0; i < 6; i++)
                {
                    float ang = i * 60f * Mathf.Deg2Rad;
                    Vector3 p = new Vector3(Mathf.Cos(ang) * 0.03f, 0.24f, Mathf.Sin(ang) * 0.03f);
                    CreatePart($"Brin_{i}", PrimitiveType.Capsule, p, new Vector3(0.028f, 0.12f, 0.028f), new Vector3(Mathf.Sin(ang) * 14f, 0f, -Mathf.Cos(ang) * 14f), leafMat, pot.transform);
                    CreatePart($"Fleur_{i}", PrimitiveType.Sphere, p + Vector3.up * 0.09f, new Vector3(0.022f, 0.022f, 0.022f), Vector3.zero, flowerMat, pot.transform);
                }
            }
            else if (kind == PlantKind.Thym)
            {
                var leafMat = new Material(urpLit) { color = new Color(0.28f, 0.38f, 0.26f) };
                var flowerMat = new Material(urpLit) { color = new Color(0.76f, 0.62f, 0.82f) };
                for (int i = 0; i < 7; i++)
                {
                    float ang = i * (360f / 7f) * Mathf.Deg2Rad;
                    float r = (i == 0) ? 0f : 0.045f;
                    Vector3 p = new Vector3(Mathf.Cos(ang) * r, 0.19f, Mathf.Sin(ang) * r);
                    CreatePart($"Touffe_{i}", PrimitiveType.Sphere, p, new Vector3(0.065f, 0.05f, 0.065f), Vector3.zero, leafMat, pot.transform);
                    CreatePart($"Fleur_{i}", PrimitiveType.Sphere, p + Vector3.up * 0.03f, new Vector3(0.018f, 0.018f, 0.018f), Vector3.zero, flowerMat, pot.transform);
                }
            }
            else if (kind == PlantKind.Jasmin)
            {
                var leafMat = new Material(urpLit) { color = new Color(0.18f, 0.42f, 0.18f) };
                var whiteMat = new Material(urpLit) { color = new Color(0.98f, 0.97f, 0.94f) };
                for (int i = 0; i < 5; i++)
                {
                    float ang = i * 72f * Mathf.Deg2Rad;
                    Vector3 p = new Vector3(Mathf.Cos(ang) * 0.045f, 0.25f, Mathf.Sin(ang) * 0.045f);
                    CreatePart($"Tige_{i}", PrimitiveType.Capsule, p, new Vector3(0.035f, 0.13f, 0.035f), new Vector3(Mathf.Sin(ang) * 24f, 0f, -Mathf.Cos(ang) * 24f), leafMat, pot.transform);
                    CreatePart($"Etoile_{i}", PrimitiveType.Sphere, p + new Vector3(Mathf.Cos(ang) * 0.03f, 0.09f, Mathf.Sin(ang) * 0.03f), new Vector3(0.032f, 0.016f, 0.032f), Vector3.zero, whiteMat, pot.transform);
                }
            }
            else
            {
                var leafMat = new Material(urpLit) { color = new Color(0.11f, 0.28f, 0.14f) };
                var whiteMat = new Material(urpLit) { color = new Color(0.96f, 0.95f, 0.90f) };
                for (int i = 0; i < 6; i++)
                {
                    float ang = i * 60f * Mathf.Deg2Rad;
                    float r = (i == 0) ? 0f : 0.045f;
                    Vector3 p = new Vector3(Mathf.Cos(ang) * r, 0.23f, Mathf.Sin(ang) * r);
                    CreatePart($"Feuillage_{i}", PrimitiveType.Sphere, p, new Vector3(0.075f, 0.09f, 0.075f), Vector3.zero, leafMat, pot.transform);
                    CreatePart($"Fleur_{i}", PrimitiveType.Sphere, p + Vector3.up * 0.045f, new Vector3(0.022f, 0.022f, 0.022f), Vector3.zero, whiteMat, pot.transform);
                }
            }
        }

        Texture2D CreateBotanicalSketchTexture()
        {
            const int W = 256, H = 320;
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var cols = new Color[W * H];
            Color paper = new Color(0.94f, 0.89f, 0.77f);
            Color ink   = new Color(0.32f, 0.22f, 0.14f);
            Color sage  = new Color(0.24f, 0.36f, 0.22f);

            for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                Color c = paper;
                if (x > 18 && x < W - 18 && (y == 22 || y == H - 22)) c = ink;
                if (y > 22 && y < H - 22 && (x == 18 || x == W - 18)) c = ink;

                // Tige et feuilles stylisées à l'encre
                if (Mathf.Abs(x - 128) <= 1 && y > 70 && y < 235) c = ink;
                for (int k = 0; k < 5; k++)
                {
                    int ly = 95 + k * 28;
                    int dir = (k % 2 == 0) ? -1 : 1;
                    float dx = (x - (128 + dir * 24)) / 22f;
                    float dy = (y - ly) / 9f;
                    if (dx * dx + dy * dy < 1f) c = sage;
                }

                // Lignes de notes botaniques
                if (y > 32 && y < 60 && y % 9 == 0 && x > 38 && x < W - 38) c = ink;
                cols[y * W + x] = c;
            }
            tex.SetPixels(cols);
            tex.Apply();
            return tex;
        }

        static GameObject CreatePart(string name, PrimitiveType type, Vector3 localPos, Vector3 localScale, Vector3 localEuler, Material mat, Transform parent = null)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            go.transform.localEulerAngles = localEuler;
            var r = go.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial = mat;
            var c = go.GetComponent<Collider>();
            if (c != null) Object.Destroy(c);
            return go;
        }
    }
}
