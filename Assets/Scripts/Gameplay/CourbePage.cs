using UnityEngine;
using UnityEngine.UI;

namespace Ennejma
{
    /// <summary>
    /// Pose le texte d'un canevas uGUI sur la surface courbe d'une page du livre ancien :
    /// chaque sommet est soulevé à la hauteur de la page (AncientBookMeshBuilder.PageTopY) à l'endroit
    /// où il tombe, au lieu de flotter à plat au-dessus du galbe.
    /// Le canevas est posé dans le plan y = 0 de l'aile, tourné de 90° autour de X :
    /// x du canevas = x de l'aile, y du canevas = z de l'aile, z du canevas = −y de l'aile.
    /// </summary>
    [RequireComponent(typeof(Graphic))]
    public class CourbePage : BaseMeshEffect
    {
        [Tooltip("Mètres par unité du canevas (échelle du canevas).")]
        public float echelle = 0.0002f;
        [Tooltip("Position x du centre du canevas dans l'aile (m).")]
        public float centreX;
        [Tooltip("Hauteur de l'encre au-dessus du papier (m), contre le scintillement.")]
        public float decalage = 0.0006f;

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || echelle <= 0f) return;
            float w = AncientBookMeshBuilder.WingWidth;
            float l = AncientBookMeshBuilder.BookLength;
            var vert = new UIVertex();
            for (int i = 0; i < vh.currentVertCount; i++)
            {
                vh.PopulateUIVertex(ref vert, i);
                float xAile = centreX + vert.position.x * echelle;
                float zAile = vert.position.y * echelle;
                float u = Mathf.Clamp01(Mathf.Abs(xAile) / w);
                float v = Mathf.Clamp01(zAile / l + 0.5f);
                float h = AncientBookMeshBuilder.PageTopY(u, v) + decalage;
                vert.position.z = -h / echelle;
                vh.SetUIVertex(vert, i);
            }
        }
    }
}
