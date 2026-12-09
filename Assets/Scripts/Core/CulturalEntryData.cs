using UnityEngine;

namespace Ennejma
{
    public enum CulturalCategory
    {
        Architecture,   // العمارة والحرف (Zellige, Kadhal, Moucharabieh, Naqsh Hadida)
        Musique,        // الموسيقى والآلات (Malouf, Oud, Nay, Congrès 1932)
        Histoire,       // التاريخ والقصور (Baron d'Erlanger, Sidi Bou Saïd, 1915)
        Traditions      // التقاليد والتراث (Machmoum, Jasmin, Fell, Habit traditionnel)
    }

    /// <summary>
    /// Fiche du Carnet de Découverte Culturelle (bilingue français / arabe).
    /// Débloquée au fil de l'exploration et de la résolution des énigmes.
    /// </summary>
    [CreateAssetMenu(fileName = "Entry_", menuName = "Ennejma/Fiche Carnet Culturel")]
    public class CulturalEntryData : ScriptableObject
    {
        [Header("Identification")]
        public string entryID = "entry_id";
        public CulturalCategory category = CulturalCategory.Architecture;

        [Header("Titres")]
        public string titleFR = "L'Étoile Vénus - Ennejma Ezzahra";
        public string titleAR = "النجمة الزاهرة - كوكب الزهرة";

        [Header("Sous-titres")]
        public string subtitleFR = "L'astre du soir et l'architecture arabo-andalouse";
        public string subtitleAR = "كوكب الصباح والعمارة العربية الأندلسية";

        [Header("Texte historique et culturel")]
        [TextArea(3, 8)]
        public string historicalTextFR =
            "Édifié entre 1912 et 1922 sur la colline sacrée de Sidi Bou Saïd par le baron Rodolphe d'Erlanger, " +
            "le palais doit son nom poétique à l'étoile Vénus (النجمة الزاهرة). Véritable chef-d'œuvre de la renaissance " +
            "arabo-andalouse, il réunit les meilleurs maîtres artisans (M'aallem) de Tunis, du Maroc et d'Andalousie.";

        [TextArea(3, 8)]
        public string historicalTextAR =
            "بُني القصر بين سنتي 1912 و1922 على ربوة سيدي بوسعيد الخلابة بمبادرة من البارون رودولف ديرلانجي. " +
            "يحمل القصر اسم كوكب الزهرة (النجمة الزاهرة). يُعد القصر درة العمارة العربية الأندلسية، " +
            "حيث استقطب أمهر الصناع والحرفيين والمعلمين من تونس والمغرب والأندلس.";

        [Header("Le saviez-vous ? / هل تعلم ؟")]
        [TextArea(2, 6)]
        public string didYouKnowFR =
            "C'est le baron d'Erlanger qui inspira le décret beylical du 28 août 1915 classant le village " +
            "de Sidi Bou Saïd et imposant la légendaire harmonie des façades blanchies à la chaux et des menuiseries bleues !";

        [TextArea(2, 6)]
        public string didYouKnowAR =
            "البارون ديرلانجي هو صاحب فكرة المرسوم البايوي الصادر في 28 أوت 1915 لحماية قرية سيدي بوسعيد " +
            "وفرض طابعها المعماري الفريد باللونين الأبيض الناصع والأزرق الزاهي!";

        [Header("Médias")]
        public Sprite illustration;
        public AudioClip audioExcerpt; // Extrait musical de Malouf ou récitation
    }
}
