using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ennejma
{
    /// <summary>
    /// Initialise et orchestre la Chasse au Trésor du Palais Ennejma Ezzahra (Scène 1 - Extérieur).
    /// Met en place le parchemin de la Skifa, le Machmoum de jasmin, le Belvédère du Baron,
    /// la Vasque du Jardin Persan, le Coffre aux Trésors secret et le portail du palais.
    /// </summary>
    public class PalaceExteriorGameplay : MonoBehaviour
    {
        [Header("Reliques & Clés")]
        public ItemData keyKadhal;
        public ItemData machmoumJasmin;
        public ItemData amuletVenus;
        public ItemData treasureMedallion;

        [Header("Fiches du Carnet Culturel")]
        public CulturalEntryData entryVenus;
        public CulturalEntryData entryKadhal;
        public CulturalEntryData entryZellige;
        public CulturalEntryData entryMalouf;
        public CulturalEntryData entryTreasure;

        public const string SceneExterieur = "01_Exterieur";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoInitialize()
        {
            // La chasse au trésor de l'extérieur ne concerne que la scène 1 (sinon ses objets apparaissent
            // dans le vide des autres scènes : musée, hall…).
            if (SceneManager.GetActiveScene().name != SceneExterieur) return;
            if (FindAnyObjectByType<PalaceExteriorGameplay>() == null)
            {
                var go = new GameObject("PalaceExteriorGameplay");
                go.AddComponent<PalaceExteriorGameplay>();
            }
        }

        void Start()
        {
            EnsureDataAssets();
            SetupPlayerComponents();
            SetupFacadeDiscovery();
            SetupSeaPanoramaDiscovery();
            SetupBaronEaselDiscovery();
            SetupBlueStonesDiscovery();
            SetupGardenScentsDiscovery();
            SetupFinalChallengeAndCoffret();
            SetupAncientBook();
            SetupGardenMachmoum();
            SetupEaselInspection();
            SetupFountainPuzzle();
            SetupTreasureChest();
            SetupLockedEntrance();

            // Débloquer les premières fiches d'introduction dans le carnet
            if (entryVenus != null) CulturalNotebook.Ensure().UnlockEntry(entryVenus);
            if (entryMalouf != null) CulturalNotebook.Ensure().UnlockEntry(entryMalouf);

            // Initialiser le service audio (sans musique de fond en boucle, sons d'ouverture de livre conservés)
            TunisianAudioService.Ensure();

            // Message d'accueil
            CulturalNotebookUI.Instance?.ShowToast(
                "✨ <b>L'Étoile Perdue — Les Secrets d'Ennejma Ezzahra</b>\n" +
                "<b>[Tab]</b> Journal de Quête | <b>[J]</b> Carnet Culturel | <b>[E]</b> Interagir",
                7f);
        }

        void EnsureDataAssets()
        {
            if (keyKadhal == null)
            {
                keyKadhal = ScriptableObject.CreateInstance<ItemData>();
                keyKadhal.id = "key_miftah_kadhal";
                keyKadhal.itemType = ItemType.Key;
                keyKadhal.nameFR = "Miftah al-Kadhal (Clé d'Ennejma)";
                keyKadhal.nameAR = "مفتاح الكذال - مفتاح النجمة";
                keyKadhal.descriptionFR = "Une clé ancienne sculptée dans le calcaire de Kadhal et le laiton ciselé.";
                keyKadhal.descriptionAR = "مفتاح أثري منحوت من حجر الكذال الوردي والنحاس المنقوش.";
            }

            if (machmoumJasmin == null)
            {
                machmoumJasmin = ScriptableObject.CreateInstance<ItemData>();
                machmoumJasmin.id = "relic_machmoum";
                machmoumJasmin.itemType = ItemType.CulturalRelic;
                machmoumJasmin.nameFR = "Machmoum de Jasmin & Fell";
                machmoumJasmin.nameAR = "مشموم الفل والياسمين";
                machmoumJasmin.descriptionFR = "Bouquet d'œillets de jasmin et de fell montés sur tige d'alfa sauvage.";
                machmoumJasmin.descriptionAR = "باقة من أزهار الياسمين والفل الناصع مثبتة بعيدان الحلفاء.";
            }

            if (amuletVenus == null)
            {
                amuletVenus = ScriptableObject.CreateInstance<ItemData>();
                amuletVenus.id = "relic_amulet_venus";
                amuletVenus.itemType = ItemType.CulturalRelic;
                amuletVenus.nameFR = "Khomsa d'Argent du Baron";
                amuletVenus.nameAR = "خمسة الفضة التونسية للبارون";
                amuletVenus.descriptionFR = "Amulette protectrice en filigrane d'argent gravée de l'Étoile de Vénus.";
                amuletVenus.descriptionAR = "تميمة تونسية من الفضة الخالصة منقوشة بنجمة الزهرة لحفظ القصر.";
            }

            if (treasureMedallion == null)
            {
                treasureMedallion = ScriptableObject.CreateInstance<ItemData>();
                treasureMedallion.id = "relic_gold_medallion";
                treasureMedallion.itemType = ItemType.CulturalRelic;
                treasureMedallion.nameFR = "L'Étoile d'Or d'Ennejma Ezzahra";
                treasureMedallion.nameAR = "نجمة الزهرة الذهبية (كنز القصر)";
                treasureMedallion.descriptionFR = "Le trésor légendaire du Baron d'Erlanger : l'Étoile de Vénus en or massif.";
                treasureMedallion.descriptionAR = "الكنز الأسطوري للبارون ديرلانجي: نجمة الزهرة الثمانية من الذهب الخالص.";
            }

            if (entryVenus == null)
            {
                entryVenus = ScriptableObject.CreateInstance<CulturalEntryData>();
                entryVenus.entryID = "entry_ennejma_venus";
                entryVenus.category = CulturalCategory.Histoire;
                entryVenus.titleFR = "L'Étoile Vénus - Ennejma Ezzahra";
                entryVenus.titleAR = "النجمة الزاهرة - كوكب الزهرة";
                entryVenus.subtitleFR = "Origine du nom du palais";
                entryVenus.subtitleAR = "أصل تسمية القصر";
                entryVenus.historicalTextFR =
                    "Le baron Rodolphe d'Erlanger baptisa sa demeure Ennejma Ezzahra en hommage à l'étoile Vénus (النجمة الزاهرة), " +
                    "l'astre qui scintille au crépuscule au-dessus du golfe de Tunis. Bâti entre 1912 et 1922, le palais est une ode à l'architecture arabo-andalouse.";
                entryVenus.historicalTextAR =
                    "أطلق البارون رودولف ديرلانجي على قصره اسم النجمة الزاهرة تيمناً بكوكب الزهرة الساطع فوق خليج تونس. شُيّد القصر بين 1912 و1922 كتحفة خالدة للعمارة العربية الأندلسية.";
                entryVenus.didYouKnowFR =
                    "Le décret beylical de 1915 imposant la peinture bleue et blanche des maisons de Sidi Bou Saïd fut inspiré par le baron d'Erlanger pour préserver l'harmonie du village !";
                entryVenus.didYouKnowAR =
                    "صدر المرسوم التاريخي لسنة 1915 لحماية طابع سيدي بوسعيد المعماري باللونين الأبيض والأزرق باقتراح مباشر من البارون ديرلانجي!";
            }

            if (entryKadhal == null)
            {
                entryKadhal = ScriptableObject.CreateInstance<CulturalEntryData>();
                entryKadhal.entryID = "entry_architecture_kadhal";
                entryKadhal.category = CulturalCategory.Architecture;
                entryKadhal.titleFR = "La Pierre de Kadhal & L'Arc Outrepassé";
                entryKadhal.titleAR = "حجر الكذال والقوس المتجاوز";
                entryKadhal.subtitleFR = "Le noble calcaire tunisien";
                entryKadhal.subtitleAR = "الحجر التونسي النبيل والهندسة الأندلسية";
                entryKadhal.historicalTextFR =
                    "La grande entrée du palais s'orne d'un arc outrepassé (fer à cheval) sculpté dans la pierre de Kadhal, calcaire noble extrait au sud de Tunis.";
                entryKadhal.historicalTextAR =
                    "مدخل القصر يتوج بقوس متجاوز أصيل منحوت من حجر الكذال التونسي المشهور بصلابته ورونقه الوردي.";
                entryKadhal.didYouKnowFR =
                    "Les maîtres tailleurs de pierre de Tunis alternaient claveaux clairs et sombres selon la technique de l'Ablaq.";
                entryKadhal.didYouKnowAR =
                    "تناوب الحجارة البيضاء والداكنة في الأقواس هي تقنية 'الأبلق' المتوارثة في العمارة الإسلامية.";
            }

            if (entryZellige == null)
            {
                entryZellige = ScriptableObject.CreateInstance<CulturalEntryData>();
                entryZellige.entryID = "entry_zellige_andalou";
                entryZellige.category = CulturalCategory.Architecture;
                entryZellige.titleFR = "Le Zellige & La Fontaine de Marbre";
                entryZellige.titleAR = "الزليج الأندلسي وفسقية المرمر";
                entryZellige.subtitleFR = "Harmonie de l'eau et de la faïence";
                entryZellige.subtitleAR = "تناغم خرير الماء وبريق الخزف الأندلسي";
                entryZellige.historicalTextFR =
                    "La fontaine octogonale en marbre blanc est garnie de carreaux de zellige vert émeraude et bleu cobalt. Les maîtres artisans morisques ont transmis cet art géométrique séculaire.";
                entryZellige.historicalTextAR =
                    "الفسقية الرخامية مزينة بمربعات الزليج الأخضر والأزرق، عاكسة مهارة الحرفيين الأندلسيين وتناغم الماء مع فن الخزف.";
                entryZellige.didYouKnowFR =
                    "La forme octogonale de la fontaine et la rosace à 8 branches symbolisent l'Étoile de Vénus et la rose des vents.";
                entryZellige.didYouKnowAR =
                    "الشكل الثماني للفسقية والنجمة يرمز لكوكب الزهرة وجهات الرياح وتوازن الطبيعة.";
            }

            if (entryMalouf == null)
            {
                entryMalouf = ScriptableObject.CreateInstance<CulturalEntryData>();
                entryMalouf.entryID = "entry_musique_malouf";
                entryMalouf.category = CulturalCategory.Musique;
                entryMalouf.titleFR = "Le Malouf Tunisien & Le Palais d'Erlanger";
                entryMalouf.titleAR = "المالوف التونسي وقصر البارون ديرلانجي";
                entryMalouf.subtitleFR = "Le sanctuaire de la musique arabo-andalouse";
                entryMalouf.subtitleAR = "محراب الموسيقى الأندلسية والمتوسطية";
                entryMalouf.historicalTextFR =
                    "C'est dans ce palais que le baron Rodolphe d'Erlanger a réuni les grands maîtres du Malouf pour codifier le patrimoine musical tunisien et rédiger l'ouvrage monumental 'La Musique Arabe'.";
                entryMalouf.historicalTextAR =
                    "في هذا القصر جمع البارون ديرلانجي شيوخ المالوف لتدوين نوبات ومقامات الموسيقى التونسية والأندلسية، ومهد لمؤتمر القاهرة التاريخي 1932.";
                entryMalouf.didYouKnowFR =
                    "Le palais abrite aujourd'hui le Centre des Musiques Arabes et Méditerranéennes (CMAM) ainsi qu'une collection unique d'instruments rares (Oud, Qanun, Rebab, Nay) !";
                entryMalouf.didYouKnowAR =
                    "يحتضن القصر اليوم مركز الموسيقى العربية والمتوسطية (CMAM) وخزانة وطنية فريدة للآلات التراثية النادرة!";
            }

            if (entryTreasure == null)
            {
                entryTreasure = ScriptableObject.CreateInstance<CulturalEntryData>();
                entryTreasure.entryID = "entry_treasure_erlanger";
                entryTreasure.category = CulturalCategory.Histoire;
                entryTreasure.titleFR = "Le Trésor d'Ennejma Ezzahra";
                entryTreasure.titleAR = "كنز النجمة الزاهرة والبارون ديرلانجي";
                entryTreasure.subtitleFR = "L'Étoile de Vénus et le Manuscrit de la Musique";
                entryTreasure.subtitleAR = "نجمة الزهرة الذهبية ومخطوط الموسيقى العربية";
                entryTreasure.historicalTextFR =
                    "Le trésor secret du Baron d'Erlanger réunit les symboles éternels d'Ennejma Ezzahra : le grand médaillon d'or aux 8 branches et les partitions authentiques de la tradition musicale arabo-méditerranéenne.";
                entryTreasure.historicalTextAR =
                    "يجمع كنز البارون بين رمزية نجمة الزهرة الذهبية والمخطوطات النادرة التي خلدت تراث المالوف والموسيقى الأندلسية عبر الأجيال.";
                entryTreasure.didYouKnowFR =
                    "La bibliothèque d'Ennejma Ezzahra conserve des manuscrits musicaux inestimables sauvés de l'oubli grâce aux congrès de musique arabe de 1932 !";
                entryTreasure.didYouKnowAR =
                    "مكتبة القصر تضم ذخائر ومخطوطات موسيقية لا تقدر بثمن تم إنقاذها وحفظها للأجيال القادمة!";
            }
        }

        void SetupPlayerComponents()
        {
            var player = FindAnyObjectByType<FirstPersonController>();
            if (player != null)
            {
                if (player.GetComponent<PlayerInteractor>() == null)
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

            if (FindAnyObjectByType<QuestJournalHUD>() == null)
            {
                var qGo = new GameObject("QuestJournalHUD");
                qGo.AddComponent<QuestJournalHUD>();
            }

            if (FindAnyObjectByType<ZelligePuzzleModal>() == null)
            {
                var pzGo = new GameObject("ZelligePuzzleModal");
                var pz = pzGo.AddComponent<ZelligePuzzleModal>();
                pz.rewardKey = keyKadhal;
                pz.rewardNotebookEntry = entryZellige;
            }
        }

        void SetupFacadeDiscovery()
        {
            if (GameObject.Find("Decouverte_Facade_Palais") != null) return;

            var go = new GameObject("Decouverte_Facade_Palais");
            // Sur l'Esplanade face à la façade blanche et aux ouvertures bleues du palais
            go.transform.position = new Vector3(-16.0f, 1.4f, 78.0f);

            var col = go.AddComponent<BoxCollider>();
            col.center    = Vector3.zero;
            col.size      = new Vector3(7f, 4f, 14f);
            col.isTrigger = true;

            var entryFacade = ScriptableObject.CreateInstance<CulturalEntryData>();
            entryFacade.entryID    = "entry_premiere_decouverte_facade";
            entryFacade.category   = CulturalCategory.Architecture;
            entryFacade.titleFR    = "Une demeure née d'un rêve — La Façade";
            entryFacade.titleAR    = "قصر وُلد من حلم — الواجهة";
            entryFacade.subtitleFR = "Première découverte (1912 — 1922)";
            entryFacade.subtitleAR = "الاكتشاف الأول (1912 — 1922)";
            entryFacade.historicalTextFR =
                "Entre 1912 et 1922, le Baron Rodolphe d'Erlanger fit ériger Ennejma Ezzahra à Sidi Bou Saïd, " +
                "mêlant murs immaculés, ouvertures bleues et inspirations arabo-andalouses.";
            entryFacade.historicalTextAR =
                "بين سنتي 1912 و1922، شيّد البارون رودولف ديرلانجي قصر النجمة الزاهرة في سيدي بوسعيد، " +
                "جامعاً بين الجدران البيضاء والفتحات الزرقاء والزخارف العربية الأندلسية.";
            entryFacade.didYouKnowFR = "Observez les ouvertures bleues et les ornements de la façade : chaque détail participe à l'identité du palais.";
            entryFacade.didYouKnowAR = "تأمل الفتحات الزرقاء وزخارف الواجهة، فكل تفصيل يعكس هوية القصر.";

            var trigger = go.AddComponent<FacadeDiscoveryTrigger>();
            trigger.triggerRadius = 11.5f;
            trigger.notebookEntry = entryFacade;

            FacadeDiscoverySheetUI.Ensure();

            if (FindAnyObjectByType<FacadeProgressiveLighting>() == null)
            {
                var lightRig = new GameObject("Eclairage_Progressif_Facade");
                lightRig.AddComponent<FacadeProgressiveLighting>();
            }
        }

        void SetupSeaPanoramaDiscovery()
        {
            if (GameObject.Find("Decouverte_Panorama_Mer") != null) return;

            var go = new GameObject("Decouverte_Panorama_Mer");
            // Bordure Est de l'Esplanade devant la balustrade bleue face à la Méditerranée
            go.transform.position = new Vector3(3.5f, 1.4f, 82.0f);

            var col = go.AddComponent<BoxCollider>();
            col.center    = Vector3.zero;
            col.size      = new Vector3(6.5f, 4.0f, 12.0f);
            col.isTrigger = true;

            var entrySea = ScriptableObject.CreateInstance<CulturalEntryData>();
            entrySea.entryID    = "entry_deuxieme_decouverte_mer";
            entrySea.category   = CulturalCategory.Histoire;
            entrySea.titleFR    = "Là où le regard rencontre la mer";
            entrySea.titleAR    = "حيث يلتقي البصر بالبحر";
            entrySea.subtitleFR = "Sidi Bou Saïd, entre terre et Méditerranée";
            entrySea.subtitleAR = "سيدي بوسعيد بين الأرض والبحر الأبيض المتوسط";
            entrySea.historicalTextFR =
                "Installé à Sidi Bou Saïd dès 1911, Rodolphe d'Erlanger érigea Ennejma Ezzahra entre 1912 et 1922, " +
                "en harmonie avec les maisons blanches et bleues, les jardins en contrebas et l'immensité de la Méditerranée.";
            entrySea.historicalTextAR =
                "استقر رودولف ديرلانجي في سيدي بوسعيد سنة 1911 وشيّد قصر النجمة الزاهرة بين 1912 و1922 " +
                "في انسجام تام مع القرية البيضاء والزرقاء والبحر الأبيض المتوسط.";
            entrySea.didYouKnowFR = "Le Baron d'Erlanger s'intéressa également à la préservation de l'architecture traditionnelle de Sidi Bou Saïd.";
            entrySea.didYouKnowAR = "اهتم البارون ديرلانجي أيضاً بالحفاظ على الطابع المعماري التقليدي لقرية سيدي بوسعيد.";

            var trigger = go.AddComponent<SeaPanoramaDiscoveryTrigger>();
            trigger.notebookEntry = entrySea;

            SeaPanoramaSheetUI.Ensure();
        }

        void SetupBaronEaselDiscovery()
        {
            if (GameObject.Find("Chevalet_Baron_Jardin") != null) return;

            var go = new GameObject("Chevalet_Baron_Jardin");
            // Dans le jardin du palais, dégagé de la façade et du belvédère panoramique
            go.transform.position = new Vector3(-43.5f, 0.0f, 54.0f);
            go.transform.rotation = Quaternion.Euler(0f, 35f, 0f);

            var col = go.AddComponent<BoxCollider>();
            col.center    = new Vector3(0f, 1.1f, -0.05f);
            col.size      = new Vector3(1.1f, 2.0f, 0.9f);
            col.isTrigger = false;

            var entryArt = ScriptableObject.CreateInstance<CulturalEntryData>();
            entryArt.entryID    = "entry_troisieme_decouverte_peinture";
            entryArt.category   = CulturalCategory.Histoire;
            entryArt.titleFR    = "À travers les yeux du Baron";
            entryArt.titleAR    = "بعيني البارون الفنان";
            entryArt.subtitleFR = "Rodolphe d'Erlanger, peintre de Sidi Bou Saïd";
            entryArt.subtitleAR = "رودولف ديرلانجي رسّام سيدي بوسعيد";
            entryArt.historicalTextFR =
                "Derrière l'homme qui fit naître Ennejma Ezzahra se cachait également un artiste passionné par la peinture. " +
                "À travers ses œuvres consacrées à Sidi Bou Saïd et aux paysages tunisiens, le Baron nous invite à observer et préserver la beauté de ce lieu.";
            entryArt.historicalTextAR =
                "وراء الرجل الذي شيّد النجمة الزاهرة كان هناك فنان شغوف بالرسم، التقط بلوحاته ضوء سيدي بوسعيد ومناظر تونس الساحرة.";
            entryArt.didYouKnowFR = "Œuvre présentée : « Le Phare et le cimetière marin de Sidi Bou Saïd » par Rodolphe d'Erlanger.";
            entryArt.didYouKnowAR = "لوحة « منارة سيدي بوسعيد » بريشة البارون رودولف ديرلانجي.";

            var easel = go.AddComponent<BaronEaselDiscovery>();
            easel.notebookEntry = entryArt;

            BaronArtSheetUI.Ensure();
        }

        void SetupAncientBook()
        {
            // ═══════════════════════════════════════════════════════════════════
            // LIVRE ANCIEN — Découverte narrative immersive en 3D
            // Placé bien en vue dans la Skifa (x = 0f, y = 0.96f, z = 6.2f)
            // sur un socle en bois noble, incliné vers le visiteur arrivant.
            // ═══════════════════════════════════════════════════════════════════
            var bookGo = GameObject.Find("Livre_Ancien_Ennejma");
            if (bookGo != null) return;

            bookGo = new GameObject("Livre_Ancien_Ennejma");
            bookGo.transform.position = new Vector3(0f, 0.96f, 6.2f);
            bookGo.transform.rotation = Quaternion.Euler(-18f, 0f, 0f);

            // BoxCollider généreux pour la visée PlayerInteractor
            var col = bookGo.AddComponent<BoxCollider>();
            col.center = new Vector3(0.06f, 0.02f, 0f);
            col.size   = new Vector3(
                AncientBookMeshBuilder.WingWidth * 1.6f,
                0.28f,
                AncientBookMeshBuilder.BookLength + 0.14f);
            col.isTrigger = false;

            // Contrôleur principal du livre (élévation devant la caméra, ouverture en 2 ailes, FX dorés)
            var bookCtrl = bookGo.AddComponent<AncientBookController>();
            bookCtrl.unlockNotebookEntry = entryVenus;

            // Balise interactive
            var beacon = bookGo.AddComponent<InteractiveBeacon>();
            beacon.labelFR = "Livre Ancien du Palais";
            beacon.labelAR = "الكتاب القديم للقصر";
            beacon.activeAtQuestStep = 0;
            beacon.verticalOffset    = 0.55f;

            // Lutrin / Socle en bois noble sous le livre
            var stand = new GameObject("Socle_Livre_Ancien");
            stand.transform.position = new Vector3(0.09f, 0.48f, 6.2f);
            var urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            var baseBox = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseBox.name = "Socle_Base";
            baseBox.transform.SetParent(stand.transform, false);
            baseBox.transform.localPosition = new Vector3(0f, -0.45f, 0f);
            baseBox.transform.localScale    = new Vector3(0.42f, 0.06f, 0.36f);
            var woodMat = new Material(urpLit) { color = new Color(0.18f, 0.10f, 0.05f) };
            SetMatProps(woodMat, 0.25f, 0.0f);
            baseBox.GetComponent<MeshRenderer>().material = woodMat;
            Object.Destroy(baseBox.GetComponent<BoxCollider>());

            var pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pillar.name = "Socle_Colonne";
            pillar.transform.SetParent(stand.transform, false);
            pillar.transform.localPosition = new Vector3(0f, -0.02f, 0f);
            pillar.transform.localScale    = new Vector3(0.09f, 0.44f, 0.09f);
            pillar.GetComponent<MeshRenderer>().material = woodMat;
            Object.Destroy(pillar.GetComponent<CapsuleCollider>());

            var topPlate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            topPlate.name = "Socle_Plateau";
            topPlate.transform.SetParent(stand.transform, false);
            topPlate.transform.localPosition = new Vector3(0f, 0.44f, 0f);
            topPlate.transform.localEulerAngles = new Vector3(-18f, 0f, 0f);
            topPlate.transform.localScale    = new Vector3(0.44f, 0.028f, 0.38f);
            topPlate.GetComponent<MeshRenderer>().material = woodMat;
            Object.Destroy(topPlate.GetComponent<BoxCollider>());
        }

        void SetupSkifaParchment()        {
            var skifaParchmentGo = GameObject.Find("Pupitre_Parchemin_Skifa");
            if (skifaParchmentGo != null && skifaParchmentGo.GetComponent<FirstPersonLetterInspector>() == null)
            {
                Destroy(skifaParchmentGo);
                skifaParchmentGo = null;
            }

            if (skifaParchmentGo == null)
            {
                // ===== ROOT : conteneur invisible avec grand collider d'interaction =====
                skifaParchmentGo = new GameObject("Pupitre_Parchemin_Skifa");
                skifaParchmentGo.transform.position = new Vector3(0f, 0.7f, 10.5f);

                // Grand BoxCollider englobant tout le pupitre pour la détection d'interaction
                var rootCol = skifaParchmentGo.AddComponent<BoxCollider>();
                rootCol.center = new Vector3(0f, 0.15f, 0f);
                rootCol.size = new Vector3(0.9f, 1.3f, 0.8f);
                rootCol.isTrigger = false;

                // Shader URP Lit pour tous les matériaux runtime
                Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
                if (urpLit == null) urpLit = Shader.Find("Standard");

                // ===== A. LUTRIN EN BOIS NOBLE (Dark Walnut & Cedar) =====

                // --- A1. Pieds / Base du lutrin ---
                var baseLeg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                baseLeg.name = "Lutrin_Base";
                baseLeg.transform.SetParent(skifaParchmentGo.transform, false);
                baseLeg.transform.localPosition = new Vector3(0f, -0.25f, 0f);
                baseLeg.transform.localScale = new Vector3(0.48f, 0.06f, 0.38f);
                var baseMat = new Material(urpLit);
                baseMat.color = new Color(0.18f, 0.11f, 0.06f); // noyer foncé
                SetMatProps(baseMat, 0.25f, 0.0f);
                baseLeg.GetComponent<MeshRenderer>().material = baseMat;
                Object.Destroy(baseLeg.GetComponent<BoxCollider>());

                // --- A2. Colonne centrale sculptée ---
                var column = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                column.name = "Lutrin_Colonne";
                column.transform.SetParent(skifaParchmentGo.transform, false);
                column.transform.localPosition = new Vector3(0f, 0.02f, 0f);
                column.transform.localScale = new Vector3(0.10f, 0.26f, 0.10f);
                var colMat = new Material(urpLit);
                colMat.color = new Color(0.22f, 0.14f, 0.08f); // cèdre
                SetMatProps(colMat, 0.20f, 0.0f);
                column.GetComponent<MeshRenderer>().material = colMat;
                Object.Destroy(column.GetComponent<CapsuleCollider>());

                // --- A3. PIVOT INCLINÉ (échelle uniforme 1, 1, 1 pour préserver les proportions exactes) ---
                var tiltPivot = new GameObject("Lutrin_Pupitre_Incline");
                tiltPivot.transform.SetParent(skifaParchmentGo.transform, false);
                tiltPivot.transform.localPosition = new Vector3(0f, 0.28f, 0f);
                // Inclinaison de 22° vers le joueur arrivant de face (z < 10.5)
                tiltPivot.transform.localEulerAngles = new Vector3(-22f, 0f, 0f);
                tiltPivot.transform.localScale = Vector3.one;

                // --- A4. Plateau de lecture en bois ---
                var surface = GameObject.CreatePrimitive(PrimitiveType.Cube);
                surface.name = "Lutrin_Surface";
                surface.transform.SetParent(tiltPivot.transform, false);
                surface.transform.localPosition = Vector3.zero;
                surface.transform.localScale = new Vector3(0.56f, 0.028f, 0.44f);
                var surfMat = new Material(urpLit);
                surfMat.color = new Color(0.20f, 0.12f, 0.07f);
                SetMatProps(surfMat, 0.22f, 0.0f);
                surface.GetComponent<MeshRenderer>().material = surfMat;
                var surfCol = surface.GetComponent<BoxCollider>();
                if (surfCol != null) surfCol.isTrigger = true;

                // --- A5. Rebord bas retenant le parchemin ---
                var lip = GameObject.CreatePrimitive(PrimitiveType.Cube);
                lip.name = "Lutrin_Rebord";
                lip.transform.SetParent(tiltPivot.transform, false);
                lip.transform.localPosition = new Vector3(0f, 0.022f, -0.21f);
                lip.transform.localScale = new Vector3(0.52f, 0.035f, 0.024f);
                var lipMat = new Material(urpLit);
                lipMat.color = new Color(0.26f, 0.17f, 0.10f);
                SetMatProps(lipMat, 0.18f, 0.0f);
                lip.GetComponent<MeshRenderer>().material = lipMat;
                Object.Destroy(lip.GetComponent<BoxCollider>());

                // --- A6. Moulures décoratives latérales ---
                for (int side = -1; side <= 1; side += 2)
                {
                    var trim = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    trim.name = side < 0 ? "Lutrin_Moulure_G" : "Lutrin_Moulure_D";
                    trim.transform.SetParent(tiltPivot.transform, false);
                    trim.transform.localPosition = new Vector3(side * 0.27f, 0.016f, 0f);
                    trim.transform.localScale = new Vector3(0.024f, 0.026f, 0.44f);
                    var trimMat = new Material(urpLit);
                    trimMat.color = new Color(0.16f, 0.10f, 0.05f);
                    SetMatProps(trimMat, 0.30f, 0.0f);
                    trim.GetComponent<MeshRenderer>().material = trimMat;
                    Object.Destroy(trim.GetComponent<BoxCollider>());
                }

                // ===== B. PARCHEMIN PHYSIQUE (Mesh 3D courbé avec texture historique) =====
                var parchment = new GameObject("Parchemin_Lettre");
                parchment.transform.SetParent(tiltPivot.transform, false);
                parchment.transform.localPosition = new Vector3(0f, 0.022f, 0.01f);
                parchment.transform.localEulerAngles = Vector3.zero;

                var mf = parchment.AddComponent<MeshFilter>();
                mf.sharedMesh = ParchmentMeshBuilder.CreateCurvedParchmentMesh(0.33f, 0.467f, 0.0018f);

                var mr = parchment.AddComponent<MeshRenderer>();
                var letterTex = Resources.Load<Texture2D>("Textures/Letter_Intro_19thCentury");
                mr.material = ParchmentMeshBuilder.CreateParchmentMaterial(letterTex);

                var parchCol = parchment.AddComponent<BoxCollider>();
                parchCol.isTrigger = true;

                // ===== C. SCEAU DE CIRE 3D (relief physique bordeaux & étoile à 8 branches) =====
                var seal = new GameObject("Sceau_Cire_3D");
                seal.transform.SetParent(parchment.transform, false);
                seal.transform.localPosition = new Vector3(0.086f, -0.158f, 0.002f);
                seal.transform.localEulerAngles = Vector3.zero;

                var sealMf = seal.AddComponent<MeshFilter>();
                sealMf.sharedMesh = ParchmentMeshBuilder.CreateWaxSealMesh(0.022f, 0.0035f);

                var sealMr = seal.AddComponent<MeshRenderer>();
                sealMr.material = ParchmentMeshBuilder.CreateWaxSealMaterial();

                // ===== D. COMPOSANT D'INSPECTION IMMERSIVE 3D À LA PREMIÈRE PERSONNE =====
                var letterInspector = skifaParchmentGo.AddComponent<FirstPersonLetterInspector>();
                letterInspector.deskParchment = parchment;
                letterInspector.unlockNotebookEntry = entryVenus;
                letterInspector.promptText = "[E] Prendre et lire la lettre (أخذ وقراءة الرسالة)";

                var beacon = skifaParchmentGo.AddComponent<InteractiveBeacon>();
                beacon.labelFR = "Lettre Mystérieuse";
                beacon.labelAR = "الرسالة الغامضة";
                beacon.activeAtQuestStep = 0;
            }
        }

        /// <summary>Configure smoothness et metallic sur un matériau URP/Standard.</summary>
        static void SetMatProps(Material m, float smoothness, float metallic)
        {
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smoothness);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
        }

        void SetupGardenMachmoum()
        {
            var machmoumGo = GameObject.Find("Machmoum_Jasmin");
            if (machmoumGo == null)
            {
                machmoumGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                machmoumGo.name = "Machmoum_Jasmin";
                machmoumGo.transform.position = new Vector3(-3.2f, 0.45f, 22f);
                machmoumGo.transform.localScale = Vector3.one * 0.28f;

                var rend = machmoumGo.GetComponent<MeshRenderer>();
                if (rend != null) rend.material.color = new Color(0.98f, 0.98f, 0.92f);

                var col = machmoumGo.GetComponent<SphereCollider>();
                if (col != null) col.isTrigger = false; // Solide pour visée PlayerInteractor

                var collectable = machmoumGo.AddComponent<CollectableItem>();
                collectable.itemData = machmoumJasmin;
                collectable.onCollected = () =>
                {
                    QuestJournalHUD.Instance?.CompleteCurrentStep();
                };

                var beacon = machmoumGo.AddComponent<InteractiveBeacon>();
                beacon.labelFR = "1ère Relique : Jasmin";
                beacon.labelAR = "مشموم الياسمين";
                beacon.activeAtQuestStep = 99; // Désactivé — vestige de l'ancien scénario
            }
        }

        void SetupEaselInspection()
        {
            var viewPoint = GameObject.Find("Observation_Golfe");
            if (viewPoint == null)
            {
                viewPoint = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                viewPoint.name = "Observation_Golfe";
                viewPoint.transform.position = new Vector3(4f, 0.85f, 76f);
                viewPoint.transform.localScale = new Vector3(0.5f, 0.45f, 0.5f);

                var rend = viewPoint.GetComponent<MeshRenderer>();
                if (rend != null) rend.material.color = new Color(0.92f, 0.88f, 0.80f); // Marbre

                var col = viewPoint.GetComponent<Collider>();
                if (col != null) col.isTrigger = false;

                var insp = viewPoint.AddComponent<InspectableObject>();
                insp.promptText = "[E] Examiner le Belvédère du Baron & L'Amulette (شرفة البارون والتعويذة)";
                insp.poeticTitle = "Là où le regard du Baron rencontrait la Méditerranée...";
                insp.poeticSubtitle = "Au loin, le vieux port se dessine au bord des eaux. Ici, entre la blancheur du village et l'immensité de la mer, on comprend mieux le charme qui a conduit Rodolphe d'Erlanger à faire de Sidi Bou Saïd le lieu de son rêve. Prenez un instant... et contemplez ce paysage.";
                insp.titleFR = "Le Belvédère du Baron Rodolphe d'Erlanger";
                insp.titleAR = "شرفة البارون ديرلانجي المطلة على الخليج";
                insp.observationFR =
                    "Face à vous s'étend le golfe de Tunis et la silhouette majestueuse du Jebel Bou Kornine.\n" +
                    "Sur la margelle de marbre repose la Khomsa d'argent du Baron d'Erlanger.\n" +
                    "Une inscription gravée indique : 'Descends au Jardin Persan... La clé du coffre dort dans la vasque octogonale'.";
                insp.observationAR =
                    "يمتد أمامك خليج تونس الساحر وتلوح في الأفق قمة جبل بوقرنين الشامخ.\n" +
                    "على الحافة الرخامية تجد خمسة الفضة التونسية المنقوشة.\n" +
                    "نقش إلى جانبها: 'انزل إلى الحديقة الفارسية... مفتاح الكنز يرقد في الفسقية الثمانية'.";
                insp.unlockNotebookEntry = entryVenus;

                insp.onInspectionOpened = () =>
                {
                    if (amuletVenus != null) InventoryManager.Ensure().AddItem(amuletVenus);
                    QuestJournalHUD.Instance?.SetStep(3); // Passe à la vasque !
                };

                var beacon = viewPoint.AddComponent<InteractiveBeacon>();
                beacon.labelFR = "2ème Relique : Belvédère";
                beacon.labelAR = "شرفة البارون";
                beacon.activeAtQuestStep = 2;
            }
        }

        void SetupFountainPuzzle()
        {
            // Trouver la vraie vasque octogonale du Jardin Persan
            var fountainGo = GameObject.Find("Vasque_Persane");
            if (fountainGo == null) fountainGo = GameObject.Find("Fontaine");
            if (fountainGo == null) fountainGo = GameObject.Find("Vasque");
            if (fountainGo == null)
            {
                fountainGo = new GameObject("Vasque_Persane");
                fountainGo.transform.position = new Vector3(-49f, 0.4f, 51.5f);
            }

            // Collider généreux et accessible pour la détection
            var col = fountainGo.GetComponent<SphereCollider>();
            if (col == null) col = fountainGo.AddComponent<SphereCollider>();
            col.radius = 3.5f;
            col.center = Vector3.zero;

            var insp = fountainGo.GetComponent<InspectableObject>();
            if (insp == null) insp = fountainGo.AddComponent<InspectableObject>();
            insp.promptText = "[E] Énigme de la Vasque & Clé de Kadhal (حل لغز الفسقية ومفتاح الكذال)";
            insp.titleFR = "La Vasque de Marbre & L'Étoile de Vénus";
            insp.titleAR = "فسقية المرمر ولغز كوكب الزهرة";
            insp.launchesZelligePuzzle = true; // Ouvre l'énigme interactive du Zellige

            var beacon = fountainGo.GetComponent<InteractiveBeacon>();
            if (beacon == null) beacon = fountainGo.AddComponent<InteractiveBeacon>();
            beacon.labelFR = "3ème Relique : Vasque & Clé";
            beacon.labelAR = "فسقية المرمر";
            beacon.activeAtQuestStep = 3;
        }

        void SetupTreasureChest()
        {
            // Placer le Coffre aux Trésors secret dans le Jardin Persan près du kiosque aux faïences
            var chestGo = GameObject.Find("Coffre_Tresor_Erlanger");
            if (chestGo == null)
            {
                chestGo = new GameObject("Coffre_Tresor_Erlanger");
                chestGo.transform.position = new Vector3(-54.5f, 0.15f, 54.5f);

                // 1. Corps du coffre en cèdre sculpté
                var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
                body.name = "Corps_Coffre";
                body.transform.SetParent(chestGo.transform, false);
                body.transform.localPosition = new Vector3(0f, 0.22f, 0f);
                body.transform.localScale = new Vector3(0.85f, 0.44f, 0.55f);

                var rendBody = body.GetComponent<MeshRenderer>();
                if (rendBody != null) rendBody.material.color = new Color(0.24f, 0.14f, 0.08f); // Bois de cèdre foncé

                // 2. Couvercle du coffre
                var lid = GameObject.CreatePrimitive(PrimitiveType.Cube);
                lid.name = "Couvercle_Coffre";
                lid.transform.SetParent(chestGo.transform, false);
                lid.transform.localPosition = new Vector3(0f, 0.45f, 0.24f); // Charnière arrière
                lid.transform.localScale = new Vector3(0.88f, 0.10f, 0.58f);

                var rendLid = lid.GetComponent<MeshRenderer>();
                if (rendLid != null) rendLid.material.color = new Color(0.32f, 0.18f, 0.10f);

                // 3. Pentures et serrure dorées
                var lockPiece = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                lockPiece.name = "Serrure_Doree";
                lockPiece.transform.SetParent(chestGo.transform, false);
                lockPiece.transform.localPosition = new Vector3(0f, 0.32f, -0.28f);
                lockPiece.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                lockPiece.transform.localScale = new Vector3(0.12f, 0.02f, 0.12f);

                var rendLock = lockPiece.GetComponent<MeshRenderer>();
                if (rendLock != null) rendLock.material.color = AndalusianTheme.OrAndalou;

                // 4. Objet Trésor caché à l'intérieur
                var treasureVisual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                treasureVisual.name = "Tresor_Interieur";
                treasureVisual.transform.SetParent(chestGo.transform, false);
                treasureVisual.transform.localPosition = new Vector3(0f, 0.35f, 0f);
                treasureVisual.transform.localScale = Vector3.one * 0.22f;

                var rendTreasure = treasureVisual.GetComponent<MeshRenderer>();
                if (rendTreasure != null) rendTreasure.material.color = new Color(1f, 0.85f, 0.25f);

                // 5. Source de lumière scintillante du trésor
                var lightGo = new GameObject("Lumiere_Tresor");
                lightGo.transform.SetParent(chestGo.transform, false);
                lightGo.transform.localPosition = new Vector3(0f, 0.55f, 0f);
                var tLight = lightGo.AddComponent<Light>();
                tLight.type = LightType.Point;
                tLight.range = 3.5f;
                tLight.intensity = 2.2f;
                tLight.color = new Color(1f, 0.88f, 0.45f);

                // 6. Collider global pour le coffre
                var col = chestGo.AddComponent<BoxCollider>();
                col.center = new Vector3(0f, 0.3f, 0f);
                col.size = new Vector3(1.2f, 0.8f, 1.0f);

                // 7. Composant TreasureChest
                var tc = chestGo.AddComponent<TreasureChest>();
                tc.requiredKey = keyKadhal;
                tc.treasureItem = treasureMedallion;
                tc.treasureNotebookEntry = entryTreasure;
                tc.lidTransform = lid.transform;
                tc.treasureLight = tLight;
                tc.openedTreasureVisual = treasureVisual;

                // 8. Balise d'orientation dorée
                var beacon = chestGo.AddComponent<InteractiveBeacon>();
                beacon.labelFR = "Coffre aux Trésors d'Erlanger";
                beacon.labelAR = "صندوق الكنز الأثري";
                beacon.activeAtQuestStep = 4;
            }
        }

        void SetupBlueStonesDiscovery()
        {
            if (GameObject.Find("Decouverte_04_Pierres_Bleues") != null) return;

            var go = new GameObject("Decouverte_04_Pierres_Bleues");
            go.transform.position = new Vector3(-26.5f, 0f, 63.0f);
            go.transform.eulerAngles = new Vector3(0f, 25f, 0f);
            go.AddComponent<BlueStonesDiscovery>();
        }

        void SetupGardenScentsDiscovery()
        {
            if (GameObject.Find("Decouverte_05_Parfums_Jardin") != null) return;

            var go = new GameObject("Decouverte_05_Parfums_Jardin");
            go.transform.position = new Vector3(-46.5f, 0f, 44.5f);
            go.transform.eulerAngles = new Vector3(0f, 35f, 0f);
            go.AddComponent<GardenScentsDiscovery>();
        }

        void SetupFinalChallengeAndCoffret()
        {
            FinalKeyCoffret coffret = null;
            if (GameObject.Find("Coffret_Cle_Palais") == null)
            {
                var coffretGo = new GameObject("Coffret_Cle_Palais");
                coffretGo.transform.position = new Vector3(-34.8f, 0f, 75.6f);
                coffretGo.transform.eulerAngles = new Vector3(0f, 180f, 0f);
                coffret = coffretGo.AddComponent<FinalKeyCoffret>();
                coffret.keyItem = keyKadhal;
                coffret.notebookEntry = entryKadhal;
            }
            else
            {
                coffret = GameObject.Find("Coffret_Cle_Palais").GetComponent<FinalKeyCoffret>();
            }

            if (GameObject.Find("Stele_Cinq_Memoires_Baron") == null)
            {
                var pedGo = new GameObject("Stele_Cinq_Memoires_Baron");
                pedGo.transform.position = new Vector3(-33.5f, 0f, 75.0f);
                pedGo.transform.eulerAngles = new Vector3(0f, 180f, 0f);
                var ped = pedGo.AddComponent<FinalChallengePedestal>();
                ped.linkedCoffret = coffret;
            }
        }

        void SetupLockedEntrance()
        {
            var doorGo = GameObject.Find("Porte_Bois");
            if (doorGo == null) doorGo = GameObject.Find("Arc_Porte");
            if (doorGo == null) doorGo = GameObject.Find("Galerie_Fond");
            if (doorGo != null && doorGo.GetComponent<LockedDoor>() == null)
            {
                var locked = doorGo.AddComponent<LockedDoor>();
                locked.doorID = "porte_principale_ennejma";
                locked.requiredKey = keyKadhal;
                locked.unlockNotebookEntry = entryKadhal;
                locked.lockedHintFR = "Cette porte garde encore ses secrets. Il vous manque peut-être quelque chose pour en franchir le seuil.";
                locked.lockedHintAR = "لا يزال هذا الباب يحفظ أسراره. لعلّك تفتقد شيئاً لعبور عتبته.";
                locked.openRotationEuler = new Vector3(0f, -85f, 0f);

                var beacon = doorGo.AddComponent<InteractiveBeacon>();
                beacon.labelFR = "Porte du Palais (Entrée)";
                beacon.labelAR = "باب القصر";
                beacon.activeAtQuestStep = 5;
            }
        }
    }
}