using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Gère la visée et les interactions du visiteur avec les objets du palais.
    /// Affiche un réticule dynamique et un bandeau d'action aux couleurs de Sidi Bou Saïd.
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        [Header("Paramètres de visée")]
        public float interactionDistance = 4.2f;
        public float sphereRadius = 0.4f;
        public LayerMask interactionMask = ~0;

        [Header("État courant")]
        public IInteractable currentTarget;

        Camera playerCam;
        GUIStyle promptStyle;
        GUIStyle reticleStyle;
        GUIStyle poeticTitleStyle;
        GUIStyle poeticBodyStyle;
        GUIStyle poeticHintStyle;
        float poeticAlpha;
        InspectableObject lastPoeticTarget;

        void Awake()
        {
            playerCam = GetComponentInChildren<Camera>();
            if (playerCam == null) playerCam = Camera.main;
        }

        void Update()
        {
            UpdateTarget();

            if (currentTarget != null && currentTarget.CanInteract() && InputBridge.InteractPressed())
            {
                currentTarget.Interact(this);
            }
        }

        void UpdateTarget()
        {
            if (playerCam == null) playerCam = GetComponentInChildren<Camera>();
            if (playerCam == null) return;

            Ray ray = new Ray(playerCam.transform.position, playerCam.transform.forward);
            RaycastHit hit;

            // 1. Détection par rayon central avec tolérance de sphère (parcourt tous les hits pour ne pas être bloqué par un trigger transparent)
            var hits = Physics.SphereCastAll(ray, sphereRadius, interactionDistance, interactionMask, QueryTriggerInteraction.Collide);
            if (hits != null && hits.Length > 0)
            {
                System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
                foreach (var h in hits)
                {
                    var interactable = h.collider.GetComponentInParent<IInteractable>();
                    if (interactable != null && interactable.CanInteract())
                    {
                        currentTarget = interactable;
                        return;
                    }
                }
            }

            // 2. Détection de proximité bienveillante : si le joueur est proche (<= 3.8m) et regarde vers l'objet
            Collider[] nearby = Physics.OverlapSphere(transform.position, 3.8f, interactionMask, QueryTriggerInteraction.Collide);
            float bestAngle = 65f;
            IInteractable bestCandidate = null;

            foreach (var col in nearby)
            {
                var candidate = col.GetComponentInParent<IInteractable>();
                if (candidate != null && candidate.CanInteract())
                {
                    Vector3 toTarget = (col.bounds.center - playerCam.transform.position).normalized;
                    float angle = Vector3.Angle(playerCam.transform.forward, toTarget);
                    if (angle < bestAngle)
                    {
                        bestAngle = angle;
                        bestCandidate = candidate;
                    }
                }
            }

            currentTarget = bestCandidate;
        }

        void OnGUI()
        {
            DrawReticle();
            DrawPrompt();
        }

        void DrawReticle()
        {
            // Ne pas afficher si la souris est libérée ou pendant une lecture / fiche
            if (Cursor.lockState != CursorLockMode.Locked || FirstPersonLetterInspector.IsInspecting || FacadeDiscoverySheetUI.IsOpen || SeaPanoramaSheetUI.IsOpen || BaronArtSheetUI.IsOpen || FloatingDocumentPresenter.IsOpen || BaronMemoriesChallengeUI.IsOpen) return;

            float cx = Screen.width * 0.5f;
            float cy = Screen.height * 0.5f;

            if (currentTarget != null)
            {
                // Réticule ciblé : cercle doré lumineux
                float size = 14f;
                DrawCircle(new Rect(cx - size * 0.5f, cy - size * 0.5f, size, size), new Color(0.95f, 0.78f, 0.25f, 0.95f));
            }
            else
            {
                // Réticule neutre : petit point blanc discret
                float size = 4f;
                DrawCircle(new Rect(cx - size * 0.5f, cy - size * 0.5f, size, size), new Color(1f, 1f, 1f, 0.65f));
            }
        }

        void DrawPrompt()
        {
            if (Cursor.lockState != CursorLockMode.Locked || FacadeDiscoverySheetUI.IsOpen || SeaPanoramaSheetUI.IsOpen || BaronArtSheetUI.IsOpen || FloatingDocumentPresenter.IsOpen || BaronMemoriesChallengeUI.IsOpen)
            {
                poeticAlpha = 0f;
                return;
            }

            // Invitation poétique douce et discrète (ex: belvédère panoramique)
            var poeticInsp = (currentTarget is InspectableObject insp && insp.CanInteract() && insp.HasPoeticPrompt) ? insp : null;
            if (poeticInsp != null) lastPoeticTarget = poeticInsp;

            float targetAlpha = (poeticInsp != null) ? 1f : 0f;
            poeticAlpha = Mathf.MoveTowards(poeticAlpha, targetAlpha, Time.deltaTime * 2.4f);

            if (poeticAlpha > 0.01f && lastPoeticTarget != null)
            {
                DrawPoeticPrompt(lastPoeticTarget, poeticAlpha);
                if (poeticInsp != null) return;
            }

            if (currentTarget == null || !currentTarget.CanInteract()) return;
            if (currentTarget is FacadeDiscoveryTrigger || currentTarget is SeaPanoramaDiscoveryTrigger) return;
            if (poeticInsp != null) return;

            string prompt = currentTarget.GetInteractionPrompt();
            if (string.IsNullOrEmpty(prompt)) return;

            if (promptStyle == null)
            {
                promptStyle = new GUIStyle(GUI.skin.box)
                {
                    fontSize = 17,
                    richText = true,
                    alignment = TextAnchor.MiddleCenter,
                    padding = new RectOffset(18, 18, 8, 8)
                };
                promptStyle.normal.textColor = new Color(1f, 0.95f, 0.85f);
            }

            float w = Mathf.Min(600f, Screen.width - 60f);
            float h = 42f;
            float x = (Screen.width - w) * 0.5f;
            float y = Screen.height * 0.5f + 45f;

            // Fond bleu Sidi Bou Saïd avec texte doré
            var oldColor = GUI.backgroundColor;
            GUI.backgroundColor = new Color(0.05f, 0.32f, 0.62f, 0.92f);
            GUI.Box(new Rect(x, y, w, h), $"<b>{TexteArabe.Affiche(prompt)}</b>", promptStyle);
            GUI.backgroundColor = oldColor;
        }

        void DrawPoeticPrompt(InspectableObject insp, float alpha)
        {
            if (poeticTitleStyle == null)
            {
                poeticTitleStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize  = 22,
                    fontStyle = FontStyle.Bold,
                    richText  = true,
                    wordWrap  = true,
                    alignment = TextAnchor.MiddleCenter
                };
                poeticBodyStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize  = 16,
                    richText  = true,
                    wordWrap  = true,
                    alignment = TextAnchor.MiddleCenter
                };
                poeticHintStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize  = 14,
                    richText  = true,
                    alignment = TextAnchor.MiddleCenter
                };
            }

            float w = Mathf.Min(780f, Screen.width - 80f);
            float x = (Screen.width - w) * 0.5f;
            string bodyRich = $"<color=#F7F0E2><i>« {insp.poeticSubtitle} »</i></color>";
            float bodyH = poeticBodyStyle.CalcHeight(new GUIContent(bodyRich), w) + 6f;
            float baseY = Screen.height - (bodyH + 92f);

            var oldCol = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, alpha);

            GUI.Label(new Rect(x, baseY - 22f, w, 22f),
                "<color=#D9B356>────────  ✦  ────────</color>", poeticHintStyle);

            GUI.Label(new Rect(x, baseY, w, 32f),
                $"<color=#E8C76A>« {insp.poeticTitle} »</color>", poeticTitleStyle);

            GUI.Label(new Rect(x, baseY + 34f, w, bodyH), bodyRich, poeticBodyStyle);

            // Indication visuelle discrète de la touche E sans instruction technique appuyée
            GUI.Label(new Rect(x, baseY + 38f + bodyH, w, 22f),
                "<color=#C9B07A>✦  [E]  ✦</color>", poeticHintStyle);

            GUI.color = oldCol;
        }

        void DrawCircle(Rect r, Color c)
        {
            var old = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill);
            GUI.color = old;
        }
    }
}
