using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Ennejma
{
    /// <summary>
    /// Livre ancien flottant d'Ennejma Ezzahra — expérience narrative immersive.
    /// Inspiré d'un grand ouvrage historique ouvert à deux ailes galbées :
    ///  1. Idle     — Posé fermé sur son lutrin dans la Skifa.
    ///  2. Rising   — S'élève et vient flotter devant la caméra du joueur.
    ///  3. Opening  — S'ouvre en 3D en deux ailes symétriques avec courbure des pages.
    ///  4. GoldenFX — Lumière dorée chaude, particules et halo géométrique depuis la reliure.
    ///  5. Reading  — Double page parfaitement lisible devant le joueur (palais visible derrière).
    ///  6. Closing  — Se referme en 3D et regagne doucement son lutrin.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class AncientBookController : MonoBehaviour, IInteractable
    {
        [Header("Références 3D (auto-créées)")]
        public Transform bookVisualRoot;
        public Transform leftWingPivot;
        public Transform rightWingPivot;
        public Light goldenLight;
        public ParticleSystem goldenParticles;
        ParticleSystem bokehParticles;
        ParticleSystem mistParticles;
        ParticleSystem rayParticles;
        AudioSource bookAudioSource;

        [Header("Texte — Double page")]
        GameObject leftTextObj;
        GameObject rightTextObj;

        [Header("Paramètres devant la caméra")]
        public Vector3 heldLocalPosition = new Vector3(0f, -0.045f, 0.39f);
        public Vector3 heldLocalEuler    = new Vector3(-58f, 0f, 0f);
        public float   readingFOV        = 58f;

        [Header("Durées d'animation (total ≈ 8.5s)")]
        public float riseDuration     = 1.05f;
        public float openDuration     = 1.45f;
        public float flipDuration     = 2.50f;
        public float goldenFXDuration = 3.20f;
        public float closeDuration    = 0.85f;

        [Header("Quête")]
        public CulturalEntryData unlockNotebookEntry;

        [Header("Narration & Ambiance")]
        [Tooltip("Fichier vocal masculin en derja tunisienne (chargé depuis Resources/Audio/Narration_Intro_Ennejma_Derja si vide).")]
        public AudioClip introNarrationClip;
        [Range(0.20f, 0.30f)] public float ambientSoloVolume = 0.24f;
        [Range(0.04f, 0.08f)] public float ambientDuckedVolume = 0.06f;
        [Range(0.85f, 1.00f)] public float narrationVolume = 0.95f;
        public float narrationDelayAfterOpen = 0.45f;

        const string IntroNarrationPlayedKey = "intro_book_narration_played";

        enum BookState { Idle, Rising, Opening, FlippingPages, GoldenFX, Reading, Closing }
        BookState state = BookState.Idle;

        readonly Transform[] flippingPages = new Transform[3];
        readonly bool[]      pageSoundPlayed = new bool[3];
        bool breathSoundPlayed;
        bool peakResonancePlayed;

        Vector3    restWorldPos;
        Quaternion restWorldRot;
        float      animProgress;
        int        openedAtFrame = -1;
        float      originalFOV;

        FirstPersonController playerController;
        Camera                playerCamera;
        Transform             cameraAnchor;

        static readonly string LeftPageText =
            "<b>✦  Ennejma Ezzahra  ✦</b>\n\n" +
            "<i>À celui ou celle qui, un jour,\n" +
            "saura écouter les pierres.</i>\n\n" +
            "Certains édifices gardent en eux\n" +
            "une mémoire plus profonde que\n" +
            "leurs murs.\n\n" +
            "Au début du XXe siècle, sur les\n" +
            "hauteurs de Sidi Bou Saïd, le Baron\n" +
            "Rodolphe d'Erlanger érigea ce\n" +
            "palais entre ciel, mer et arts\n" +
            "arabo-andalous — peinture,\n" +
            "architecture et musique arabe.";

        static readonly string RightPageText =
            "Chaque arcade et chaque zellige\n" +
            "porte la trace d'un secret :\n\n" +
            "<color=#6B3008><i>• La géométrie gravée dans la pierre.\n" +
            "• La lumière sur les mosaïques.\n" +
            "• La mélodie du Malouf sous les arches.\n" +
            "• La mémoire de l'étoile au seuil.</i></color>\n\n" +
            "Quatre traces séparées par le temps,\n" +
            "à réunir par celui qui saura voir.\n\n" +
            "<b>Commence par observer les murs.</b>\n\n" +
            "<i>— Reconstitution inspirée de\n" +
            "l'histoire d'Ennejma Ezzahra.</i>";

        void Awake()
        {
            restWorldPos = transform.position;
            restWorldRot = transform.rotation;
        }

        void Start()
        {
            BuildBook3D();
            BuildGoldenFX();
            BuildDoublePageText();

            SetClosedPose();
            HideFlippingPages();
            if (goldenLight != null) { goldenLight.intensity = 0f; goldenLight.gameObject.SetActive(false); }
            SetParticlesActive(false);
            if (leftTextObj  != null) leftTextObj.SetActive(false);
            if (rightTextObj != null) rightTextObj.SetActive(false);
        }

        void SetParticlesActive(bool active)
        {
            ParticleSystem[] systems = { goldenParticles, bokehParticles, mistParticles, rayParticles };
            foreach (var ps in systems)
            {
                if (ps == null) continue;
                if (active)
                {
                    ps.gameObject.SetActive(true);
                    ps.Play();
                }
                else
                {
                    ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    ps.gameObject.SetActive(false);
                }
            }
        }

        void StopParticlesEmitting()
        {
            ParticleSystem[] systems = { goldenParticles, bokehParticles, mistParticles, rayParticles };
            foreach (var ps in systems)
            {
                if (ps != null) ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        void PlayBookAudio(AudioClip clip, float volume = 0.75f)
        {
            if (bookAudioSource != null && clip != null)
                bookAudioSource.PlayOneShot(clip, volume);
        }

        void Update()
        {
            switch (state)
            {
                case BookState.Idle:          UpdateIdle();          break;
                case BookState.Rising:        UpdateRising();        break;
                case BookState.Opening:       UpdateOpening();       break;
                case BookState.FlippingPages: UpdateFlippingPages(); break;
                case BookState.GoldenFX:      UpdateGoldenFX();      break;
                case BookState.Reading:       UpdateReading();       break;
                case BookState.Closing:       UpdateClosing();       break;
            }
        }

        void UpdateIdle()
        {
            // Subtile respiration sur le lutrin
            if (bookVisualRoot != null)
            {
                float hover = Mathf.Sin(Time.time * 1.4f) * 0.004f;
                bookVisualRoot.localPosition = new Vector3(0f, hover, 0f);
            }
        }

        void UpdateRising()
        {
            animProgress += Time.deltaTime / Mathf.Max(0.05f, riseDuration);
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(animProgress));

            if (cameraAnchor != null && bookVisualRoot != null)
            {
                Vector3 targetPos    = cameraAnchor.TransformPoint(heldLocalPosition);
                Quaternion targetRot = cameraAnchor.rotation * Quaternion.Euler(heldLocalEuler);

                bookVisualRoot.position = Vector3.Lerp(restWorldPos, targetPos, t);
                bookVisualRoot.rotation = Quaternion.Slerp(restWorldRot, targetRot, t);
            }

            if (playerCamera != null)
                playerCamera.fieldOfView = Mathf.Lerp(originalFOV, readingFOV, t);

            if (animProgress >= 1f)
            {
                AttachVisualToCamera();
                state             = BookState.Opening;
                animProgress      = 0f;
                breathSoundPlayed = false;
                // 2. Bruit réaliste et doux d'une ancienne reliure qui s'ouvre
                PlayBookAudio(TunisianAudioService.GetBookBindingCreakClip(), 0.75f);
            }
        }

        void UpdateOpening()
        {
            animProgress += Time.deltaTime / Mathf.Max(0.05f, openDuration);
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(animProgress));

            // Déploiement symétrique des deux ailes
            ApplyOpenProgress(t);

            // 3. Lumière dorée apparaît → montée progressive d'un souffle mystérieux
            if (t > 0.35f && goldenLight != null)
            {
                if (!goldenLight.gameObject.activeSelf) goldenLight.gameObject.SetActive(true);
                if (!breathSoundPlayed)
                {
                    breathSoundPlayed = true;
                    PlayBookAudio(TunisianAudioService.GetMysteriousBreathClip(), 0.65f);
                }
                float lt = (t - 0.35f) / 0.65f;
                goldenLight.intensity = Mathf.Lerp(0f, 1.3f, lt);
            }

            if (animProgress >= 1f)
            {
                ApplyOpenProgress(1f);

                // 4. Particules dorées multicouches + petits scintillements cristallins
                SetParticlesActive(true);
                PlayBookAudio(TunisianAudioService.GetCrystalSparklesClip(), 0.60f);

                for (int i = 0; i < flippingPages.Length; i++)
                {
                    pageSoundPlayed[i] = false;
                    if (flippingPages[i] != null)
                    {
                        flippingPages[i].gameObject.SetActive(true);
                        flippingPages[i].localPosition = new Vector3(0f, AncientBookMeshBuilder.PageThick + 0.008f, 0f);
                        flippingPages[i].localRotation = Quaternion.Euler(0f, 0f, 10f);
                    }
                }

                state        = BookState.FlippingPages;
                animProgress = 0f;
            }
        }

        void UpdateFlippingPages()
        {
            animProgress += Time.deltaTime / Mathf.Max(0.1f, flipDuration);
            float t = Mathf.Clamp01(animProgress);

            ApplyHeldFloatSway();

            // Défilement échelonné de 3 pages de droite (10°) vers la gauche (170°)
            for (int i = 0; i < flippingPages.Length; i++)
            {
                var p = flippingPages[i];
                if (p == null) continue;

                float tStart = i * 0.24f;
                float u = Mathf.Clamp01((t - tStart) / 0.52f);
                float smoothU = Mathf.SmoothStep(0f, 1f, u);

                if (u > 0.02f && !pageSoundPlayed[i])
                {
                    pageSoundPlayed[i] = true;
                    PlayBookAudio(TunisianAudioService.GetSinglePageFlipClip(), 0.68f);
                }

                float angle = Mathf.Lerp(10f, 170f, smoothU);
                float liftY = AncientBookMeshBuilder.PageThick + 0.008f + Mathf.Sin(smoothU * Mathf.PI) * 0.012f;
                p.localPosition = new Vector3(0f, liftY, 0f);
                p.localRotation = Quaternion.Euler(0f, 0f, angle);
            }

            if (goldenLight != null)
                goldenLight.intensity = Mathf.Lerp(1.0f, 1.7f, t);

            if (animProgress >= 1f)
            {
                HideFlippingPages();
                peakResonancePlayed = false;
                state        = BookState.GoldenFX;
                animProgress = 0f;
            }
        }

        void HideFlippingPages()
        {
            for (int i = 0; i < flippingPages.Length; i++)
            {
                if (flippingPages[i] != null)
                    flippingPages[i].gameObject.SetActive(false);
            }
        }

        void UpdateGoldenFX()
        {
            animProgress += Time.deltaTime / Mathf.Max(0.05f, goldenFXDuration);
            float t = Mathf.Clamp01(animProgress);

            ApplyHeldFloatSway();

            // Halo doré et lumière : montent en intensité puis s'estompent doucement
            float bell = Mathf.Sin(t * Mathf.PI);
            if (goldenLight != null)
                goldenLight.intensity = Mathf.Lerp(0.65f, 3.4f, bell);

            // 5. Au sommet du portail → résonance magique profonde + note discrète de Qanun/Oud
            if (t > 0.35f && !peakResonancePlayed)
            {
                peakResonancePlayed = true;
                PlayBookAudio(TunisianAudioService.GetPortalPeakQanunClip(), 0.72f);
            }

            // Révélation claire du texte une fois l'effet maximal passé
            if (t > 0.62f)
            {
                if (leftTextObj  != null && !leftTextObj.activeSelf)  leftTextObj.SetActive(true);
                if (rightTextObj != null && !rightTextObj.activeSelf) rightTextObj.SetActive(true);
            }

            if (animProgress >= 1f)
            {
                if (goldenLight != null) goldenLight.intensity = 0.50f; // Lueur chaude douce pour la lecture
                StopParticlesEmitting();

                // 6. Portail disparaît & lettre révélée → dernière note douce prolongée
                PlayBookAudio(TunisianAudioService.GetFinalRevealNoteClip(), 0.65f);

                openedAtFrame = Time.frameCount;
                state = BookState.Reading;
                TriggerBookOpenedAudio();
            }
        }

        void TriggerBookOpenedAudio()
        {
            var audioService = TunisianAudioService.Ensure();
            audioService.StartBackgroundMusicFadeIn(ambientSoloVolume);

            if (GameState.Ensure().cluesFound.Add(IntroNarrationPlayedKey))
            {
                audioService.StartCoroutine(PlayIntroNarrationDelayed(audioService));
            }
        }

        IEnumerator PlayIntroNarrationDelayed(TunisianAudioService audioService)
        {
            if (narrationDelayAfterOpen > 0f)
                yield return new WaitForSeconds(narrationDelayAfterOpen);

            AudioClip clip = introNarrationClip != null
                ? introNarrationClip
                : Resources.Load<AudioClip>("Audio/Narration_Intro_Ennejma_Derja");

            if (clip != null)
            {
                audioService.PlayNarrationWithDucking(clip, ambientSoloVolume, ambientDuckedVolume, narrationVolume);
            }
        }

        void UpdateReading()
        {
            ApplyHeldFloatSway();

            if (Time.frameCount > openedAtFrame + 2 && (InputBridge.EscapePressed() || InputBridge.InteractPressed()))
            {
                CloseBook();
            }
        }

        void UpdateClosing()
        {
            animProgress += Time.deltaTime / Mathf.Max(0.05f, closeDuration);
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(animProgress));

            // Refermer les deux ailes
            ApplyOpenProgress(1f - t);

            // Ramener le livre sur son lutrin
            if (cameraAnchor != null && bookVisualRoot != null)
            {
                Vector3 heldWorld    = cameraAnchor.TransformPoint(heldLocalPosition);
                Quaternion heldRot   = cameraAnchor.rotation * Quaternion.Euler(heldLocalEuler);
                bookVisualRoot.position = Vector3.Lerp(heldWorld, restWorldPos, t);
                bookVisualRoot.rotation = Quaternion.Slerp(heldRot, restWorldRot, t);
            }

            if (goldenLight != null)
                goldenLight.intensity = Mathf.Lerp(0.55f, 0f, t);

            if (playerCamera != null)
                playerCamera.fieldOfView = Mathf.Lerp(readingFOV, originalFOV, t);

            if (animProgress >= 1f)
            {
                SetClosedPose();
                if (bookVisualRoot != null)
                {
                    bookVisualRoot.SetParent(transform, true);
                    bookVisualRoot.localPosition = Vector3.zero;
                    bookVisualRoot.localRotation = Quaternion.identity;
                }

                if (goldenLight != null) goldenLight.gameObject.SetActive(false);
                SetParticlesActive(false);

                if (playerCamera != null) playerCamera.fieldOfView = originalFOV;
                if (playerController != null)
                {
                    playerController.canMove = true;
                    playerController.canLook = true;
                }

                if (unlockNotebookEntry != null)
                    CulturalNotebook.Ensure().UnlockEntry(unlockNotebookEntry);
                QuestJournalHUD.Instance?.CompleteCurrentStep();

                state = BookState.Idle;
            }
        }

        void AttachVisualToCamera()
        {
            if (cameraAnchor == null || bookVisualRoot == null) return;
            bookVisualRoot.SetParent(cameraAnchor, true);
            bookVisualRoot.localPosition = heldLocalPosition;
            bookVisualRoot.localRotation = Quaternion.Euler(heldLocalEuler);
        }

        void ApplyHeldFloatSway()
        {
            if (bookVisualRoot == null) return;
            float swayX = Mathf.Cos(Time.time * 1.1f) * 0.0018f;
            float swayY = Mathf.Sin(Time.time * 1.5f) * 0.0028f;
            float swayR = Mathf.Sin(Time.time * 1.2f) * 0.5f;
            bookVisualRoot.localPosition = heldLocalPosition + new Vector3(swayX, swayY, 0f);
            bookVisualRoot.localRotation = Quaternion.Euler(heldLocalEuler) * Quaternion.Euler(0f, swayR, 0f);
        }

        void SetClosedPose() => ApplyOpenProgress(0f);

        void ApplyOpenProgress(float openT)
        {
            float closedTopY = AncientBookMeshBuilder.PageThick * 1.35f;
            if (leftWingPivot != null)
            {
                float zAngle = Mathf.Lerp(-180f, -10f, openT);
                float yPos   = Mathf.Lerp(closedTopY, 0f, openT);
                leftWingPivot.localPosition = new Vector3(0f, yPos, 0f);
                leftWingPivot.localRotation = Quaternion.Euler(0f, 0f, zAngle);
            }
            if (rightWingPivot != null)
            {
                float zAngle = Mathf.Lerp(0f, 10f, openT);
                rightWingPivot.localPosition = Vector3.zero;
                rightWingPivot.localRotation = Quaternion.Euler(0f, 0f, zAngle);
            }
        }

        public void CloseBook()
        {
            if (state != BookState.Reading) return;

            if (leftTextObj  != null) leftTextObj.SetActive(false);
            if (rightTextObj != null) rightTextObj.SetActive(false);
            if (bookAudioSource != null) bookAudioSource.Stop();

            if (bookVisualRoot != null)
                bookVisualRoot.SetParent(null, true);

            state        = BookState.Closing;
            animProgress = 0f;
            PlayBookAudio(TunisianAudioService.GetBookBindingCreakClip(), 0.55f);
        }

        public string GetInteractionPrompt()
        {
            if (state == BookState.Idle)
                return "[E] Ouvrir le livre ancien (فتح الكتاب القديم)";
            return "";
        }

        public bool CanInteract() => state == BookState.Idle;

        public void Interact(PlayerInteractor interactor)
        {
            if (state != BookState.Idle) return;

            playerController = interactor.GetComponent<FirstPersonController>();
            playerCamera     = Camera.main;
            if (playerCamera == null && playerController != null)
                playerCamera = playerController.GetComponentInChildren<Camera>();

            if (playerCamera == null) return;

            var anchor = playerCamera.transform.Find("BookInspectionAnchor");
            if (anchor == null)
            {
                var anchorGo = new GameObject("BookInspectionAnchor");
                anchorGo.transform.SetParent(playerCamera.transform, false);
                anchor = anchorGo.transform;
            }
            cameraAnchor = anchor;

            originalFOV  = playerCamera.fieldOfView;
            restWorldPos = transform.position;
            restWorldRot = transform.rotation;

            if (playerController != null)
            {
                playerController.canMove = false;
                playerController.canLook = false;
            }

            if (bookVisualRoot != null)
                bookVisualRoot.SetParent(null, true);

            if (bookAudioSource != null) bookAudioSource.Stop();
            state        = BookState.Rising;
            animProgress = 0f;
            // 1. Le livre commence à flotter → léger froissement de pages et craquement subtil du cuir
            PlayBookAudio(TunisianAudioService.GetBookFloatLeatherClip(), 0.78f);
        }

        void OnGUI()
        {
            if (state != BookState.Reading && state != BookState.GoldenFX) return;

            float w = 480f;
            float h = 28f;
            float x = (Screen.width  - w) * 0.5f;
            float y = Screen.height - 42f;

            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize  = 14,
                richText  = true,
                alignment = TextAnchor.MiddleCenter,
                normal    = { textColor = new Color(0.95f, 0.88f, 0.72f, 0.92f) }
            };

            GUI.color = new Color(0f, 0f, 0f, 0.55f);
            GUI.Label(new Rect(x + 1, y + 1, w, h), "✦ [E / Échap] Refermer le livre — إغلاق الكتاب ✦", style);
            GUI.color = Color.white;
            GUI.Label(new Rect(x, y, w, h), "<color=#F5E0A0>✦ <b>[E / Échap]</b> Refermer le livre — إغلاق الكتاب ✦</color>", style);
        }

        // ─────────────────────────────────────────────── CONSTRUCTION 3D

        void BuildBook3D()
        {
            var rootGo = new GameObject("Livre_Visuel_3D");
            rootGo.transform.SetParent(transform, false);
            bookVisualRoot = rootGo.transform;

            var leatherMat = AncientBookMeshBuilder.CreateLeatherCoverMaterial();
            var pagesMat   = AncientBookMeshBuilder.CreatePagesMaterial();
            var brassMat   = AncientBookMeshBuilder.CreateBrassCornerMaterial();

            // Dos de reliure central
            var spineGo = new GameObject("Reliure_Centrale");
            spineGo.transform.SetParent(bookVisualRoot, false);
            spineGo.AddComponent<MeshFilter>().sharedMesh = AncientBookMeshBuilder.CreateSpineCradleMesh();
            spineGo.AddComponent<MeshRenderer>().material = leatherMat;

            // Aile Droite (fixe à l'ouverture, s'incline de +10°)
            var rightGo = new GameObject("Aile_Droite_Pivot");
            rightGo.transform.SetParent(bookVisualRoot, false);
            rightWingPivot = rightGo.transform;
            BuildWing(rightWingPivot, true, leatherMat, pagesMat, brassMat);

            // Aile Gauche (pliée à -180° au repos, s'ouvre à -10°)
            var leftGo = new GameObject("Aile_Gauche_Pivot");
            leftGo.transform.SetParent(bookVisualRoot, false);
            leftWingPivot = leftGo.transform;
            BuildWing(leftWingPivot, false, leatherMat, pagesMat, brassMat);

            // 3 pages tournantes pour l'animation de défilement à l'ouverture
            Mesh flipMesh = AncientBookMeshBuilder.CreateSingleFlippingPageMesh();
            for (int i = 0; i < flippingPages.Length; i++)
            {
                var fpGo = new GameObject($"Page_Tournante_{i + 1}");
                fpGo.transform.SetParent(bookVisualRoot, false);
                fpGo.AddComponent<MeshFilter>().sharedMesh = flipMesh;
                fpGo.AddComponent<MeshRenderer>().material = pagesMat;
                fpGo.SetActive(false);
                flippingPages[i] = fpGo.transform;
            }
        }

        void BuildWing(Transform parent, bool isRight, Material leatherMat, Material pagesMat, Material brassMat)
        {
            float sign = isRight ? 1f : -1f;
            float w = AncientBookMeshBuilder.WingWidth;
            float l = AncientBookMeshBuilder.BookLength;
            float c = AncientBookMeshBuilder.CoverThick;

            var cover = new GameObject(isRight ? "Couverture_Droite" : "Couverture_Gauche");
            cover.transform.SetParent(parent, false);
            cover.AddComponent<MeshFilter>().sharedMesh = AncientBookMeshBuilder.CreateCoverWingMesh(isRight);
            cover.AddComponent<MeshRenderer>().material = leatherMat;

            var pages = new GameObject(isRight ? "Pages_Droite" : "Pages_Gauche");
            pages.transform.SetParent(parent, false);
            pages.AddComponent<MeshFilter>().sharedMesh = AncientBookMeshBuilder.CreatePageWingMesh(isRight);
            pages.AddComponent<MeshRenderer>().material = pagesMat;

            // Coins en laiton sur les angles extérieurs de la couverture
            float cs = 0.016f;
            float outerX = (w + AncientBookMeshBuilder.CoverMargin - cs * 0.5f) * sign;
            float halfZ  = (l * 0.5f + AncientBookMeshBuilder.CoverMargin - cs * 0.5f);
            for (int zSign = -1; zSign <= 1; zSign += 2)
            {
                var corner = GameObject.CreatePrimitive(PrimitiveType.Cube);
                corner.name = "Coin_Laiton";
                corner.transform.SetParent(parent, false);
                corner.transform.localPosition = new Vector3(outerX, -c * 0.5f, halfZ * zSign);
                corner.transform.localScale    = new Vector3(cs, c * 1.15f, cs);
                corner.GetComponent<MeshRenderer>().material = brassMat;
                Object.Destroy(corner.GetComponent<BoxCollider>());
            }
        }

        void BuildGoldenFX()
        {
            // AudioSource spatialisée sur le livre (transitions douces, sans accumulation)
            bookAudioSource = bookVisualRoot.gameObject.AddComponent<AudioSource>();
            bookAudioSource.playOnAwake  = false;
            bookAudioSource.spatialBlend = 0.75f;
            bookAudioSource.minDistance  = 0.4f;
            bookAudioSource.maxDistance  = 8.0f;
            bookAudioSource.volume       = 0.85f;

            // Lumière dorée chaude au-dessus de la reliure centrale
            var lightGo = new GameObject("Lumiere_Or_Livre");
            lightGo.transform.SetParent(bookVisualRoot, false);
            lightGo.transform.localPosition = new Vector3(0f, 0.14f, 0f);
            goldenLight = lightGo.AddComponent<Light>();
            goldenLight.type      = LightType.Point;
            goldenLight.color     = new Color(1.0f, 0.80f, 0.36f);
            goldenLight.range     = 3.5f;
            goldenLight.intensity = 0f;
            goldenLight.shadows   = LightShadows.None;

            Material dustMat  = CreateAdditiveParticleMaterial(CreateSoftGlowTexture(64));
            Material bokehMat = CreateAdditiveParticleMaterial(CreateBokehOrbTexture(64));
            Material rayMat   = CreateAdditiveParticleMaterial(CreateRayTexture(32, 128));

            // 1. RUBAN DE POUSSIÈRE D'OR FINE AVEC TRAÎNÉES SOYEUSES (présent et lumineux)
            goldenParticles = CreateParticleLayer(
                "Particules_Poussiere_Or", new Vector3(0f, 0.025f, 0f),
                maxParticles: 360, rate: 105f,
                lifeMin: 1.6f, lifeMax: 2.8f,
                speedMin: 0.020f, speedMax: 0.070f,
                sizeMin: 0.0014f, sizeMax: 0.0045f,
                c1: new Color(1.35f, 1.12f, 0.55f, 1.0f),
                c2: new Color(1.15f, 0.78f, 0.22f, 0.85f),
                noiseStrength: 0.065f, orbitalY: 0.50f, mat: dustMat);

            var trails = goldenParticles.trails;
            trails.enabled          = true;
            trails.ratio            = 0.45f;
            trails.lifetime         = 0.34f;
            trails.minVertexDistance = 0.004f;
            trails.widthOverTrail   = new ParticleSystem.MinMaxCurve(0.0022f, new AnimationCurve(
                new Keyframe(0f, 1f), new Keyframe(1f, 0f)));
            var dustRend = goldenParticles.GetComponent<ParticleSystemRenderer>();
            dustRend.trailMaterial = dustMat;

            // 2. ORBES BOKEH OPTIQUES DORÉS (plus nombreux et lumineux)
            bokehParticles = CreateParticleLayer(
                "Particules_Bokeh_Or", new Vector3(0f, 0.035f, 0.01f),
                maxParticles: 52, rate: 15f,
                lifeMin: 1.8f, lifeMax: 3.0f,
                speedMin: 0.012f, speedMax: 0.038f,
                sizeMin: 0.010f, sizeMax: 0.026f,
                c1: new Color(1.20f, 0.95f, 0.45f, 0.36f),
                c2: new Color(1.05f, 0.70f, 0.20f, 0.18f),
                noiseStrength: 0.026f, orbitalY: 0.22f, mat: bokehMat);

            // 3. BRUME AMBRÉE CHAUDE (halo atmosphérique doré bien visible)
            mistParticles = CreateParticleLayer(
                "Particules_Brume_Or", new Vector3(0f, 0.03f, 0f),
                maxParticles: 22, rate: 7f,
                lifeMin: 2.0f, lifeMax: 3.2f,
                speedMin: 0.008f, speedMax: 0.022f,
                sizeMin: 0.060f, sizeMax: 0.115f,
                c1: new Color(1.15f, 0.84f, 0.34f, 0.11f),
                c2: new Color(0.95f, 0.60f, 0.18f, 0.05f),
                noiseStrength: 0.018f, orbitalY: 0.08f, mat: dustMat);

            // 4. FAISCEAUX DE LUMIÈRE VOLUMÉTRIQUES (prononcés et majestueux)
            rayParticles = CreateParticleLayer(
                "Particules_Rayons_Or", new Vector3(0f, 0.018f, 0f),
                maxParticles: 22, rate: 7f,
                lifeMin: 1.6f, lifeMax: 2.5f,
                speedMin: 0.035f, speedMax: 0.070f,
                sizeMin: 0.035f, sizeMax: 0.068f,
                c1: new Color(1.25f, 0.96f, 0.48f, 0.18f),
                c2: new Color(1.05f, 0.75f, 0.26f, 0.09f),
                noiseStrength: 0.007f, orbitalY: 0.0f, mat: rayMat);
            var rayShape = rayParticles.shape;
            rayShape.shapeType = ParticleSystemShapeType.Cone;
            rayShape.angle     = 26f;
            rayShape.radius    = 0.07f;
            rayShape.rotation  = new Vector3(-90f, 0f, 0f);
            var rayRend = rayParticles.GetComponent<ParticleSystemRenderer>();
            rayRend.renderMode  = ParticleSystemRenderMode.Stretch;
            rayRend.lengthScale = 3.8f;
        }

        ParticleSystem CreateParticleLayer(string name, Vector3 localPos, int maxParticles, float rate,
            float lifeMin, float lifeMax, float speedMin, float speedMax, float sizeMin, float sizeMax,
            Color c1, Color c2, float noiseStrength, float orbitalY, Material mat)
        {
            var psGo = new GameObject(name);
            psGo.transform.SetParent(bookVisualRoot, false);
            psGo.transform.localPosition = localPos;
            var ps = psGo.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.playOnAwake     = false;
            main.duration        = 3.0f;
            main.loop            = true;
            main.startLifetime   = new ParticleSystem.MinMaxCurve(lifeMin, lifeMax);
            main.startSpeed      = new ParticleSystem.MinMaxCurve(speedMin, speedMax);
            main.startSize       = new ParticleSystem.MinMaxCurve(sizeMin, sizeMax);
            main.startColor      = new ParticleSystem.MinMaxGradient(c1, c2);
            main.maxParticles    = maxParticles;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.gravityModifier = -0.015f;

            var emission = ps.emission;
            emission.rateOverTime = rate;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale     = new Vector3(0.26f, 0.01f, 0.16f);

            var vel = ps.velocityOverLifetime;
            vel.enabled  = true;
            vel.orbitalY = orbitalY;
            vel.y        = 0.025f;

            var noise = ps.noise;
            noise.enabled     = true;
            noise.strength    = noiseStrength;
            noise.frequency   = 1.6f;
            noise.scrollSpeed = 0.35f;

            var colOverLife = ps.colorOverLifetime;
            colOverLife.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new GradientColorKey[] {
                    new GradientColorKey(new Color(1f, 0.94f, 0.65f), 0f),
                    new GradientColorKey(new Color(1f, 0.78f, 0.28f), 1f) },
                new GradientAlphaKey[] {
                    new GradientAlphaKey(0f, 0f),
                    new GradientAlphaKey(1f, 0.25f),
                    new GradientAlphaKey(0.8f, 0.65f),
                    new GradientAlphaKey(0f, 1f) });
            colOverLife.color = new ParticleSystem.MinMaxGradient(grad);

            var psRend = psGo.GetComponent<ParticleSystemRenderer>();
            psRend.renderMode = ParticleSystemRenderMode.Billboard;
            if (mat != null) psRend.material = mat;
            return ps;
        }

        static Material CreateAdditiveParticleMaterial(Texture2D tex)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Sprites/Default");
            var mat = new Material(sh);
            mat.mainTexture = tex;
            if (mat.HasProperty("_BaseMap"))   mat.SetTexture("_BaseMap", tex);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
            mat.SetOverrideTag("RenderType", "Transparent");
            if (mat.HasProperty("_Surface"))  mat.SetFloat("_Surface", 1f);
            if (mat.HasProperty("_Blend"))    mat.SetFloat("_Blend",   1f); // Additive
            if (mat.HasProperty("_SrcBlend")) mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            if (mat.HasProperty("_DstBlend")) mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.One);
            if (mat.HasProperty("_ZWrite"))   mat.SetInt("_ZWrite",   0);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = 3000;
            return mat;
        }

        static Texture2D CreateRayTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = (w - 1) * 0.5f;
            for (int y = 0; y < h; y++)
            {
                float fy = (float)y / (h - 1);
                float vFade = Mathf.Sin(fy * Mathf.PI) * Mathf.Pow(1f - fy, 0.6f);
                for (int x = 0; x < w; x++)
                {
                    float dx = Mathf.Abs(x - cx) / cx;
                    float hFade = Mathf.Pow(Mathf.Clamp01(1f - dx), 2.5f);
                    tex.SetPixel(x, y, new Color(1f, 0.92f, 0.60f, vFade * hFade));
                }
            }
            tex.Apply();
            return tex;
        }

        static Texture2D CreateBokehOrbTexture(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float c = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / c;
                    float disc = Mathf.SmoothStep(1.0f, 0.75f, d);
                    float rim  = Mathf.Exp(-Mathf.Pow((d - 0.78f) * 8f, 2f)) * 0.35f;
                    float a = Mathf.Clamp01(disc * 0.55f + rim) * Mathf.Clamp01((1f - d) * 3f);
                    tex.SetPixel(x, y, new Color(1f, 0.90f, 0.55f, a));
                }
            }
            tex.Apply();
            return tex;
        }

        static Texture2D CreateSoftGlowTexture(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float c = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / c;
                    float a = Mathf.Pow(Mathf.Clamp01(1f - d), 2.2f);
                    tex.SetPixel(x, y, new Color(1f, 0.92f, 0.60f, a));
                }
            }
            tex.Apply();
            return tex;
        }

        static Texture2D CreateStarAuraTexture(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float c = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - c) / c;
                    float dy = (y - c) / c;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx);
                    float ring  = Mathf.Exp(-Mathf.Pow((r - 0.65f) * 14f, 2f));
                    float star8 = Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 4f)), 8f) * Mathf.Clamp01(1f - r);
                    float glow  = Mathf.Exp(-r * 3.5f) * 0.45f;
                    float a = Mathf.Clamp01(ring * 0.65f + star8 * 0.75f + glow) * Mathf.Clamp01((1f - r) * 4f);
                    tex.SetPixel(x, y, new Color(1f, 0.88f, 0.45f, a));
                }
            }
            tex.Apply();
            return tex;
        }

        void BuildDoublePageText()
        {
            bool hasTMP = Resources.Load<TMP_Settings>("TMP Settings") != null;

            leftTextObj  = CreatePageTextObject("Texte_Page_Gauche",  leftWingPivot,  false, LeftPageText,  hasTMP);
            rightTextObj = CreatePageTextObject("Texte_Page_Droite",  rightWingPivot, true,  RightPageText, hasTMP);
        }

        GameObject CreatePageTextObject(string objName, Transform wingParent, bool isRight, string content, bool hasTMP)
        {
            float w = AncientBookMeshBuilder.WingWidth;
            float l = AncientBookMeshBuilder.BookLength;
            float peakY = AncientBookMeshBuilder.PageThick + 0.014f;

            var go = new GameObject(objName);
            go.transform.SetParent(wingParent, false);

            // Posé juste au-dessus du galbe de la page, orienté face au lecteur (+Y) avec haut vers +Z
            float centerX = isRight ? w * 0.52f : -w * 0.52f;

            if (hasTMP)
            {
                go.transform.localPosition = new Vector3(centerX, peakY, 0f);
                go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

                TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts/LaSalleDEcriture SDF");
                if (font == null) font = Resources.Load<TMP_FontAsset>("Fonts/LibreBaskerville-Regular SDF");
                if (font == null && TMP_Settings.instance != null) font = TMP_Settings.defaultFontAsset;

                var tmp = go.AddComponent<TextMeshPro>();
                if (font != null) tmp.font = font;

                tmp.text             = content;
                tmp.fontStyle        = FontStyles.Bold;
                tmp.enableAutoSizing = true;
                tmp.fontSizeMin      = 0.065f;
                tmp.fontSizeMax      = 0.16f;
                tmp.fontSize         = 0.105f;
                tmp.lineSpacing      = 6f;
                tmp.paragraphSpacing = 8f;
                tmp.color            = new Color(0.08f, 0.03f, 0.01f);
                tmp.alignment        = TextAlignmentOptions.TopLeft;
                tmp.textWrappingMode = TextWrappingModes.Normal;
                tmp.overflowMode     = TextOverflowModes.Truncate;
                tmp.richText         = true;
                tmp.rectTransform.sizeDelta = new Vector2(w * 0.82f, l * 0.86f);
            }
            else
            {
                // World-Space Canvas haute résolution (800 x 1120 px) — police d'époque en gras très lisible
                const float canvasW = 800f;
                const float canvasH = 1120f;
                float worldW = w * 0.84f;
                float scale  = worldW / canvasW;

                go.transform.localPosition = new Vector3(centerX, peakY + 0.002f, 0f);
                go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                go.transform.localScale    = new Vector3(scale, scale, scale);

                var canvas = go.AddComponent<Canvas>();
                canvas.renderMode   = RenderMode.WorldSpace;
                canvas.sortingOrder = 5;

                var canvasRt = go.GetComponent<RectTransform>();
                canvasRt.sizeDelta = new Vector2(canvasW, canvasH);

                var textChild = new GameObject("UI_Text");
                textChild.transform.SetParent(go.transform, false);
                var rt = textChild.AddComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = new Vector2(20f, 20f);
                rt.offsetMax = new Vector2(-20f, -20f);

                var uiText = textChild.AddComponent<Text>();
                Font osFont = Font.CreateDynamicFontFromOSFont(
                    new[] { "Palatino Linotype", "Book Antiqua", "Georgia", "Times New Roman", "Arial" }, 88);
                if (osFont == null)
                    osFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (osFont != null)
                {
                    if (osFont.material != null && osFont.material.mainTexture != null)
                    {
                        osFont.material.mainTexture.anisoLevel = 16;
                        osFont.material.mainTexture.filterMode = FilterMode.Trilinear;
                    }
                    uiText.font = osFont;
                }

                uiText.text               = content;
                uiText.fontStyle          = FontStyle.Bold;
                uiText.fontSize           = 46;
                uiText.lineSpacing        = 1.15f;
                uiText.alignment          = TextAnchor.UpperLeft;
                uiText.horizontalOverflow = HorizontalWrapMode.Wrap;
                uiText.verticalOverflow   = VerticalWrapMode.Truncate;
                uiText.supportRichText    = true;
                uiText.color              = new Color(0.08f, 0.03f, 0.01f, 1f);
            }

            return go;
        }
    }
}
