using System.Collections.Generic;
using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Éclairage architectural progressif de la façade du Palais Ennejma Ezzahra.
    /// À mesure que le joueur se rapproche sur l'esplanade, une lumière dorée et ambrée
    /// douce et diffuse met progressivement en valeur le grand portail, les arches et
    /// les murs blancs sans altérer les matériaux d'origine ni saturer l'environnement.
    /// </summary>
    public class FacadeProgressiveLighting : MonoBehaviour
    {
        [Header("Distances d'activation (mètres)")]
        [Tooltip("Distance à partir de laquelle la lueur dorée commence à apparaître.")]
        public float activationDistance = 32.0f;

        [Tooltip("Distance proche de la façade où la lumière atteint son intensité maximale.")]
        public float fullIntensityDistance = 8.0f;

        [Header("Intensité & Couleur")]
        [Tooltip("Intensité maximale de l'éclairage doré sur la façade.")]
        [Range(0.5f, 15.0f)]
        public float maxIntensity = 6.5f;

        [Tooltip("Vitesse d'interpolation progressive (évite tout changement brutal).")]
        public float smoothSpeed = 2.2f;

        [Tooltip("Couleur dorée chaude pour l'éclairage architectural rasant.")]
        public Color warmGoldColor = new Color(1.0f, 0.80f, 0.42f);

        [Tooltip("Couleur ambrée douce pour le cœur des arches et du portail.")]
        public Color archGlowColor = new Color(1.0f, 0.86f, 0.54f);

        [Header("Référence de la façade")]
        public Vector3 facadeTargetPoint = new Vector3(-37.5f, 1.65f, 78.0f);

        struct ManagedLight
        {
            public Light light;
            public float weight;
        }

        readonly List<ManagedLight> lights = new List<ManagedLight>();
        Transform playerTransform;
        float currentFactor;

        void Start()
        {
            var fp = FindAnyObjectByType<FirstPersonController>();
            if (fp != null) playerTransform = fp.transform;

            BuildArchitecturalRig();
        }

        /// <summary>
        /// Crée 4 sources lumineuses URP sans ombres (respecte la limite URP de 4 lumières additionnelles par objet).
        /// </summary>
        void BuildArchitecturalRig()
        {
            // 1. Halo chaleureux au cœur de l'arc outrepassé du grand portail
            AddPointLight("Lumiere_Portail_Arche", new Vector3(-37.2f, 3.6f, 78.0f),
                archGlowColor, range: 16.0f, weight: 1.35f);

            // 2. Projecteur architectural rasant du bas vers le haut sur le grand portail et la façade
            AddSpotLight("Lumiere_Portail_Rasant", new Vector3(-31.5f, 1.0f, 78.0f),
                new Vector3(-38.8f, 3.8f, 78.0f), warmGoldColor, range: 24.0f, spotAngle: 96f, weight: 1.45f);

            // 3. Lueur douce sous les arcades Sud de la galerie
            AddPointLight("Lumiere_Arcades_Sud", new Vector3(-36.2f, 3.3f, 67.5f),
                warmGoldColor, range: 18.0f, weight: 1.05f);

            // 4. Lueur douce sous les arcades Nord de la galerie
            AddPointLight("Lumiere_Arcades_Nord", new Vector3(-36.2f, 3.3f, 88.5f),
                warmGoldColor, range: 18.0f, weight: 1.05f);
        }

        void AddPointLight(string lightName, Vector3 worldPos, Color col, float range, float weight)
        {
            var go = new GameObject(lightName);
            go.transform.SetParent(transform, false);
            go.transform.position = worldPos;

            var l = go.AddComponent<Light>();
            l.type      = LightType.Point;
            l.color     = col;
            l.range     = range;
            l.intensity = 0f;
            l.shadows   = LightShadows.None;

            lights.Add(new ManagedLight { light = l, weight = weight });
        }

        void AddSpotLight(string lightName, Vector3 worldPos, Vector3 lookAt, Color col, float range, float spotAngle, float weight)
        {
            var go = new GameObject(lightName);
            go.transform.SetParent(transform, false);
            go.transform.position = worldPos;
            go.transform.LookAt(lookAt);

            var l = go.AddComponent<Light>();
            l.type           = LightType.Spot;
            l.color          = col;
            l.range          = range;
            l.spotAngle      = spotAngle;
            l.innerSpotAngle = spotAngle * 0.45f;
            l.intensity      = 0f;
            l.shadows        = LightShadows.None;

            lights.Add(new ManagedLight { light = l, weight = weight });
        }

        void Update()
        {
            if (playerTransform == null)
            {
                var fp = FindAnyObjectByType<FirstPersonController>();
                if (fp != null) playerTransform = fp.transform;
                if (playerTransform == null) return;
            }

            // Distance horizontale dans le plan de l'esplanade pour une progression régulière
            Vector3 pPos = playerTransform.position;
            float dist = Vector2.Distance(
                new Vector2(pPos.x, pPos.z),
                new Vector2(facadeTargetPoint.x, facadeTargetPoint.z));

            float linearT = Mathf.InverseLerp(activationDistance, fullIntensityDistance, dist);
            float targetFactor = Mathf.SmoothStep(0f, 1f, linearT);

            currentFactor = Mathf.MoveTowards(currentFactor, targetFactor, Time.deltaTime * smoothSpeed);

            for (int i = 0; i < lights.Count; i++)
            {
                var entry = lights[i];
                if (entry.light == null) continue;
                entry.light.intensity = currentFactor * maxIntensity * entry.weight;
            }
        }
    }
}
