using System.Collections;
using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Service audio à empreinte tunisienne : musique d'ambiance arabo-andalouse (Malouf),
    /// résonances de luth oriental (Oud), flûte Nay, tintements de laiton ciselé et cliquetis de verrous anciens.
    /// Diffuse en continu la musique du palais et permet de couper/remettre le son avec la touche [M].
    /// </summary>
    public class TunisianAudioService : MonoBehaviour
    {
        public static TunisianAudioService Instance { get; private set; }

        AudioSource sfxSource;
        AudioSource musicSource;
        AudioSource narrationSource;

        [Header("Musique de Fond")]
        public AudioClip customBackgroundMusic;
        public float defaultMusicVolume = 0.24f;

        [Header("Mixage Voix & Ambiance")]
        [Range(0.10f, 0.50f)] public float ambientSoloVolume   = 0.24f;
        [Range(0.02f, 0.15f)] public float ambientDuckedVolume = 0.05f;
        [Range(0.70f, 1.00f)] public float narrationVolume     = 0.95f;
        public float musicFadeInDuration    = 2.2f;
        public float duckDownSpeed          = 2.6f;
        public float duckUpSpeed            = 0.85f;
        [Tooltip("Délai avant de remonter la musique après une voix pour éviter un pic entre deux narrations successives.")]
        public float duckReleaseHoldSeconds = 0.85f;

        float currentSoloTarget;
        float currentDuckTarget;
        float lastNarrationActiveTime = -999f;
        int   externalDuckCount;
        bool  musicInitialized;

        static AudioClip proceduralOudChime;
        static AudioClip proceduralUnlockChime;
        static AudioClip proceduralMaloufLoop;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Source pour les effets sonores (SFX)
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;

            // Source dédiée pour la musique d'ambiance (BGM)
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.spatialBlend = 0f;
            musicSource.volume = defaultMusicVolume;

            // Source dédiée pour la narration vocale
            narrationSource = gameObject.AddComponent<AudioSource>();
            narrationSource.playOnAwake = false;
            narrationSource.loop = false;
            narrationSource.spatialBlend = 0f;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoEnsure()
        {
            Ensure();
        }

        void Start()
        {
            currentSoloTarget = ambientSoloVolume;
            currentDuckTarget = ambientDuckedVolume;
            StartBackgroundMusicFadeIn(ambientSoloVolume);
        }

        void Update()
        {
            if (InputBridge.ToggleMusicPressed())
            {
                ToggleMusic();
            }

            UpdateMusicDucking();
        }

        void UpdateMusicDucking()
        {
            if (musicSource == null || !musicSource.isPlaying) return;

            bool voiceActive = IsNarrationPlaying || externalDuckCount > 0;
            if (voiceActive)
            {
                lastNarrationActiveTime = Time.unscaledTime;
            }

            bool shouldDuck = voiceActive || (Time.unscaledTime - lastNarrationActiveTime) < duckReleaseHoldSeconds;
            float targetVol = shouldDuck ? currentDuckTarget : currentSoloTarget;
            float speed = shouldDuck ? duckDownSpeed : (musicInitialized ? duckUpSpeed : (currentSoloTarget / Mathf.Max(0.2f, musicFadeInDuration)));

            musicSource.volume = Mathf.MoveTowards(musicSource.volume, targetVol, Time.deltaTime * speed);
            if (!shouldDuck && Mathf.Abs(musicSource.volume - currentSoloTarget) < 0.005f)
            {
                musicInitialized = true;
            }
        }

        public static TunisianAudioService Ensure()
        {
            if (Instance == null)
            {
                var go = new GameObject("TunisianAudioService");
                Instance = go.AddComponent<TunisianAudioService>();
            }
            return Instance;
        }

        // ========================================================= MUSIQUE D'AMBIANCE ANDALOUSE
        public void StartBackgroundMusic()
        {
            if (musicSource == null) return;
            if (musicSource.isPlaying) return;

            // 1. Priorité au clip personnalisé assigné dans l'Inspector
            AudioClip clipToPlay = customBackgroundMusic;

            // 2. Sinon charger la chanson du patrimoine tunisien, puis l'ancien fichier en repli
            if (clipToPlay == null)
            {
                clipToPlay = Resources.Load<AudioClip>("Audio/Musique_Patrimoine_Tunisien");
            }
            if (clipToPlay == null)
            {
                clipToPlay = Resources.Load<AudioClip>("Audio/Palace_Malouf_Ambiance");
            }

            // 3. Repli procédural immédiat en mémoire si le fichier n'est pas encore importé
            if (clipToPlay == null)
            {
                if (proceduralMaloufLoop == null)
                {
                    proceduralMaloufLoop = GenerateProceduralMaloufLoop();
                }
                clipToPlay = proceduralMaloufLoop;
            }

            if (clipToPlay != null)
            {
                musicSource.clip = clipToPlay;
                musicSource.loop = true;
                musicSource.volume = defaultMusicVolume;
                musicSource.Play();
                Debug.Log($"[Ennejma] Musique d'ambiance andalouse démarrée ({clipToPlay.name})");
            }
        }

        public void StopBackgroundMusic()
        {
            if (musicSource != null && musicSource.isPlaying)
            {
                musicSource.Stop();
            }
        }

        public void ToggleMusic()
        {
            if (musicSource == null) return;

            musicSource.mute = !musicSource.mute;
            string stateFR = musicSource.mute ? "Couplée [Muet]" : "Activée";
            string stateAR = musicSource.mute ? "صامت" : "مفعّل";

            CulturalNotebookUI.Instance?.ShowToast($"🎵 <b>Musique Malouf : {stateFR}</b> ({stateAR}) — <color=#CAD5E2>Touche [M]</color>", 2.8f);
        }

        public void SetMusicVolume(float volume)
        {
            if (musicSource != null)
            {
                musicSource.volume = Mathf.Clamp01(volume);
            }
        }

        public void StartBackgroundMusicFadeIn(float soloVol = -1f)
        {
            currentSoloTarget = soloVol >= 0f ? soloVol : ambientSoloVolume;
            currentDuckTarget = ambientDuckedVolume;

            if (musicSource == null) return;
            if (!musicSource.isPlaying)
            {
                StartBackgroundMusic();
                if (musicSource.isPlaying)
                {
                    musicSource.volume = 0f;
                    musicInitialized = false;
                }
            }
        }

        public bool IsNarrationPlaying => narrationSource != null && narrationSource.isPlaying;
        public float NarrationTime => (narrationSource != null && narrationSource.isPlaying) ? narrationSource.time : -1f;

        public void BeginExternalDuck()
        {
            externalDuckCount++;
            lastNarrationActiveTime = Time.unscaledTime;
        }

        public void EndExternalDuck()
        {
            externalDuckCount = Mathf.Max(0, externalDuckCount - 1);
            lastNarrationActiveTime = Time.unscaledTime;
        }

        public void StopNarration()
        {
            if (narrationSource != null && narrationSource.isPlaying)
                narrationSource.Stop();
        }

        public void PlayNarrationWithDucking(AudioClip narrationClip, float soloVol = -1f, float duckVol = -1f, float voiceVol = -1f)
        {
            if (narrationClip == null || narrationSource == null) return;

            narrationSource.Stop();

            currentSoloTarget = soloVol >= 0f ? soloVol : ambientSoloVolume;
            currentDuckTarget = duckVol >= 0f ? duckVol : ambientDuckedVolume;
            float targetVoice = voiceVol >= 0f ? voiceVol : narrationVolume;

            if (musicSource != null && !musicSource.isPlaying)
            {
                StartBackgroundMusic();
                if (musicSource.isPlaying)
                {
                    musicSource.volume = 0f;
                    musicInitialized = false;
                }
            }

            narrationSource.clip = narrationClip;
            narrationSource.volume = Mathf.Clamp01(targetVoice);
            narrationSource.Play();
            lastNarrationActiveTime = Time.unscaledTime;
        }

        // ========================================================= EFFETS SONORES (SFX)
        /// <summary>Pincement de corde d'Oud (luth arabe) lors de la découverte d'un objet.</summary>
        public static void PlayItemDiscoverySound(AudioClip customClip = null)
        {
            var inst = Ensure();
            if (customClip != null)
            {
                inst.sfxSource.PlayOneShot(customClip, 0.9f);
                return;
            }
            if (proceduralOudChime == null)
                proceduralOudChime = GeneratePluckedString(261.63f, 0.9f); // Do (Rast)
            inst.sfxSource.PlayOneShot(proceduralOudChime, 0.85f);
        }

        /// <summary>Accord musical andalou lors du déblocage d'une page du carnet.</summary>
        public static void PlayNotebookUnlockSound(AudioClip customClip = null)
        {
            var inst = Ensure();
            if (customClip != null)
            {
                inst.sfxSource.PlayOneShot(customClip, 0.9f);
                return;
            }
            if (proceduralUnlockChime == null)
                proceduralUnlockChime = GeneratePluckedString(392.0f, 1.2f); // Sol (Nawa)
            inst.sfxSource.PlayOneShot(proceduralUnlockChime, 0.9f);
        }

        /// <summary>Déverrouillage mécanique d'un verrou ancien en fer forgé.</summary>
        public static void PlayDoorUnlockSound(AudioClip customClip = null)        {
            var inst = Ensure();
            if (customClip != null)
            {
                inst.sfxSource.PlayOneShot(customClip, 1.0f);
                return;
            }
            inst.sfxSource.PlayOneShot(GenerateLockClick(), 1.0f);
        }

        static AudioClip cachedFloatLeatherClip;
        static AudioClip cachedBindingCreakClip;
        static AudioClip cachedBreathClip;
        static AudioClip cachedPageFlipClip;
        static AudioClip cachedSparklesClip;
        static AudioClip cachedPortalQanunClip;
        static AudioClip cachedFinalNoteClip;
        static AudioClip cachedFacadeAmbientClip;
        static AudioClip cachedFacadeChimeClip;
        static AudioClip cachedSeaAmbientClip;

        /// <summary>Ambiance maritime méditerranéenne douce (ressac de vagues et notes discrètes de qanûn).</summary>
        public static AudioClip GetMediterraneanSeaAmbientClip()
        {
            if (cachedSeaAmbientClip != null) return cachedSeaAmbientClip;
            int sr = 22050; float dur = 10.0f; int n = Mathf.RoundToInt(sr * dur);
            float[] d = new float[n];

            // Deux vagues lentes et naturelles sur 10 secondes + 3 notes discrètes de oud/qanûn
            float[] qFreqs = { 293.66f, 392.00f, 440.00f };
            float[] qTimes = { 1.6f,    5.2f,    8.0f };
            float lp1 = 0f, lp2 = 0f;

            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float loopFade = Mathf.SmoothStep(0f, 1f, Mathf.Min(t / 0.5f, (dur - t) / 0.5f));

                // Ressac doux : bruit filtré modulé par une onde lente (période ~5s)
                float waveEnv = 0.35f + 0.65f * Mathf.Pow(0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * (t / 5.0f) - 1.2f), 1.6f);
                float white = Random.value * 2f - 1f;
                lp1 = lp1 * 0.92f + white * 0.08f;
                lp2 = lp2 * 0.97f + lp1 * 0.03f;
                float surf = (lp1 * 0.65f + lp2 * 0.35f) * waveEnv * 0.55f;

                // Notes discrètes et espacées de qanûn
                float notes = 0f;
                for (int k = 0; k < qFreqs.Length; k++)
                {
                    float dt = t - qTimes[k];
                    if (dt > 0f && dt < 2.4f)
                    {
                        float att = Mathf.SmoothStep(0f, 1f, dt / 0.04f);
                        float dec = Mathf.Exp(-dt * 1.5f);
                        float f = qFreqs[k];
                        notes += (Mathf.Sin(2f * Mathf.PI * f * dt) * 0.65f
                                + Mathf.Sin(2f * Mathf.PI * f * 2f * dt) * 0.22f) * att * dec * 0.14f;
                    }
                }

                d[i] = Mathf.Clamp((surf + notes) * loopFade, -0.75f, 0.75f);
            }

            cachedSeaAmbientClip = AudioClip.Create("MediterraneanSeaAmbient", n, 1, sr, false);
            cachedSeaAmbientClip.SetData(d, 0);
            return cachedSeaAmbientClip;
        }

        /// <summary>Ambiance historique douce (notes de Oud/Qanûn espacées et réverbérées) à l'approche de la façade.</summary>
        public static AudioClip GetFacadeAmbientOudLoopClip()
        {
            if (cachedFacadeAmbientClip != null) return cachedFacadeAmbientClip;
            int sr = 22050; float dur = 10.0f; int n = Mathf.RoundToInt(sr * dur);
            float[] d = new float[n];

            // Notes espacées de Oud / Qanûn en mode Maqam Hijaz (Ré3, Fa#4, La4, Sol4, Ré4)
            float[] freqs = { 293.66f, 369.99f, 440.00f, 392.00f, 311.13f, 293.66f };
            float[] times = { 0.4f,    2.1f,    3.9f,    5.7f,    7.3f,    8.7f };
            float airLp = 0f;

            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                // Fondu doux aux bords de boucle (0.4s) pour une transition parfaitement continue
                float loopFade = Mathf.SmoothStep(0f, 1f, Mathf.Min(t / 0.45f, (dur - t) / 0.45f));

                // Légère texture d'air / demeure ancienne très discrète
                airLp = airLp * 0.96f + (Random.value * 2f - 1f) * 0.04f;
                float roomAir = airLp * 0.06f;

                float notes = 0f;
                for (int k = 0; k < freqs.Length; k++)
                {
                    float dt = t - times[k];
                    if (dt > 0f && dt < 2.6f)
                    {
                        float attack = Mathf.SmoothStep(0f, 1f, dt / 0.035f);
                        float decay  = Mathf.Exp(-dt * 1.45f);
                        float f = freqs[k];
                        float plucked = Mathf.Sin(2f * Mathf.PI * f * dt) * 0.62f
                                      + Mathf.Sin(2f * Mathf.PI * f * 2f * dt) * 0.24f
                                      + Mathf.Sin(2f * Mathf.PI * f * 3f * dt) * 0.09f;
                        notes += plucked * attack * decay * 0.22f;
                    }
                }
                d[i] = Mathf.Clamp((roomAir + notes) * loopFade, -0.75f, 0.75f);
            }

            cachedFacadeAmbientClip = AudioClip.Create("FacadeAmbientOudLoop", n, 1, sr, false);
            cachedFacadeAmbientClip.SetData(d, 0);
            return cachedFacadeAmbientClip;
        }

        /// <summary>Courte séquence sonore arabo-andalouse douce au déclenchement de la fiche de façade.</summary>
        public static AudioClip GetFacadeDiscoveryChimeClip()
        {
            if (cachedFacadeChimeClip != null) return cachedFacadeChimeClip;
            int sr = 44100; float dur = 2.6f; int n = Mathf.RoundToInt(sr * dur);
            float[] d = new float[n];
            float[] freqs = { 293.66f, 440.00f, 587.33f }; // Ré4, La4, Ré5
            float[] times = { 0.05f,   0.32f,   0.62f };

            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float sum = 0f;
                for (int k = 0; k < freqs.Length; k++)
                {
                    float dt = t - times[k];
                    if (dt > 0f)
                    {
                        float attack = Mathf.SmoothStep(0f, 1f, dt / 0.025f);
                        float decay  = Mathf.Exp(-dt * 1.55f);
                        float f = freqs[k];
                        sum += (Mathf.Sin(2f * Mathf.PI * f * dt) * 0.65f
                              + Mathf.Sin(2f * Mathf.PI * f * 2f * dt) * 0.22f
                              + Mathf.Sin(2f * Mathf.PI * f * 0.5f * dt) * 0.14f) * attack * decay * 0.22f;
                    }
                }
                d[i] = Mathf.Clamp(sum, -0.8f, 0.8f);
            }

            cachedFacadeChimeClip = AudioClip.Create("FacadeDiscoveryChime", n, 1, sr, false);
            cachedFacadeChimeClip.SetData(d, 0);
            return cachedFacadeChimeClip;
        }

        /// <summary>1. Léger froissement de pages et craquement subtil du cuir au décollage du livre.</summary>
        public static AudioClip GetBookFloatLeatherClip()
        {
            if (cachedFloatLeatherClip != null) return cachedFloatLeatherClip;
            int sr = 44100; float dur = 1.1f; int n = Mathf.RoundToInt(sr * dur);
            float[] d = new float[n];
            float prev = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float env = Mathf.Sin(Mathf.Clamp01(t / dur) * Mathf.PI);
                float white = Random.value * 2f - 1f;
                prev = prev * 0.88f + white * 0.12f; // Bruit doux filtré (papier)
                float rustle = prev * env * 0.45f;
                // Craquement subtil de cuir (impulsions graves espacées)
                float creakEnv = Mathf.Exp(-Mathf.Pow((t - 0.35f) * 14f, 2f)) + Mathf.Exp(-Mathf.Pow((t - 0.68f) * 16f, 2f)) * 0.7f;
                float creak = Mathf.Sin(2f * Mathf.PI * (92f + Mathf.Sin(t * 24f) * 14f) * t) * creakEnv * 0.22f;
                d[i] = Mathf.Clamp(rustle + creak, -0.8f, 0.8f);
            }
            cachedFloatLeatherClip = AudioClip.Create("BookFloatLeather", n, 1, sr, false);
            cachedFloatLeatherClip.SetData(d, 0);
            return cachedFloatLeatherClip;
        }

        /// <summary>2. Bruit réaliste et doux d'une ancienne reliure qui s'ouvre.</summary>
        public static AudioClip GetBookBindingCreakClip()
        {
            if (cachedBindingCreakClip != null) return cachedBindingCreakClip;
            int sr = 44100; float dur = 1.4f; int n = Mathf.RoundToInt(sr * dur);
            float[] d = new float[n];
            float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float fade = Mathf.SmoothStep(0f, 1f, Mathf.Min(t / 0.15f, (dur - t) / 0.35f));
                // Grain de reliure lent (oscillation grave modulée)
                float mod = Mathf.Sin(2f * Mathf.PI * 6.5f * t) * 0.5f + 0.5f;
                float creak = Mathf.Sin(2f * Mathf.PI * (115f + mod * 28f) * t) * mod * 0.22f;
                lp = lp * 0.92f + (Random.value * 2f - 1f) * 0.08f;
                d[i] = Mathf.Clamp((creak + lp * 0.35f) * fade, -0.8f, 0.8f);
            }
            cachedBindingCreakClip = AudioClip.Create("BookBindingCreak", n, 1, sr, false);
            cachedBindingCreakClip.SetData(d, 0);
            return cachedBindingCreakClip;
        }

        /// <summary>3. Montée progressive d'un souffle mystérieux à l'apparition de la lumière dorée.</summary>
        public static AudioClip GetMysteriousBreathClip()
        {
            if (cachedBreathClip != null) return cachedBreathClip;
            int sr = 44100; float dur = 2.8f; int n = Mathf.RoundToInt(sr * dur);
            float[] d = new float[n];
            float lp1 = 0f, lp2 = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float swell = Mathf.Sin(Mathf.Clamp01(t / dur) * Mathf.PI);
                swell = swell * swell;
                float white = Random.value * 2f - 1f;
                lp1 = lp1 * 0.94f + white * 0.06f;
                lp2 = lp2 * 0.985f + lp1 * 0.015f;
                // Souffle aérien + harmonique douce (Ré3 + La3)
                float pad = (Mathf.Sin(2f * Mathf.PI * 146.83f * t) * 0.14f
                           + Mathf.Sin(2f * Mathf.PI * 220.00f * t) * 0.10f) * swell;
                d[i] = Mathf.Clamp((lp1 - lp2) * swell * 1.4f + pad, -0.8f, 0.8f);
            }
            cachedBreathClip = AudioClip.Create("BookMysteriousBreath", n, 1, sr, false);
            cachedBreathClip.SetData(d, 0);
            return cachedBreathClip;
        }

        /// <summary>Froissement doux d'une seule page qui se tourne.</summary>
        public static AudioClip GetSinglePageFlipClip()
        {
            if (cachedPageFlipClip != null) return cachedPageFlipClip;
            int sr = 44100; float dur = 0.45f; int n = Mathf.RoundToInt(sr * dur);
            float[] d = new float[n];
            float prev = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float env = Mathf.Sin(Mathf.Clamp01(t / dur) * Mathf.PI);
                float white = Random.value * 2f - 1f;
                prev = prev * 0.80f + white * 0.20f;
                d[i] = Mathf.Clamp(prev * env * 0.42f, -0.8f, 0.8f);
            }
            cachedPageFlipClip = AudioClip.Create("BookSinglePageFlip", n, 1, sr, false);
            cachedPageFlipClip.SetData(d, 0);
            return cachedPageFlipClip;
        }

        /// <summary>4. Petits scintillements cristallins pour les particules dorées.</summary>
        public static AudioClip GetCrystalSparklesClip()
        {
            if (cachedSparklesClip != null) return cachedSparklesClip;
            int sr = 44100; float dur = 2.2f; int n = Mathf.RoundToInt(sr * dur);
            float[] d = new float[n];
            float[] freqs = { 1174.66f, 1479.98f, 1760.00f, 1318.51f, 1975.53f, 1567.98f }; // Ré6..Si6 cristallin
            float[] times = { 0.08f,    0.34f,    0.62f,    0.95f,    1.28f,    1.62f };
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float sum = 0f;
                for (int k = 0; k < freqs.Length; k++)
                {
                    float dt = t - times[k];
                    if (dt > 0f && dt < 0.9f)
                    {
                        float env = Mathf.SmoothStep(0f, 1f, dt / 0.02f) * Mathf.Exp(-dt * 4.8f);
                        sum += (Mathf.Sin(2f * Mathf.PI * freqs[k] * dt) * 0.6f
                              + Mathf.Sin(2f * Mathf.PI * freqs[k] * 2.0f * dt) * 0.2f) * env * 0.14f;
                    }
                }
                d[i] = Mathf.Clamp(sum, -0.8f, 0.8f);
            }
            cachedSparklesClip = AudioClip.Create("BookCrystalSparkles", n, 1, sr, false);
            cachedSparklesClip.SetData(d, 0);
            return cachedSparklesClip;
        }

        /// <summary>5. Résonance magique profonde et note discrète de Qanun/Oud au sommet du portail.</summary>
        public static AudioClip GetPortalPeakQanunClip()
        {
            if (cachedPortalQanunClip != null) return cachedPortalQanunClip;
            int sr = 44100; float dur = 2.4f; int n = Mathf.RoundToInt(sr * dur);
            float[] d = new float[n];
            // Arpège Hijaz discret : Ré4 (293.66), Fa#4 (369.99), La4 (440.00)
            float[] qFreqs = { 293.66f, 369.99f, 440.00f };
            float[] qTimes = { 0.10f,   0.38f,   0.68f };
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float resEnv = Mathf.SmoothStep(0f, 1f, t / 0.35f) * Mathf.Exp(-t * 1.1f);
                float deep = (Mathf.Sin(2f * Mathf.PI * 73.42f * t) * 0.25f
                            + Mathf.Sin(2f * Mathf.PI * 146.83f * t) * 0.18f) * resEnv;
                float qanun = 0f;
                for (int k = 0; k < qFreqs.Length; k++)
                {
                    float dt = t - qTimes[k];
                    if (dt > 0f)
                    {
                        float e = Mathf.Exp(-dt * 2.6f);
                        float f = qFreqs[k];
                        qanun += (Mathf.Sin(2f * Mathf.PI * f * dt) * 0.6f
                                + Mathf.Sin(2f * Mathf.PI * f * 2f * dt) * 0.28f
                                + Mathf.Sin(2f * Mathf.PI * f * 3f * dt) * 0.12f) * e * 0.18f;
                    }
                }
                d[i] = Mathf.Clamp(deep + qanun, -0.85f, 0.85f);
            }
            cachedPortalQanunClip = AudioClip.Create("BookPortalPeakQanun", n, 1, sr, false);
            cachedPortalQanunClip.SetData(d, 0);
            return cachedPortalQanunClip;
        }

        /// <summary>6. Dernière note douce et prolongée qui s'estompe à la révélation de la lettre.</summary>
        public static AudioClip GetFinalRevealNoteClip()
        {
            if (cachedFinalNoteClip != null) return cachedFinalNoteClip;
            int sr = 44100; float dur = 2.8f; int n = Mathf.RoundToInt(sr * dur);
            float[] d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / sr;
                float env = Mathf.SmoothStep(0f, 1f, t / 0.08f) * Mathf.Exp(-t * 1.35f);
                float f = 587.33f; // Ré5 pur et doux
                float note = (Mathf.Sin(2f * Mathf.PI * f * t) * 0.65f
                            + Mathf.Sin(2f * Mathf.PI * (f * 0.5f) * t) * 0.25f
                            + Mathf.Sin(2f * Mathf.PI * (f * 2f) * t) * 0.08f) * env * 0.26f;
                d[i] = Mathf.Clamp(note, -0.8f, 0.8f);
            }
            cachedFinalNoteClip = AudioClip.Create("BookFinalRevealNote", n, 1, sr, false);
            cachedFinalNoteClip.SetData(d, 0);
            return cachedFinalNoteClip;
        }

        // ========================================================= SYNTHÈSE PROCÉDURALE D'AMBIANCE
        /// <summary>Ouverture solennelle d'un vieux livre en cuir — froissement de pages et résonance.</summary>
        public static void PlayBookOpenSound(AudioClip customClip = null)
        {
            var inst = Ensure();
            if (customClip != null) { inst.sfxSource.PlayOneShot(customClip, 0.85f); return; }
            inst.sfxSource.PlayOneShot(GenerateBookOpenSound(), 0.80f);
        }

        static AudioClip GenerateBookOpenSound()
        {
            int sampleRate = 44100;
            float duration = 1.1f;
            int samples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t      = (float)i / sampleRate;
                float rustle = (Random.value * 2f - 1f) * 0.4f * Mathf.Exp(-t * 6f);
                float tone   = Mathf.Sin(2f * Mathf.PI * 329.63f * t) * 0.25f
                             + Mathf.Sin(2f * Mathf.PI * 493.88f * t) * 0.15f
                             + Mathf.Sin(2f * Mathf.PI * 659.25f * t) * 0.08f;
                data[i] = (rustle + tone * Mathf.Exp(-t * 1.8f)) * Mathf.Exp(-t * 2.8f) * 0.55f;
            }
            var clip = AudioClip.Create("BookOpen", samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        // ========================================================= SYNTHÈSE PROCÉDURALE D'AMBIANCE
        static AudioClip GeneratePluckedString(float freq, float duration)
        {
            int sampleRate = 44100;
            int samples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Exp(-t * 3.8f);
                float wave = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.65f
                           + Mathf.Sin(2f * Mathf.PI * freq * 2f * t) * 0.35f
                           + Mathf.Sin(2f * Mathf.PI * freq * 3f * t) * 0.18f
                           + Mathf.Sin(2f * Mathf.PI * freq * 4f * t) * 0.08f;
                data[i] = wave * envelope * 0.45f;
            }

            var clip = AudioClip.Create($"Oud_{freq}Hz", samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static AudioClip GenerateLockClick()
        {
            int sampleRate = 44100;
            float duration = 0.5f;
            int samples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[samples];

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                float env = Mathf.Exp(-t * 18f);
                float noise = (Random.value * 2f - 1f) * 0.35f;
                float tone = Mathf.Sin(2f * Mathf.PI * 480f * t) * 0.5f;
                data[i] = (noise + tone) * env * 0.7f;
            }

            var clip = AudioClip.Create("LockClick", samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>Boucle musicale procédurale de secours en mode Maqam Hijaz (Ré / Sol).</summary>
        static AudioClip GenerateProceduralMaloufLoop()
        {
            int sampleRate = 22050;
            float duration = 12.0f;
            int samples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[samples];

            // Notes du Maqam Hijaz : D3 (146.8), A3 (220), D4 (293.7), Eb4 (311.1), F#4 (370.0), G4 (392.0), A4 (440.0)
            float[] melodyFreqs = { 293.66f, 311.13f, 369.99f, 392.00f, 440.00f, 369.99f, 311.13f, 293.66f };
            float[] noteTimes   = { 0.5f,    2.0f,    3.5f,    5.0f,    6.5f,    8.0f,    9.5f,    10.8f };

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;

                // Drone acoustique continu (D3 + A3)
                float drone = Mathf.Sin(2f * Mathf.PI * 146.83f * t) * 0.05f
                            + Mathf.Sin(2f * Mathf.PI * 220.00f * t) * 0.03f;

                // Eau de fontaine douce (bruit filtré)
                float water = (Random.value * 2f - 1f) * 0.015f;

                // Notes d'Oud
                float melody = 0f;
                for (int n = 0; n < melodyFreqs.Length; n++)
                {
                    float dt = t - noteTimes[n];
                    if (dt >= 0f && dt < 2.0f)
                    {
                        float env = Mathf.Exp(-dt * 3.0f);
                        float f = melodyFreqs[n];
                        float pluck = Mathf.Sin(2f * Mathf.PI * f * dt) * 0.6f
                                    + Mathf.Sin(2f * Mathf.PI * f * 2f * dt) * 0.3f
                                    + Mathf.Sin(2f * Mathf.PI * f * 3f * dt) * 0.15f;
                        melody += pluck * env * 0.25f;
                    }
                }

                data[i] = Mathf.Clamp(drone + water + melody, -0.95f, 0.95f);
            }

            var clip = AudioClip.Create("ProceduralMaloufLoop", samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}