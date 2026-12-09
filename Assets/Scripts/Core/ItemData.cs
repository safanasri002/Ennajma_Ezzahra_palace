using UnityEngine;

namespace Ennejma
{
    public enum ItemType
    {
        Key,            // Clé (Miftah)
        Clue,           // Indice d'observation
        CulturalRelic,  // Objet du patrimoine (Machmoum, Chéchia, Khomsa...)
        Document,       // Manuscrit, partition de Malouf, lettre
        Talisman        // Talisman protecteur
    }

    /// <summary>
    /// Représente un objet ou une clé de la chasse aux trésors avec une empreinte culturelle tunisienne.
    /// </summary>
    [CreateAssetMenu(fileName = "Item_", menuName = "Ennejma/Item Culturel Tunisien")]
    public class ItemData : ScriptableObject
    {
        [Header("Identification")]
        public string id = "item_id";
        public ItemType itemType = ItemType.Key;

        [Header("Noms bilingues")]
        public string nameFR = "Clé de Kadhal";
        public string nameAR = "مفتاح الكذال";

        [Header("Sous-titre culturel")]
        public string subtitleFR = "Artisanat d'Ennejma Ezzahra";
        public string subtitleAR = "صناعة تقليدية - قصر النجمة الزاهرة";

        [Header("Descriptions")]
        [TextArea(2, 4)]
        public string descriptionFR = "Une clé ancienne sculptée dans le calcaire rose de Kadhal et le laiton ciselé.";
        [TextArea(2, 4)]
        public string descriptionAR = "مفتاح أثري منحوت من حجر الكذال الوردي والنحاس المنقوش.";

        [Header("Note historique / Patrimoine")]
        [TextArea(2, 5)]
        public string culturalNoteFR = "La pierre de Kadhal est la pierre noble emblématique des palais tunisiens et de Carthage depuis des siècles.";
        [TextArea(2, 5)]
        public string culturalNoteAR = "حجر الكذال هو الحجر النبيل الأصيل المميز لقصور تونس وقرطاج منذ القدم.";

        [Header("Visuel & Audio")]
        public Sprite icon;
        public Color themeColor = new Color(0.85f, 0.72f, 0.45f); // Doré laiton
    }
}
