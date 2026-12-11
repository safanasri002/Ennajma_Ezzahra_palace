using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Système d'inspection 3D immersive à la première personne pour la lettre historique.
    /// Le visiteur saisit physiquement le parchemin 3D et le tient devant ses yeux.
    /// Aucun panneau 2D, aucune barre de défilement, aucun cadre conventionnel :
    /// le parchemin 3D réel avec son relief, sa texture sépia et son sceau en cire
    /// flotte naturellement dans le champ de vision tout en laissant visible le palais en arrière-plan.
    /// </summary>
    public class FirstPersonLetterInspector : MonoBehaviour, IInteractable
    {
        [Header("Textes d'interaction")]
        public string promptText = "[E] Prendre et lire la lettre (أخذ وقراءة الرسالة)";

        [Header("Récompenses")]
        public CulturalEntryData unlockNotebookEntry;
        public System.Action onInspectionCompleted;

        [Header("Paramètres de vue à la première personne")]
        [Tooltip("Position locale de la lettre devant la caméra.")]
        public Vector3 heldLocalPosition = new Vector3(0.005f, -0.045f, 0.44f);

        [Tooltip("Inclinaison naturelle de lecture (légère inclinaison vers le regard).")]
        public Vector3 heldLocalEuler = new Vector3(11.5f, -2.5f, 1.2f);

        [Tooltip("Durée de la transition pour saisir la lettre (secondes).")]
        public float pickupDuration = 0.55f;

        [Tooltip("Durée de la transition pour reposer la lettre (secondes).")]
        public float putdownDuration = 0.45f;

        [Tooltip("Changement subtil de FOV pendant la lecture (effet de concentration).")]
        public float readingFOV = 58f;

        // Références de scène
        public GameObject deskParchment; // Le parchemin 3D posé sur le lutrin

        public static bool IsInspecting { get; private set; }

        enum InspectionState { Idle, PickingUp, Reading, PuttingDown }
        InspectionState state = InspectionState.Idle;

        FirstPersonController playerController;
        Camera playerCamera;
        Transform cameraAnchor;
        GameObject heldLetterObject;

        float animProgress;
        float originalFOV;
        int openedAtFrame = -1;

        Vector3 startWorldPos;
        Quaternion startWorldRot;

        public string GetInteractionPrompt() => promptText;
        public bool CanInteract() => state == InspectionState.Idle;

        void Start()
        {
            EnsureHeldLetterCreated();
        }

        /// <summary>
        /// Construit l'ancre et le modèle 3D du parchemin attaché à la caméra du visiteur.
        /// </summary>
        void EnsureHeldLetterCreated()
        {
            if (heldLetterObject != null) return;

            if (playerCamera == null) playerCamera = Camera.main;
            if (playerCamera == null)
            {
                var fp = FindAnyObjectByType<FirstPersonController>();
                if (fp != null) playerCamera = fp.GetComponentInChildren<Camera>();
            }
            if (playerCamera == null) return;

            // Créer une ancre dédiée enfant de la caméra
            var anchor = playerCamera.transform.Find("LetterInspectionAnchor");
            if (anchor == null)
            {
                var anchorGo = new GameObject("LetterInspectionAnchor");
                anchorGo.transform.SetParent(playerCamera.transform, false);
                anchor = anchorGo.transform;
            }
            cameraAnchor = anchor;

            // Construire la lettre 3D avec son mesh courbé et son matériau
            heldLetterObject = new GameObject("Held_Parchment_3D");
            heldLetterObject.transform.SetParent(cameraAnchor, false);

            var mf = heldLetterObject.AddComponent<MeshFilter>();
            mf.sharedMesh = ParchmentMeshBuilder.CreateCurvedParchmentMesh(0.33f, 0.467f, 0.0018f);

            var mr = heldLetterObject.AddComponent<MeshRenderer>();
            var tex = Resources.Load<Texture2D>("Textures/Letter_Intro_19thCentury");
            mr.material = ParchmentMeshBuilder.CreateParchmentMaterial(tex);

            // Ajouter le sceau de cire 3D en relief avec l'étoile à 8 branches
            var sealGo = new GameObject("Held_WaxSeal_3D");
            sealGo.transform.SetParent(heldLetterObject.transform, false);
            // Positionné en bas à droite sur le parchemin
            sealGo.transform.localPosition = new Vector3(0.086f, -0.158f, 0.002f);
            sealGo.transform.localEulerAngles = Vector3.zero;

            var sealMf = sealGo.AddComponent<MeshFilter>();
            sealMf.sharedMesh = ParchmentMeshBuilder.CreateWaxSealMesh(0.022f, 0.0035f);

            var sealMr = sealGo.AddComponent<MeshRenderer>();
            sealMr.material = ParchmentMeshBuilder.CreateWaxSealMaterial();

            heldLetterObject.SetActive(false);
        }

        public void Interact(PlayerInteractor interactor)
        {
            if (state != InspectionState.Idle) return;

            playerController = interactor.GetComponent<FirstPersonController>();
            if (playerCamera == null) playerCamera = Camera.main;
            if (playerCamera == null && playerController != null)
                playerCamera = playerController.GetComponentInChildren<Camera>();

            EnsureHeldLetterCreated();
            if (heldLetterObject == null || playerCamera == null) return;

            // Bloquer déplacements et regard
            if (playerController != null)
            {
                playerController.canMove = false;
                playerController.canLook = false;
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            originalFOV = playerCamera.fieldOfView;
            openedAtFrame = Time.frameCount;

            // Enregistrer la position de départ (celle du lutrin)
            if (deskParchment != null)
            {
                startWorldPos = deskParchment.transform.position;
                startWorldRot = deskParchment.transform.rotation;
                deskParchment.SetActive(false);
            }
            else
            {
                startWorldPos = transform.position + transform.forward * 0.2f + Vector3.up * 0.3f;
                startWorldRot = transform.rotation;
            }

            heldLetterObject.SetActive(true);
            state = InspectionState.PickingUp;
            IsInspecting = true;
            animProgress = 0f;

            // Jouer le son d'ambiance de parchemin / découverte
            TunisianAudioService.PlayNotebookUnlockSound();
        }

        void Update()
        {
            switch (state)
            {
                case InspectionState.PickingUp:
                    UpdatePickup();
                    break;

                case InspectionState.Reading:
                    UpdateReading();
                    break;

                case InspectionState.PuttingDown:
                    UpdatePutdown();
                    break;
            }
        }

        void UpdatePickup()
        {
            animProgress += Time.deltaTime / Mathf.Max(0.05f, pickupDuration);
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(animProgress));

            // Position & rotation cibles dans le monde
            Vector3 targetWorldPos = cameraAnchor.TransformPoint(heldLocalPosition);
            Quaternion targetWorldRot = cameraAnchor.rotation * Quaternion.Euler(heldLocalEuler);

            heldLetterObject.transform.position = Vector3.Lerp(startWorldPos, targetWorldPos, t);
            heldLetterObject.transform.rotation = Quaternion.Slerp(startWorldRot, targetWorldRot, t);

            // Mouvement subtil de caméra (zoom / focalisation)
            if (playerCamera != null)
            {
                playerCamera.fieldOfView = Mathf.Lerp(originalFOV, readingFOV, t);
            }

            if (animProgress >= 1f)
            {
                heldLetterObject.transform.localPosition = heldLocalPosition;
                heldLetterObject.transform.localRotation = Quaternion.Euler(heldLocalEuler);
                state = InspectionState.Reading;
            }
        }

        void UpdateReading()
        {
            // Respiration subtile et organique de la feuille tenue à la main
            float swayX = Mathf.Cos(Time.time * 1.3f) * 0.0012f;
            float swayY = Mathf.Sin(Time.time * 1.6f) * 0.0018f;
            float swayRot = Mathf.Sin(Time.time * 1.4f) * 0.25f;

            heldLetterObject.transform.localPosition = heldLocalPosition + new Vector3(swayX, swayY, 0f);
            heldLetterObject.transform.localRotation = Quaternion.Euler(heldLocalEuler) * Quaternion.Euler(0f, 0f, swayRot);

            // Fermeture par [E] ou [Échap] (ignorée lors de la frame d'ouverture)
            if (Time.frameCount > openedAtFrame && (InputBridge.EscapePressed() || InputBridge.InteractPressed()))
            {
                CloseInspection();
            }
        }

        public void CloseInspection()
        {
            if (state != InspectionState.Reading) return;

            state = InspectionState.PuttingDown;
            animProgress = 0f;

            // Déclencher les validations de quête et du carnet culturel
            if (unlockNotebookEntry != null)
            {
                CulturalNotebook.Ensure().UnlockEntry(unlockNotebookEntry);
            }
            QuestJournalHUD.Instance?.CompleteCurrentStep();
            onInspectionCompleted?.Invoke();

            TunisianAudioService.PlayNotebookUnlockSound();
        }

        void UpdatePutdown()
        {
            animProgress += Time.deltaTime / Mathf.Max(0.05f, putdownDuration);
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(animProgress));

            Vector3 currentHeldWorldPos = cameraAnchor.TransformPoint(heldLocalPosition);
            Quaternion currentHeldWorldRot = cameraAnchor.rotation * Quaternion.Euler(heldLocalEuler);

            heldLetterObject.transform.position = Vector3.Lerp(currentHeldWorldPos, startWorldPos, t);
            heldLetterObject.transform.rotation = Quaternion.Slerp(currentHeldWorldRot, startWorldRot, t);

            // Retour fluide de la caméra
            if (playerCamera != null)
            {
                playerCamera.fieldOfView = Mathf.Lerp(readingFOV, originalFOV, t);
            }

            if (animProgress >= 1f)
            {
                heldLetterObject.SetActive(false);
                if (deskParchment != null) deskParchment.SetActive(true);

                // Rétablir les contrôles normaux du visiteur
                if (playerController != null)
                {
                    playerController.canMove = true;
                    playerController.canLook = true;
                }

                if (playerCamera != null) playerCamera.fieldOfView = originalFOV;
                state = InspectionState.Idle;
                IsInspecting = false;
            }
        }

        void OnGUI()
        {
            // AUCUN panneau 2D, aucun scrollbar, aucun cadre, aucun gros bouton
            // Seule une sobre invitation transparente au bas de l'écran pendant la lecture
            if (state != InspectionState.Reading) return;

            float w = 460f;
            float h = 26f;
            float x = (Screen.width - w) * 0.5f;
            float y = Screen.height - 38f;

            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                richText = true,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(0.95f, 0.90f, 0.80f, 0.90f) }
            };

            // Ombre légère pour une lisibilité parfaite sur n'importe quel arrière-plan du palais
            GUI.color = new Color(0f, 0f, 0f, 0.55f);
            GUI.Label(new Rect(x + 1, y + 1, w, h), TexteArabe.Affiche("✧ [E / Échap] Reposer la lettre — وضع الرسالة ✧"), style);

            GUI.color = Color.white;
            GUI.Label(new Rect(x, y, w, h), TexteArabe.Affiche("<color=#F5E8D2>✧ <b>[E / Échap]</b> Reposer la lettre — وضع الرسالة ✧</color>"), style);
        }
    }
}
