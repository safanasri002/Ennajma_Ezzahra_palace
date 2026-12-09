using System.IO;
using UnityEditor;
using UnityEngine;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// Générateur d'assets ScriptableObjects culturels tunisiens pour la chasse au trésor.
    /// Crée les clés authentiques (Miftah al-Kadhal), talismans (Khomsa), machmoums et fiches de carnet.
    /// </summary>
    public static class TunisianAssetsFactory
    {
        public const string Folder = "Assets/Data/CulturalData";

        [MenuItem("Ennejma/Chasse au Trésor/Générer les Objets et Fiches Culturelles", priority = 20)]
        public static void GenerateAllAssets()
        {
            EnsureFolder(Folder);

            // 1. CLÉ DU PALAIS : MIFTAH AL-KADHAL
            var keyKadhal = CreateOrLoad<ItemData>("Item_Miftah_Kadhal");
            keyKadhal.id = "key_miftah_kadhal";
            keyKadhal.itemType = ItemType.Key;
            keyKadhal.nameFR = "Miftah al-Kadhal (Clé d'Ennejma)";
            keyKadhal.nameAR = "مفتاح الكذال - مفتاح النجمة";
            keyKadhal.subtitleFR = "Clé ouvragée en pierre de Kadhal et laiton";
            keyKadhal.subtitleAR = "مفتاح أندلسي منحوت من حجر الكذال والنحاس";
            keyKadhal.descriptionFR = "Une clé ancienne ornée de l'étoile de Vénus à 8 branches. Elle ouvre le grand portail de la demeure.";
            keyKadhal.descriptionAR = "مفتاح عتيق منقوش بنجمة الزهرة ثمانية الأضلاع. يفتح الباب الرئيسي للقصر.";
            keyKadhal.culturalNoteFR = "La pierre de Kadhal est extraite des collines au sud de Tunis depuis l'Antiquité punique et romaine.";
            keyKadhal.culturalNoteAR = "حجر الكذال يُستخرج من مقالع جنوب تونس العاصمة منذ العهد البوني والروماني.";
            keyKadhal.themeColor = new Color(0.92f, 0.78f, 0.35f);
            EditorUtility.SetDirty(keyKadhal);

            // 2. OBJET DU PATRIMOINE : MACHMOUM DE SIDI BOU SAÏD
            var machmoum = CreateOrLoad<ItemData>("Item_Machmoum_Jasmin");
            machmoum.id = "relic_machmoum";
            machmoum.itemType = ItemType.CulturalRelic;
            machmoum.nameFR = "Machmoum de Jasmin & Fell";
            machmoum.nameAR = "مشموم الفل والياسمين";
            machmoum.subtitleFR = "Emblème olfactif de Sidi Bou Saïd";
            machmoum.subtitleAR = "رمز الأصالة والترحاب بسيدي بوسعيد";
            machmoum.descriptionFR = "Bouquet d'œillets de jasmin et de fell blanc montés sur une tige d'alfa sauvage, noué d'un fil rouge.";
            machmoum.descriptionAR = "باقة من أزهار الياسمين والفل الناصع مثبتة بعيدان الحلفاء ومشدودة بخيط أحمر.";
            machmoum.culturalNoteFR = "Le baron d'Erlanger fit planter des milliers de jasmins odorants dans les terrasses surplombant la mer.";
            machmoum.culturalNoteAR = "قام البارون ديرلانجي بغرس آلاف شجيرات الياسمين الفواحة في شرفات القصر المطلة على البحر.";
            machmoum.themeColor = new Color(0.98f, 0.98f, 0.92f);
            EditorUtility.SetDirty(machmoum);

            // 3. TALISMAN : KHOMSA D'ARGENT
            var khomsa = CreateOrLoad<ItemData>("Item_Khomsa_Argent");
            khomsa.id = "talisman_khomsa";
            khomsa.itemType = ItemType.Talisman;
            khomsa.nameFR = "Khomsa d'Argent Ciselé";
            khomsa.nameAR = "خمسة من الفضة المنقوشة";
            khomsa.subtitleFR = "Amulette protectrice tunisienne";
            khomsa.subtitleAR = "رمز حماية تراثي تونسي";
            khomsa.descriptionFR = "Une main de Fatma en filigrane d'argent tunisien, gravée d'entrelacs floraux.";
            khomsa.descriptionAR = "يد فاطمة مصوغة من خيوط الفضة التونسية الموشاة بنقوش نباتية مورقة.";
            khomsa.culturalNoteFR = "Symbole protecteur millénaire présent sur les battants de portes cloutées de Sidi Bou Saïd.";
            khomsa.culturalNoteAR = "رمز وقاية متجذر في الذاكرة التونسية يزين أبواب سيدي بوسعيد المسمرة.";
            khomsa.themeColor = new Color(0.85f, 0.88f, 0.95f);
            EditorUtility.SetDirty(khomsa);

            // 4. DOCUMENT : PARTITION DE MALOUF
            var partition = CreateOrLoad<ItemData>("Item_Partition_Malouf");
            partition.id = "doc_partition_malouf";
            partition.itemType = ItemType.Document;
            partition.nameFR = "Partition de Malouf (Nawbat al-Sika)";
            partition.nameAR = "نوتة مالوف تونسي - نوبة السيكاه";
            partition.subtitleFR = "Manuscrit du baron d'Erlanger (1928)";
            partition.subtitleAR = "مخطوط للبارون ديرلانجي (1928)";
            partition.descriptionFR = "Notes manuscrites transcrivant pour la première fois la tradition orale des maîtres musiciens de Tunis.";
            partition.descriptionAR = "تدوين موسيقي يوثق لأول مرة التراث الشفوي لشيوخ الموسيقى التونسية.";
            partition.culturalNoteFR = "Ennejma Ezzahra est le berceau du premier inventaire scientifique de la musique arabo-méditerranéenne.";
            partition.culturalNoteAR = "قصر النجمة الزاهرة هو مهد أول توثيق علمي للموسيقى العربية والمتوسطية.";
            partition.themeColor = new Color(0.85f, 0.72f, 0.55f);
            EditorUtility.SetDirty(partition);

            // ----------------------------------------------------------------- FICHES DU CARNET
            // Fiche 1 : Vénus / Ennejma Ezzahra
            var entryVenus = CreateOrLoad<CulturalEntryData>("Entry_Ennejma_Venus");
            entryVenus.entryID = "entry_ennejma_venus";
            entryVenus.category = CulturalCategory.Histoire;
            entryVenus.titleFR = "L'Étoile Vénus - Ennejma Ezzahra";
            entryVenus.titleAR = "النجمة الزاهرة - كوكب الزهرة";
            entryVenus.subtitleFR = "Origine poétique du nom de la demeure";
            entryVenus.subtitleAR = "أصل التسمية الشاعرية للقصر";
            entryVenus.historicalTextFR =
                "Le baron Rodolphe d'Erlanger baptisa sa demeure Ennejma Ezzahra en hommage à l'astre de Vénus, " +
                "l'étoile du matin et du soir qui scintille au-dessus des eaux calmes du golfe de Tunis. " +
                "Bâti de 1912 à 1922, le palais est une déclaration d'amour à la civilisation arabo-andalouse.";
            entryVenus.historicalTextAR =
                "أطلق البارون رودولف ديرلانجي على قصره اسم النجمة الزاهرة تيمناً بكوكب الزهرة، " +
                "نجمة الصباح والمساء التي تتلألأ فوق مياه خليج تونس الهادئة. " +
                "شُيّد القصر بين 1912 و1922 كرسالة حب وإحياء للحضارة العربية الأندلسية.";
            entryVenus.didYouKnowFR =
                "Le décret de 1915 imposant la peinture bleue et blanche des maisons de Sidi Bou Saïd " +
                "fut promulgué sous l'influence directe du baron d'Erlanger pour préserver la poésie du village !";
            entryVenus.didYouKnowAR =
                "صدر المرسوم التاريخي لسنة 1915 المانع لتغيير لون القرية الأزرق والأبيض بإيعاز من البارون " +
                "لحماية رونق القرية ومحيطها الروحي والفني!";
            EditorUtility.SetDirty(entryVenus);

            // Fiche 2 : Pierre de Kadhal et arc outrepassé
            var entryKadhal = CreateOrLoad<CulturalEntryData>("Entry_Architecture_Kadhal");
            entryKadhal.entryID = "entry_architecture_kadhal";
            entryKadhal.category = CulturalCategory.Architecture;
            entryKadhal.titleFR = "L'Arc Outrepassé & La Pierre de Kadhal";
            entryKadhal.titleAR = "القوس المتجاوز وحجر الكذال";
            entryKadhal.subtitleFR = "Le noble calcaire tunisien et la géométrie andalouse";
            entryKadhal.subtitleAR = "الحجر التونسي النبيل والهندسة الأندلسية";
            entryKadhal.historicalTextFR =
                "L'entrée du palais se distingue par son arc outrepassé (en fer à cheval), emblème architectural " +
                "venu de Cordoue et de Kairouan. Les claveaux sont taillés dans la célèbre pierre de Kadhal, " +
                "un calcaire marbrier d'une grande finesse qui se patine d'un rose doré au soleil couchant.";
            entryKadhal.historicalTextAR =
                "يتميز مدخل القصر بقوسه المتجاوز (حدوة الحصان)، الرمز المعماري الأصيل القادم من القيروان وقرطبة. " +
                "صُنعت أجزاء القوس من حجر الكذال المشهور بنعومته ولونه الوردي الدافئ عند غروب الشمس.";
            entryKadhal.didYouKnowFR =
                "À Ennejma Ezzahra, les arcs alternent souvent des claveaux blancs et sombres, une technique " +
                "nommée 'Ablaq' héritée des grands palais omeyyades et mamelouks.";
            entryKadhal.didYouKnowAR =
                "في قصر النجمة الزاهرة، تتناوب حجارة الأقواس بين الأبيض والداكن، وهي تقنية تسمى 'الأبلق' " +
                "المتوارثة في العمارة الإسلامية الكبرى.";
            EditorUtility.SetDirty(entryKadhal);

            // Fiche 3 : Malouf tunisien et CMAM
            var entryMalouf = CreateOrLoad<CulturalEntryData>("Entry_Musique_Malouf");
            entryMalouf.entryID = "entry_musique_malouf";
            entryMalouf.category = CulturalCategory.Musique;
            entryMalouf.titleFR = "Le Malouf Tunisien & Le Palais de la Musique";
            entryMalouf.titleAR = "المالوف التونسي وقصر الموسيقى العربية";
            entryMalouf.subtitleFR = "Le Centre des Musiques Arabes et Méditerranéennes (CMAM)";
            entryMalouf.subtitleAR = "مركز الموسيقى العربية والمتوسطية ومتحف الآلات";
            entryMalouf.historicalTextFR =
                "Aujourd'hui, Ennejma Ezzahra abrite le CMAM et la Phonothèque Nationale de Tunisie. " +
                "C'est ici que résonne le Malouf, musique savante arabo-andalouse transmise depuis la chute de Grenade. " +
                "Le musée du palais conserve une collection inestimable de luths (Oud), rebecs, kanuns et neys.";
            entryMalouf.historicalTextAR =
                "يحتضن القصر اليوم مركز الموسيقى العربية والمتوسطية والخزينة الوطنية للتسجيلات الصوتية. " +
                "هنا يعيش تراث المالوف التونسي العريق المحفوظ منذ قرون، ويضم المتحف مجموعات نادرة من الأعواد " +
                "والربابات والقوانين والنايات التاريخية.";
            entryMalouf.didYouKnowFR =
                "C'est Rodolphe d'Erlanger qui a initié en 1932 le célèbre Congrès de Musique Arabe du Caire, " +
                "réunissant pour la première fois musicologues occidentaux et maîtres orientaux !";
            entryMalouf.didYouKnowAR =
                "البارون ديرلانجي هو صاحب فكرة المؤتمر الأول للموسيقى العربية بالقاهرة سنة 1932، " +
                "والذي جمع لأول مرة كبار علماء وموسيقيي الشرق والغرب!";
            EditorUtility.SetDirty(entryMalouf);

            // Fiche 4 : Le Zellige andalou
            var entryZellige = CreateOrLoad<CulturalEntryData>("Entry_Zellige_Andalou");
            entryZellige.entryID = "entry_zellige_andalou";
            entryZellige.category = CulturalCategory.Architecture;
            entryZellige.titleFR = "Le Zellige & La Rosace à 8 Branches";
            entryZellige.titleAR = "الزليج الأندلسي ونجمة الثمانية";
            entryZellige.subtitleFR = "Art de la céramique émaillée et symbolisme cosmique";
            entryZellige.subtitleAR = "فن الخزف المنقوش والدلالات الهندسية الروحية";
            entryZellige.historicalTextFR =
                "Sur l'esplanade du palais, le sol est orné d'une majestueuse rosace en zellige à 8 branches. " +
                "Cette forme géométrique, le 'Khatim Sulayman', symbolise l'harmonie cosmique et la rose des vents. " +
                "Les émaux vert émeraude, bleu cobalt et ocre rappellent la mer, le ciel et la terre de Tunisie.";
            entryZellige.historicalTextAR =
                "تتوسط ساحة القصر فسيفساء بديعة من الزليج تشكل نجمة ثمانية ترمز لتوازن الكون وجهات الرياح. " +
                "ألوانها المستوحاة من الأخضر الزمردي والأزرق الفيروزي والأصفر تجسد سماء وبحر وتراب تونس الخضراء.";
            entryZellige.didYouKnowFR =
                "Les artisans morisques expulsés d'Andalousie au XVIIe siècle ont importé à Testour et Tunis " +
                "les secrets de cuisson de ces faïences émaillées aux reflets inaltérables.";
            entryZellige.didYouKnowAR =
                "الحرفيون الأندلسيون الذين استقروا بتستور وتونس في القرن السابع عشر نقلوا أسرار حرق وتزجيج " +
                "هذه الخزفيات الخالدة!";
            EditorUtility.SetDirty(entryZellige);

            AssetDatabase.SaveAssets();
            Debug.Log("[Ennejma] Tous les objets et fiches culturelles tunisiens ont été générés dans " + Folder);
        }

        static T CreateOrLoad<T>(string assetName) where T : ScriptableObject
        {
            string path = $"{Folder}/{assetName}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }
            return asset;
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
