using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Scène 8 (musée des instruments) : livre ancien du musée, posé sur un lutrin dans le vestibule bleu,
    /// sous le puits de lumière. Son texte présente le musée et la passion du baron pour la musique arabe
    /// (TextesLivres.Musee*). Il ne fait pas avancer la chasse au trésor de l'extérieur.
    /// </summary>
    public class MuseeGameplay : MonoBehaviour
    {
        public const string SceneMusee = "08_Musee_Instruments";

        // Vestibule bleu : x 7,8 → 9,7 ; z 3,5 → 5,7 ; passage à z = 4,6. Le couloir d'accès débouche au milieu du
        // mur nord : le lutrin est en face, contre le mur sud, sous le puits de lumière, entre le meuble de bois et
        // le battant de la porte est ; le livre est tourné vers le nord (le visiteur qui arrive le lit en regardant au sud).
        static readonly Vector3 PositionLivre = new Vector3(8.89f, 0.96f, 3.77f);
        const float Orientation = 180f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoInitialize()
        {
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != SceneMusee) return;
            if (FindAnyObjectByType<MuseeGameplay>() == null)
                new GameObject("MuseeGameplay").AddComponent<MuseeGameplay>();
        }

        void Start()
        {
            var player = FindAnyObjectByType<FirstPersonController>();
            if (player != null && player.GetComponent<PlayerInteractor>() == null)
                player.gameObject.AddComponent<PlayerInteractor>();
            TunisianAudioService.Ensure();
            ForgottenMelodyDiscovery.EnsureInScene();

            if (GameObject.Find("Livre_Ancien_Musee") != null) return;

            var bookGo = new GameObject("Livre_Ancien_Musee");
            bookGo.transform.position = PositionLivre;
            bookGo.transform.rotation = Quaternion.Euler(-18f, Orientation, 0f);

            var col = bookGo.AddComponent<BoxCollider>();
            col.center = new Vector3(0.06f, 0.02f, 0f);
            col.size = new Vector3(AncientBookMeshBuilder.WingWidth * 1.6f, 0.28f, AncientBookMeshBuilder.BookLength + 0.14f);

            var book = bookGo.AddComponent<AncientBookController>();
            book.leftPageText = TextesLivres.MuseeGauche;
            book.rightPageText = TextesLivres.MuseeDroite;
            book.advancesQuest = false;

            // Lutrin en bois sombre, comme le mobilier de bois du vestibule
            var urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var bois = new Material(urpLit) { color = new Color(0.2f, 0.12f, 0.07f) };
            if (bois.HasProperty("_Smoothness")) bois.SetFloat("_Smoothness", 0.3f);

            var stand = new GameObject("Lutrin_Livre_Musee");
            // le lutrin est décalé de 9 cm vers la droite du livre (repère du livre), comme à l'entrée
            stand.transform.SetPositionAndRotation(PositionLivre + Quaternion.Euler(0f, Orientation, 0f) * new Vector3(0.09f, 0f, 0f) + Vector3.up * (0.48f - PositionLivre.y),
                                                   Quaternion.Euler(0f, Orientation, 0f));
            Piece(stand.transform, PrimitiveType.Cube, new Vector3(0f, -0.45f, 0f), new Vector3(0.42f, 0.06f, 0.36f), Vector3.zero, bois);
            Piece(stand.transform, PrimitiveType.Cylinder, new Vector3(0f, -0.02f, 0f), new Vector3(0.09f, 0.44f, 0.09f), Vector3.zero, bois);
            Piece(stand.transform, PrimitiveType.Cube, new Vector3(0f, 0.44f, 0f), new Vector3(0.44f, 0.028f, 0.38f), new Vector3(-18f, 0f, 0f), bois);
        }

        static void Piece(Transform parent, PrimitiveType type, Vector3 pos, Vector3 scale, Vector3 euler, Material mat)
        {
            var go = GameObject.CreatePrimitive(type);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.transform.localEulerAngles = euler;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            Destroy(go.GetComponent<Collider>());
        }
    }
}
