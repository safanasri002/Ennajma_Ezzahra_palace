using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ennejma
{
    /// <summary>
    /// Orchestre l'initialisation de la scène 03_Etage_Chambres :
    /// - Garantit PlayerInteractor sur Visiteur et les services partagés
    /// - Attache l'énigme « La palette mystérieuse » à l'objet Palette_Peintre existant
    ///   et relie Boite_Couleurs comme compartiment secret, sans déclenchement automatique.
    /// </summary>
    public class AtelierChambreController : MonoBehaviour
    {
        public const string SceneName = "03_Etage_Chambres";

        static bool sceneHookRegistered;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterSceneHook()
        {
            if (sceneHookRegistered) return;
            sceneHookRegistered = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != SceneName) return;

            if (FindAnyObjectByType<AtelierChambreController>() == null)
            {
                var go = new GameObject("AtelierChambreController");
                go.AddComponent<AtelierChambreController>();
            }
        }

        void Start()
        {
            if (SceneManager.GetActiveScene().name != SceneName) return;

            SetupPlayerAndServices();
            SetupMysteriousPalette();
        }

        void SetupPlayerAndServices()
        {
            var player = FindAnyObjectByType<FirstPersonController>();
            if (player != null && player.GetComponent<PlayerInteractor>() == null)
            {
                player.gameObject.AddComponent<PlayerInteractor>();
            }

            InventoryManager.Ensure();
            CulturalNotebook.Ensure();
            TunisianAudioService.Ensure();

            if (FindAnyObjectByType<CulturalNotebookUI>() == null)
            {
                var uiGo = new GameObject("CulturalNotebookUI");
                uiGo.AddComponent<CulturalNotebookUI>();
            }
        }

        void SetupMysteriousPalette()
        {
            if (FindAnyObjectByType<MysteriousPaletteDiscovery>() != null) return;

            var paletteObj = GameObject.Find("Palette_Peintre");
            if (paletteObj == null)
            {
                Debug.LogWarning("[Ennejma] Palette_Peintre introuvable dans 03_Etage_Chambres.");
                return;
            }

            var discovery = paletteObj.AddComponent<MysteriousPaletteDiscovery>();
            var boxObj = GameObject.Find("Boite_Couleurs");
            if (boxObj != null)
            {
                discovery.secretCompartmentTarget = boxObj.transform;
            }
        }
    }
}
