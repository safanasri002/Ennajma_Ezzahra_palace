# Architecture intérieure du Palais Ennejma Ezzahra (Analyse de `Tunisia_frames`)

Ce document synthétise l’analyse détaillée des images extraites de la visite vidéo (`Tunisia_frames/Tunisia_frames`, `frame_050` à `frame_1141`). Il sert de **référence architecturale et topologique** pour poursuivre la construction de l’**Étage 2** dans Unity (`Assets/Editor/PropsEtage2.cs` et `Assets/Editor/Scenes/Scene03_EtageBuilder.cs`).

> **Convention d’orientation utilisée dans ce document :**
> Pour rester cohérent avec `Scene02_HallBuilder.cs` et `PropsEtage2.cs` :
> - **Axe Ouest (`-X`)** : extrémité du *Bit Gaâd* (RDC) et de la *Loge des Moucharabiehs `Ecran_G`* (Étage 2).
> - **Axe Est (`+X`)** : extrémité opposée de la grande nef ouvrant vers le *Grand Patio couvert*.
> - **Axes Nord (`+Z`) / Sud (`-Z`)** : côtés latéraux de la nef (bas-côtés, escaliers, chambres et galeries).
> - *(Note : « Étage 2 » correspond ici au niveau supérieur du palais dans la nomenclature du projet Unity, soit le 1er étage au-dessus du rez-de-chaussée.)*

---

## 1. Principe architectural global : les deux pôles en axe

L’intérieur du palais s’organise autour de **deux grands volumes centraux à double hauteur** alignés sur un même axe longitudinal (**Ouest ↔ Est**), reliés entre eux aux deux niveaux :

1. **Le Pôle Ouest — La Grande Nef du Hall d’entrée (`Z1`)** :
   - Espace longitudinal à deux niveaux, très ornementé (marbre rose, onyx, stuc ciselé, bois doré et cèdre rouge).
   - Bordé au RDC par deux bas-côtés et à l’étage par une coursive sur 4 côtés (**Galerie Haute `Z1`**).
   - Fermé à l’Ouest par le *Bit Gaâd* (RDC) et sa *Loge des Moucharabiehs* en surplomb (Étage 2).
2. **Le Pôle Est — Le Grand Patio couvert (Cour des concerts)** :
   - Cour carrée à double hauteur, coiffée d’une **grande verrière zénithale** (`frame_700`).
   - Ceinturée au RDC par des arcades blanches sur colonnes de marbre cannelées, et à l’étage par une **Galerie Bleue** périphérique sur 4 côtés (`frame_695`, `frame_1090`).
   - Ce patio sert de **carrefour de distribution** vers l’ensemble des ailes de réception et du musée (Musée des instruments, Grand Salon Doré, Chambre Rouge, aile Hammam).

### Schéma topologique de la visite (Étage 2)

```text
                        [ Atelier de peinture du Baron ]
                         (paroi vitrée, chevalets, fr.530-556)
                                       ▲
                                       │ (couloir Z3, fr.515-522)
   ┌───────────────────┬───────────────┴───────────────┬──────────────────────┐
   │                   │       GRANDE GALERIE Z1       │  Petite Chambre      │
   │  Couloir Z3       │   (coursive 4 côtés autour    │  Bleue n°10 (fr.420) │
   │  contourne    ◄───┼───[ Loge Moucharabiehs ]      │  + SDB baignoire     │
   │  la loge          │     Ecran_G (Ouest, fr.435)   │    blanche (fr.450)  │
   │                   │                               │  + Suite alcôve      │
   │                   ├───────────────────────────────┤    dorée (fr.480)    │
   │                   │  Escalier ↑       ↑ Escalier  │                      │
   └───────────────────┴──────────────┬─┬──────────────┴──────────────────────┘
                                      │ │  ◄── Arc doré à lambrequins
                                      ▼ ▼      + Passage plafond bleu (fr.585, 1085)
                      ┌───────────────┴─┴───────────────┐
 [ Hammam / Bain      │   GALERIE BLEUE DU PATIO (×4)   │     [ Couloir expo ]
   sous coupole       │   (3×3 travées + coins,         │ ──► [ Musée des      ]
   + Petit salon ] ───┤    verrière zénithale fr.700)   │     [ Instruments    ]
   (fr.619-685)       └───────────────┬─┬───────────────┘     (fr.735-960)
                                      │ │
                    ┌─────────────────┘ └─────────────────┐
                    ▼                                     ▼
           [ Chambre Rouge ]                    [ Galerie blanche &
             (alcôve rouge,                       Grand Salon Doré ]
              volets bleus,                       (triple arcade dorée,
              fr.1070)                            alcôve orange, fr.980-1035)
```

---

## 2. Analyse détaillée du Rez-de-Chaussée (`frame_050` – `frame_375`)

Bien que le chantier en cours porte sur l’étage 2, le RDC conditionne directement la structure des trémies, des doubles hauteurs, des vues plongeantes et des escaliers :

### 2.1. La Grande Nef du Hall d’entrée (`frame_050`, `frame_070`, `frame_225`)
- **Sol** : dallage en losanges/damier de marbre rose et blanc, traversé dans l’axe central par une **rigole d’eau rectiligne** bordée de marbre rose qui alimente une **vasque circulaire basse** sur socle carré, entourée de potelets à cordons rouges (`frame_070`, `frame_225`).
- **Colonnes et arcades** : arcades outrepassées en stuc finement ciselé portées par des **colonnes jumelées en marbre rose veiné** à chapiteaux sculptés blancs (`frame_050`).
- **Bas-côtés (Nord et Sud)** :
  - Soubassements (lambris) en **onyx rouge/brun** soulignés en haut par une frise de **marbre vert sombre** (`frame_050`, `frame_225`).
  - Niche cintrée en **marbre noir veiné** encadrée de panneaux de marbre clair (`frame_050`).
  - Divans bas à coussins rouges/crème placés devant les panneaux d’onyx (`frame_050`, `frame_225`).
  - Latéralement côté droit (`frame_050`, `frame_140`, `frame_170`) : ouverture vers un espace de réception/musique avec sol hexagonal, banquettes et **piano à queue** (`frame_170`).
- **Extrémité Ouest — Bit Gaâd (`frame_070`, `frame_090`, `frame_120`, `frame_200`)** :
  - Porte ouverte sur une antichambre puis sur le salon **Bit Gaâd** (`frame_120`) marqué par deux colonnes blanches élancées, une grande ouverture cintrée ornée d’une **lunette en vitrail polychrome**, une table basse octogonale, des banquettes périphériques et une grande baie lumineuse.
  - À noter aussi dans le secteur du RDC (`frame_200`) : voûte/plafond entièrement sculpté en stuc géométrique et grande baie cintrée à claustra de stuc ciselé.
- **Les deux escaliers symétriques (`frame_225`, `frame_370`, `frame_375`)** :
  - Situés dans chacun des deux bas-côtés (côté Nord et côté Sud), ils montent **parallèlement à la nef**, en direction de l’extrémité Est (côté Patio).
  - Garde-corps pleins en **marbre rose** à panneaux moulurés, marches en marbre rose, murs revêtus d’onyx rouge/marbre veiné avec frise supérieure verte (`frame_225`, `frame_375`).
- **Extrémité Est — Jonction avec le Patio (`frame_225`)** :
  - Grand arc outrepassé en stuc surmonté d’un tympan doré ajouré (`frame_678`), garni de **grands rideaux de velours rouge** ouverts (`frame_225`, `frame_370`).
  - **Point majeur observé** : derrière ces rideaux rouges, on passe **directement** dans le **Grand Patio couvert** (et non dans un vestibule d’entrée aveugle).

### 2.2. Le Grand Patio couvert au RDC (`frame_245`, `frame_255`, `frame_290`, `frame_305`, `frame_320`, `frame_330`, `frame_350`)
- **Rigole prolongée** : la rigole d’eau axiale traverse le passage sous les rideaux rouges et se prolonge dans le sol de marbre blanc du patio (`frame_245`) jusqu’à la **vasque octogonale lobée centrale** (`frame_350`, `frame_710`), posée sur un motif géométrique en marbre noir incrusté (étoiles/entrelacs, `frame_710`).
- **Colonnade et galerie périphérique** :
  - 3 grandes travées par côté + retours d’angle (`frame_255`, `frame_350`, `frame_1090`), formées d’arcs plein cintre à voussoirs bicolores (pierre claire / brique rosée) portés par des colonnes cannelées blanches.
  - Le **plafond** sous la galerie périphérique du RDC est peint en **bleu profond** (`frame_245`, `frame_350`), éclairé par des lustres-disques suspendus.
  - Des radiateurs/coffres en moucharabieh blanc et des vasques décoratives sur piédestaux occupent les angles (`frame_245`, `frame_290`).
- **Salons annexes autour du patio au RDC (`frame_305`, `frame_320`, `frame_330`)** :
  - Portes en bois mouluré dans des encadrements de pierre grise (`frame_245`, `frame_290`, `frame_350`).
  - Salon à banquette basse rouge et tapis muraux (`frame_320`) ouvrant sur une grande salle à **plafond en bois doré à solives/caissons** (`frame_305`) et porte pliante à **tympan en bois ajouré géométrique** (`frame_330`) menant vers une salle à vitrines/bibliothèque.

---

## 3. Analyse détaillée de l’Étage 2 (`frame_375` – `frame_1141`)

### 3.1. Escaliers d’honneur et Grande Galerie Haute `Z1` (`frame_375` – `frame_410`, `575` – `615`, `676` – `682`, `1141`)

- **Débouché de l’escalier (`frame_375`, `385`, `605`, `676`, `682`)** :
  - En montant (`frame_375`), on arrive dans la coursive de `Z1` près de l’angle Est (côté Patio).
  - La trémie d’escalier est bordée d’un **muret-garde-corps plein en marbre rose** à filet supérieur sombre (`frame_385`, `676`, `682`).
  - Dans le mur d’angle près de cette arrivée se trouve une **fenêtre cintrée à volets bleus** (`frame_676`, `682`).
- **Structure de la galerie `Z1` (`frame_395`, `400`, `585`, `590`, `600`, `1141`)** :
  - **Sol** : carreaux **hexagonaux** en marbre clair/beige/gris (`frame_410`, `615`, `676`).
  - **Vide central** : ceinturé sur 4 côtés par une **balustrade continue en bois tourné brun** (lisse basse, balustres bas, lisse médiane avec panneaux de treillis sculpté au milieu des travées, balustres hauts, main courante, `frame_395`, `600`, `605`).
  - **Arcades hautes** :
    - Sur les deux longs côtés (Nord et Sud) : **6 arcs outrepassés** en stuc ciselé par côté (`frame_585`, `590`), reposant sur des **colonnettes jumelées de marbre blanc**.
    - Aux extrémités (Est et Ouest) : **3 arcs** plus larges au-dessus des passages (`frame_590`, `600`).
  - **Plafonds (`frame_400`, `590`)** :
    - Au-dessus de la nef centrale : **plafond à caissons en bois doré et sombre**, divisé par de grandes poutres/arcs transversaux dorés finement sculptés.
    - Au-dessus des coursives latérales : plafond incliné/plat à **solives en bois apparentes** (`frame_400`, `585`), avec **lustres-disques sombres suspendus par chaînettes** (`frame_585`, `590`).
  - **Murs des coursives** : enduit blanc à la chaux, plinthe en marbre clair, **portes en bois sombre sculpté** à motifs géométriques entrelacés (`frame_410`, `585`, `615`, `676`), certaines équipées de potelets à cordons rouges et de cartels numérotés (`frame_410`, `415`).
  - **Côté Est — Liaison vers le Patio (`frame_585`, `590`, `678`, `1085`)** :
    - Dans l’axe central, une **grande arcade à lambrequins dorés** surmontée d’un bandeau de bois ajouré doré et de **5 petites arcades hautes sur colonnettes** (`frame_678`, `684`) ouvre sur un **court passage à plafond bleu** (`frame_585`, `1085`) menant directement dans la Galerie Bleue du Patio.

---

### 3.2. Loge des Moucharabiehs (`Ecran_G`) et Couloir `Z3` (`frame_100`, `105`, `110`, `435`, `456`, `495`–`518`, `564`, `568`)

- **La Loge en cèdre rouge — un puits vertical ouvert sur le RDC (`frame_100`, `105`, `110`, `502`, `506`, `568`)** :
  - C’est un **caisson en bois libre sur 4 faces**, posé à l’extrémité Ouest de `Z1` au-dessus d’un **vide total jusqu’au sol du rez-de-chaussée** (`frame_502`, `frame_568`) : il n’y a **aucun plancher ni plafond fermé** en dessous de la loge.
  - **Vue plongeante vers le RDC (`frame_100`, `502`, `568`)** : en regardant vers le bas à travers les balustres et par-dessus les garde-corps de la loge, on voit directement 5 m plus bas :
    - Vers l’Est (`frame_568`) : le sol en damier de la grande nef, la rigole, la vasque, les colonnes jumelées de marbre rose et les divans rouges.
    - À l’aplomb / côté Ouest-Nord (`frame_100`, `502`) : l’alcôve/salle à manger du RDC derrière deux colonnes blanches (longue table jaune à 6 chaises, 2 vases bleus, banquette arrière sombre, panneaux de marbre blanc, frise de stuc sculpté et niche blanche au vase vert).
  - **Façades Est et Ouest (`frame_105`, `435`, `498`, `506`, `568`)** : **5 travées** à arcs polylobés/festonnés surmontés d’impostes ajourées et d’une frise haute à claire-voie. Les travées **alternent** :
    - 3 travées (1, 3, 5) : partie basse à balustres tournés ajourés, partie haute ouverte en arc.
    - 2 travées (2, 4) : partie basse pleine à panneaux géométriques moulurés, partie haute fermée par un **treillage en losanges**.
  - **Façades Nord et Sud (`frame_456`, `506`, `568`)** : **3 travées** par côté suivant la même alternance (balustres + arc ouvert / panneau plein + treillage en losange).
  - **Plafond de la loge (`frame_105`, `110`, `564`)** : grande **claire-voie rectangulaire en bois quadrillé** rétroéclairée d’une **lumière orangée chaude** (`frame_564`), entourée d’une corniche sculptée.
- **Le Couloir `Z3` (`frame_456`, `515`, `518`)** :
  - Longe la façade Nord de la loge (`frame_456`, `515`), contourne la loge par l’Ouest (où les **5 travées Ouest** de la loge s’ouvrent sur un mur blanc à 3 hautes fenêtres voilées, `frame_498`, `506`).
  - Dans le tronçon ouest de ce couloir, le mur Ouest porte **la porte de l’Atelier de peinture** (`z = 76,6`, à droite de la grande double porte « armoire » du fond — `frame_456`, `514`, sellette panneau 12 `frame_516`-`518`) ; l’atelier s’étend derrière ce mur, vers l’extérieur ouest.
  - Sol hexagonal, murs blancs, porte sombre à droite dans le tronçon Nord (`frame_515`, `518`).

---

### 3.3. Aile des Chambres et Atelier du Baron (autour de `Z1` / `Z3`)

#### 1) Petite Chambre Bleue — Panneau `10` (`frame_415`, `420`) & Salle de bain (`frame_445`, `450`)
- Signalée dans la coursive par le cartel **« 10 — PETITE CHAMBRE BLEUE / SMALL BLUE ROOM »** (`frame_415`).
- **Entrée (`frame_420`)** : porte en bois sculpté ouverte ; on aperçoit un meuble-vestiaire/table, un porte-manteau mural en bois incrusté de nacre, une grande armoire moulurée blanche à droite et une ouverture vers la pièce claire au fond équipée d’une **fenêtre à cadre bleu et volets persiennés** avec fauteuil blanc.
- **Salle de bain attenante (`frame_445`, `450`)** :
  - Sol hexagonal clair, murs blancs, **lanterne suspendue polychrome** au plafond.
  - **Baignoire blanche** émaillée à robinetterie ancienne sur le mur droit, **bidet** et WC/lavabo à gauche.
  - **Coiffeuse blanche à tiroirs** avec deux lampes de chevet et un grand **miroir rectangulaire encadré de marqueterie/ivoire** au centre (`frame_445`).
  - **Deux grandes fenêtres** encadrant le miroir, dotées de **volets intérieurs en bois découpé géométrique** et de **moucharabiehs extérieurs peints en bleu Sidi Bou Saïd** (avec petit guichet ouvrant, `frame_445`).

#### 2) Suite / Chambre à alcôve dorée (`frame_465`, `475`, `480`)
- Accessible depuis la coursive par une porte barrée d’un cordon rouge (`frame_465`).
- **Architecture (`frame_475`, `480`)** :
  - **Plafond à caissons en bois doré** à motif d’étoile centrale (`frame_475`).
  - **Lit d’alcôve** monumental sous baldaquin/arc en bois sculpté doré (`frame_480`), et dans le prolongement de la pièce une **arcade sculptée dorée** ouvre sur un dégagement avec **4 marches en marbre montant vers une porte** (`frame_475`).
  - Mobilier : bureau en marbre/bois, grand **miroir baroque doré** (`frame_465`, `480`), fauteuil blanc avec repose-pieds, tapis orientaux, fenêtres hautes à volets intérieurs en bois découpé et voilages.

#### 3) Atelier de peinture du Baron d’Erlanger (`frame_525`, `530`, `540`, `550`, `556`)
- Situé au bout de la branche Nord après le couloir `Z3`, annoncé par un grand panneau explicatif vitré (**« The Baron d’Erlanger’s painting studio »**, `frame_540`).
- **Implantation dans la scène 3 (mise à jour)** : la salle est construite derrière la porte du **mur ouest du couloir du tour de la loge** (l’ancienne porte `O2`, z = 76,6 — `frame_456`, à côté de la grande double porte « armoire » du fond). Emprise après pivot de 90° : x = -68,1 à -61,7 ; z = 74,0 à 78,7 ; porte côté couloir, grande baie voilée vers l’extérieur ouest (voir `AtelierBaronBuilder.Offset` / `YawDeg`).
- **Dispositif muséal** : l’atelier est séparé du visiteur par une **paroi vitrée toute hauteur** (`frame_525`, `530`, `550`).
- **Enveloppe architecturale** :
  - Sol en carreaux hexagonaux (`frame_556` / `525`).
  - Plafond plat à **solives peintes en blanc** (`frame_530`) avec lustre-disque sombre.
  - Au fond (Nord-Est) : **très grande baie vitrée sur toute la largeur** garnie de voilages blancs, laissant voir le haut de 4 arcs/fenestrelles (`frame_530`).
  - Sur le mur droit : cheminée blanche avec vase (`frame_525`).
  - Mobilier : 3–4 grands chevalets d’atelier avec toiles, fauteuil en cuir, table rouge de peintre, commode, et dizaines de tableaux/portraits accrochés sur les murs latéraux (`frame_530`, `550`, `556`).

---

### 3.4. Aile Hammam / Bain sous coupole & Salon de repos (`frame_619` – `685`)

Située sur le côté opposé de `Z1` près de l’extrémité Patio :
- **Porte d’entrée bleue (`frame_619`)** ouvrant directement sur une pièce carrelée aux **murs recouverts de céramique florale** (grands motifs quadrilobés orange, vert et bleu en partie haute ; frise à motifs géométriques en partie basse avec listel noir, `frame_619`, `622`, `625`).
- **Équipements de bain (`frame_622`, `625`, `630`, `650`)** :
  - Petit bac/évier en céramique posé sur murets dans l’angle (`frame_622`).
  - **Coupole octogonale/hémisphérique blanche** percée de petites niches carrées sombres, éclairée par une **grande lanterne marocaine en verre coloré** (blanc, jaune, bleu, vert, rouge, `frame_630`).
  - **Baignoire/bassin rectangulaire encastré en marbre gris veiné** (`frame_650`) avec robinetterie latérale.
- **Dégagement et Salon de repos (`frame_642`, `662`, `665`, `670`)** :
  - Enchaînement de petites pièces blanches à soubassement de marbre et liseré noir (`frame_642`, `662`) : grande armoire vitrée en bois clair, **banquette maçonnée en L** à niches cintrées en dessous et coussins ocre/brun, petite table basse blanche à plateau métallique (`frame_642`, `662`).
  - Petit palier avec marches en marbre blanc (`frame_665`), coffre vert, puis sortie vers le **couloir donnant sur le Patio** (`frame_670`, `685`) :
    - **Fenêtre géminée à colonnette centrale en marbre** ouvrant directement sur la **Galerie Bleue du Patio** (`frame_670`).
    - Deux **grandes vasques/jarres berbères** sur piédestaux en fer forgé noir (`frame_685`).

---

### 3.5. Le Grand Patio — Galerie Bleue et Verrière (`frame_695`, `700`, `720`, `1040`, `1085`, `1090`, `1110`)

C’est la pièce maîtresse de la seconde moitié de l’étage :
- **Géométrie (`frame_695`, `1090`)** :
  - La cour intérieure forme un carré de **3 × 3 travées d’arcades** (`frame_1090`).
  - La galerie périphérique court tout autour sur les **4 côtés** (soit 5 travées de large sur chaque mur périphérique en incluant les deux travées d’angle).
- **Traitement architectural de la Galerie Bleue (`frame_695`, `1040`, `1085`, `1090`)** :
  - **Sol** : carreaux hexagonaux clairs (`frame_1085`, `1110`).
  - **Façade sur le vide du patio** :
    - Allège continue en **menuiserie peinte en bleu Sidi Bou Saïd**, décorée de grands **losanges inscrits dans des rectangles** (`frame_1040`, `1085`, `1090`).
    - Colonnettes blanches en marbre entre chaque travée.
    - Grandes **fenêtres rectangulaires à vantaux bleus** (3 carreaux en hauteur de chaque côté) surmontées de **tympans vitrés en plein cintre à découpe rayonnante en éventail** (`frame_695`, `1090`).
    - Un tube/rail bleu court à hauteur d’appui avec projecteurs de scène orientés vers le RDC (`frame_695`, `1090`).
  - **Murs intérieurs de la galerie** : blancs à soubassement en marbre clair, portes en bois sculpté dans des chambranles de pierre grise, tableaux encadrés (`frame_1085`, `1110`).
  - **Plafond de la galerie** : voûtes/plafonds blancs avec **lustres-disques sombres** (`frame_1085`, `1110`), et plafond peint en **bleu vif** au droit du passage axial vers `Z1` (`frame_1085`).
- **Couverture zénithale du patio (`frame_700`)** :
  - Au-dessus des 4 façades bleues : bandeau de **corniche bleue sculptée** et **retrait en tuiles vernissées vertes** sur tout le pourtour.
  - Au sommet : **grande verrière translucide à charpente métallique blanche quadrillée** (verrière en pavillon légèrement surélevée, `frame_700`).

---

### 3.6. Couloir d’exposition et Musée des Instruments de Musique (`frame_725` – `960`)

- **Transition depuis le Patio (`frame_735`, `750`, `950`)** :
  - Depuis l’un des côtés de la Galerie Bleue, une **double porte vitrée à châssis gris/bleu foncé** (`frame_750`, `950`) ouvre sur un couloir muséographique rectiligne.
  - **Couloir (`frame_750`, `950`)** : sol en **marbre blanc et gris posé en damier diagonal**, murs gris-bleu, grandes **grilles métalliques et panneaux d’exposition** présentant des photographies d’archives en noir et blanc (musiciens tunisiens, malouf), plafond sombre technique.
- **Grande Salle du Musée des Instruments (`frame_770`, `800`, `850`, `900`, `920`, `935`, `945`, `960`)** :
  - Ambiance muséale contemporaine sombre (murs et piliers carrés gris mat, faux plafond technique à spots encastrés, éclairage directionnel sur vitrines).
  - **Sol** : dalles de marbre clair avec grand **tapis de marbre noir veiné encadré d’un filet blanc** au centre (`frame_770`, `800`).
  - **Contenu** : pianos droits anciens, harmonium, **vitrines vitrées panoramiques** (instruments arabes et occidentaux : viole d’amour `frame_850`, luths, flûtes, cuivres, phonographes à pavillon et gramophones `frame_920`, `945`, documents historiques en arabe `frame_935`).
  - Porte de secours/technique vert foncé au fond (`frame_920`, `960`).

---

### 3.7. Galerie blanche et Grand Salon Doré à triple arcade (`frame_965` – `1055`)

- **Galerie blanche attenante au Patio (`frame_965`, `1055`)** :
  - Longue galerie lumineuse à sol hexagonal, murs blancs, soubassement marbre, portes doubles sculptées hautes à encadrement de pierre grise, **coffres de mariage sculptés en bois/nacre** sous les tableaux (`frame_965`).
- **Le Grand Salon Doré (`frame_980`, `1000`, `1010`, `1020`, `1035`)** :
  - C’est la plus somptueuse salle de réception de l’étage 2, composée de **deux travées/espaces en enfilade** :
  - **Espace principal (côté Patio)** :
    - **Accès depuis la Galerie Bleue (`frame_1010`, `1040`, `1090`)** : **porte vitrée en bois à arc outrepassé central** encadré de petits carreaux vitrés (`frame_1010`), protégée par un cordon rouge.
    - **Plafond (`frame_1020`)** : **plafond à caissons exceptionnel** vert/or richement sculpté de **rosaces dorées en relief**, encadré d’une large corniche à muqarnas/denticules dorés.
    - **Alcôve-salon latérale (`frame_980`, `1035`)** : grande arcade outrepassée blanche sur **colonnes de marbre noir** à chapiteaux blancs, habillée de **doubles rideaux transparents orangé/terracotta**, abritant un divan jaune à coussins devant une haute fenêtre.
    - **Tables de jeu** à tapis vert feutré (`frame_1010`), tapis muraux et portraits encadrés (`frame_1020`).
    - Sur le mur latéral (`frame_1020` à droite) : **fenêtre géminée à colonnette** donnant vue sur la galerie bleue du Patio.
  - **Séparation vers le second salon (`frame_1000`, `1020`)** :
    - **Triple arcade en bois sculpté et doré** : une grande arcade centrale polylobée encadrée de deux arcades latérales plus étroites, portée par **deux fines colonnes de marbre rouge**, surmontée d’une frise de stuc ciselé blanc.
    - Flanquée de part et d’autre par **deux grands cabinets/armoires en nacre** posés sur socles (`frame_1000`).
    - À travers l’arcade (`frame_1000`, `1020`) : **second salon** avec paravents en bois ajouré sombre, grande horloge comtoise, tapis, table basse, divan coloré, grande fenêtre bleue et fenêtre latérale cintrée.

---

### 3.8. La Chambre Rouge (`frame_1065`, `1070`, `1125`)

- Située en bordure directe de la **Galerie Bleue du Patio**, à proximité du côté Ouest/Nord du patio :
  - **Ouvertures sur le Patio (`frame_1065`, `1070`, `1125`)** : haute porte-fenêtre vitrée à voilages ouvrant sur le couloir de la Galerie Bleue (on aperçoit directement la menuiserie bleue à losanges au travers, `frame_1065`), plus une seconde fenêtre à volets intérieurs bois.
  - **Lit d’alcôve rouge (`frame_1070`, `1125`)** : grand arc outrepassé en stuc ciselé flanqué de deux claustras carrées hautes en bois/plâtre ; à l’intérieur, encadrement et baldaquin **laqués rouge vif** avec lit assorti.
  - **Mobilier (`frame_1065`, `1070`, `1125`)** : coiffeuse en **bois laqué rouge** avec miroir de table, petit bureau en marbre/bois sous un **miroir chantourné en bois sculpté**, table ronde, banquette jaune contre le mur opposé (`frame_1070`), tableau marin, tapis et cordon muséal.

---

## 4. Correspondance avec le projet Unity actuel & feuille de route

### 4.1. Ce qui est déjà implémenté ([PropsEtage2.cs](file:///d:/UnityProjects/Ennajma_Ezzahra_palace/Assets/Editor/PropsEtage2.cs))
Dans [Scene03_EtageBuilder.cs](file:///d:/UnityProjects/Ennajma_Ezzahra_palace/Assets/Editor/Scenes/Scene03_EtageBuilder.cs), `PropsEtage2.BuildZ1` construit actuellement :
- Le RDC du hall réutilisé en contrebas (`Scene02_HallBuilder.BuildHallRezDeChaussee`).
- **`Z1`** : les sols hexagonaux des galeries Nord/Sud et passerelles Est/Ouest, balustrades tournées, arcades hautes (6 arcs N/S, 3 arcs E/O), plafond doré central, plafonds à solives, lustres-disques et lanternes.
- **`Ecran_G`** : la loge des moucharabiehs à l’Ouest (4 travées sur la façade actuelle, plafond lumineux quadrillé, garde-corps ouest sur le vide).
- **`Z3`** : le couloir complet contournant la loge (Nord, Ouest, Sud) et menant jusqu’au marqueur de porte `Z3_Z4` (`z = 90`, `x = -45.6`).
- **`Escalier_Nord`** (`N_STAIR`, transition vers `02_Hall_Entree`) et **`Niche_Z8`** (boîte provisoire fermée côté Est en `x = -43.3, z = 78`).
- Les marqueurs de portes en attente : `N1`, `N2` (mur Nord), `S1`, `S2`, `S3` (mur Sud), `Z3_Z4` (vers Z4), `Z9` (dans `Niche_Z8`).
- **Porte de l’Atelier construite** : l’ancienne porte `O2` du mur Ouest (`z = 76,6`) est devenue la porte praticable `Z6_Atelier` (marqueur cible `Z6`) — voir §3.3.

### 4.2. Points d’attention critiques avant de poursuivre
1. **Implantation du Grand Patio (`Z9`) vs `Scene02_HallBuilder` et `Etage2Validation.cs`** :
   - **Dans les images réelles (`frame_225`, `585`, `678`, `1085`)** : le Grand Patio est situé dans le **prolongement axial Est (`+X`) de la grande nef**, juste derrière l’arc à lambrequins doré (`Niche_Z8` / porte `B` à l’étage, rideaux rouges au RDC).
   - **Dans le code actuel** :
     - Au RDC ([Scene02_HallBuilder.cs](file:///d:/UnityProjects/Ennajma_Ezzahra_palace/Assets/Editor/Scenes/Scene02_HallBuilder.cs)), le côté Est (`x = -43.3..-36.3`) est occupé par la descente et le vestibule de la porte d’entrée extérieure.
     - Dans [PropsEtage2.cs](file:///d:/UnityProjects/Ennajma_Ezzahra_palace/Assets/Editor/PropsEtage2.cs#L86-L90) et [Etage2Validation.cs](file:///d:/UnityProjects/Ennajma_Ezzahra_palace/Assets/Editor/Etage2Validation.cs#L70-L223), les anciennes constantes prévoient `Z0` (escalier) et `Z8`/`Z9` (patio) **au Sud** (`z = 51.23..67.23`).
   - Il convient donc d’**arbitrer explicitement** ce choix géométrique avant de bâtir le Patio (`Z8`–`Z9`) : soit placer le Patio au Sud comme dans l’ébauche `Etage2Validation.cs` (pour ne pas entrer en collision avec le vestibule Est de la Scène 2), soit décaler/réorganiser l’Est pour respecter l’axe réel des frames (`Z1` → `Z8` → Patio).
2. **Origine du « plancher en bois » sous la Loge (`Ecran_G`) et nombre de travées** :
   - Même si `Sol_Niche` et `Sol_Z3_Loge` ont été retirés dans [PropsEtage2.cs](file:///d:/UnityProjects/Ennajma_Ezzahra_palace/Assets/Editor/PropsEtage2.cs#L489-L490), `BuildHallBas` appelle `Scene02_HallBuilder.BuildHallRezDeChaussee(g)` qui construit `BuildBitGaad` ([Scene02_HallBuilder.cs](file:///d:/UnityProjects/Ennajma_Ezzahra_palace/Assets/Editor/Scenes/Scene02_HallBuilder.cs#L383-L394)) : son plafond `PlafondCaissons` à `y = 3,32 m` (`x = -55,8..-61,4`, `z = 74,5..81,5`) et le mur `BuildFondOuestBas` (`x = -55,55`, montant jusqu’à `3,92 m`) bouchent complètement la vue vers le RDC sous `Ecran_G`.
   - Dans les images réelles (`frame_100`, `frame_502`, `frame_568`), cet espace sous la loge est un **vide ouvert sur 2 niveaux** donnant vue sur la nef et l’alcôve à colonnade du RDC ; de plus, les faces Est/Ouest d’`Ecran_G` comptent **5 travées alternées** (et **3 travées** sur les faces Nord/Sud).

### 4.3. Ordre recommandé pour la suite de la construction de l’Étage 2
1. **Aile Ouest / Nord (continuité immédiate de `Z1` et `Z3`)** :
   - **Atelier de peinture du Baron (`Z6`)** : **déjà construit** derrière la porte du mur Ouest du couloir (ex-`O2`, `z = 76,6`, à côté de la double porte « armoire » du fond) — paroi vitrée, plafond à solives blanches, grande baie voilée vers l’ouest, chevalets, toiles et cheminée (détails en §3.3).
   - **Petite Chambre Bleue (`N1`/`N2`, `Z2`) + Salle de bain attenante** : sol hexagonal, porte-manteau, meubles blancs, baignoire, coiffeuse, 2 fenêtres à moucharabiehs bleus.
   - **Suite à alcôve dorée (`S1`/`S2` ou côté chambre)** : plafond étoilé doré, alcôve sculptée, escalier d’accès 4 marches sous arc doré.
2. **Aile Hammam / Coupole (`S3` ou angle Est-Sud)** :
   - Salle carrelée florale + coupole à lanterne vitrail + bassin marbre + salon banquette L + fenêtre géminée vers Patio.
3. **Le Pôle Patio (`Z8` → `Z9`)** :
   - Passage à plafond bleu sous arc doré + **Galerie Bleue** (`3 × 3` travées + galeries périmétriques) + **Verrière zénithale** + patio bas en contrebas.
4. **Les 3 grandes ailes autour du Patio** :
   - **Chambre Rouge** (alcôve rouge, volets bleus sur la galerie bleue).
   - **Grand Salon Doré (`Z12`)** (porte vitrée à arc outrepassé, plafond à caissons et rosaces dorées, alcôve à rideaux orangés, triple arcade dorée, cabinets nacre).
   - **Couloir d’exposition & Musée des Instruments (`Z11`)** (porte vitrée sombre, couloir damier gris/blanc, grande salle grise, pianos, harmonium, vitrines).
