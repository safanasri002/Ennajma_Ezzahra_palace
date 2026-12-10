# Musée des instruments — hypothèses à valider

Sources vérifiées : visite virtuelle du CMAM (panoramas `pano31` = salle Mannoubi Snoussi, `pano33` = salle Ahmed Elwafi,
fiches de la galerie, photos A. Frikha), photo `53_musee_vitrines_darboukas_oud_harmonium.jpg`, captures du 2026-12-10.
Copies locales : `Reference_Photos/14_musee_instruments/visite_cmam/` (ignoré par Git).

Statut : **H** = hypothèse à valider, **V** = validé par l'autrice.

| # | Élément | Hypothèse | Statut |
|---|---|---|---|
| 1 | Dimensions des salles | Estimées par projection des panoramas sur le sol (appareil supposé à 1,6 m) ; aucune cote connue. Snoussi ≈ 7 × 9 m, Elwafi ≈ 11 × 9 m | H |
| 2 | Hauteur sous plafond | ≈ 3 m ; 2,6 m sous le bandeau courbe (Snoussi) | H |
| 3 | Périmètre | Les deux salles + le vestibule bleu (≈ 2 × 3 m) | V (2026-12-10) |
| 4 | Porte vert sombre fermée (salle Snoussi) | Porte fermée, décor : l'arrivée se fait par le couloir d'accès (n° 34) | V (2026-12-10) |
| 5 | Instruments sans fiche | Ouds, luths, bendirs, tbal, naqqarat, nays, cuivres, piano, harmoniums : type identifié à l'œil, taille d'après les proportions usuelles | H |
| 6 | Arrière des vitrines | Côtés non visibles sur les panoramas : fermés par un fond de tissu gris-bleu identique | H |
| 7 | Équipements modernes | Sonneries incendie rouges, détecteurs, grilles de clim, rails de spots, bloc « sortie », prises : reproduits | V (2026-12-10) |
| 8 | Taches d'humidité en bas des murs (salle Snoussi) | Reproduites par une texture | V (2026-12-10) |
| 9 | Textes des panneaux blancs (sous les vitrines) | Illisibles : non recopiés, panneaux vierges | H |
| 10 | Étiquettes jaunes | Illisibles : rectangles jaunes sans texte | H |
| 11 | Orientation relative des deux salles | Non déterminable avec 2 panoramas : salles placées de part et d'autre du vestibule | H |
| 12 | Porte bleue vers la terrasse (salle Elwafi) | Fermée et non franchissable (fin du jeu dans le musée) | H |
| 13 | Puits de lumière du vestibule | Lumière blanche zénithale (vitrage non visible) | H |
| 14 | Position de la porte vert sombre | Mur nord, angle nord-est (x = 6,6), au bout du mur des portraits comme sur le panorama `pano31` (et non au mur ouest du plan) | H |
| 15 | Disposition recalée sur les panoramas | Snoussi : vitrine des qanuns contre le mur sud, portraits sur le mur est au nord de la porte. Elwafi : porte au mur ouest, mur en retour portant 3 harmoniums, percussions en L (ouest + nord), cordes au nord-est et à l'est, vents et cuivres au sud, 4 piliers en ligne au nord de l'estrade | H |
| 16 | Photographies encadrées | Les photos réelles (A. Frikha, CMAM) ne sont pas reproduites (droits) : tirages gris neutres. À remplacer si tu obtiens l'autorisation ou tes propres photos | H |
| 17 | Monocorde | Longueur 1,10 m et 4 cordes estimées sur la fiche (pas de cote) | H |
| 18 | Qanun : largeur et petite base | 40 cm et 42 cm (seule la grande base, 102 cm, est donnée) | H |
| 19 | Viole d'amour : longueur de caisse | 40 cm (seule la longueur totale, 82 cm, est donnée) | H |
| 20 | Banga : longueur du fût | 36 cm (seul le diamètre, 44 cm, est donné) | H |
| 21 | Guembri : diamètre et profondeur de la caisse | 26 cm et 16 cm | H |
| 22 | Second saxophone (laiton), trompette, tuba, nays, fifres | Présents sur le panorama, sans fiche : modèles aux proportions usuelles | H |
| 23 | Buste dans une niche (salle Snoussi) | Personnage non identifié : buste simplifié de bronze sombre | H |
| 24 | « Instrument à chevilles » (vitrine des qanuns, vitrine est) | Non identifié (qanun ou santour) : modélisé comme un qanun de 85 cm sans peaux | H |

## Vérification (étape 4, 2026-12-10)

Génération en batch : 0 `error CS`, 0 `Exception`. Captures `Screenshots/scene08_*.png` comparées aux panoramas `pano31` et `pano33`.

Corrigé après comparaison :
- sol : marbre crème à veines brun-beige (il était gris) ;
- murs de la salle Snoussi : enduit gris-vert ; plafond gris très sombre au lieu de noir ;
- éclairage d'ensemble plus chaud et plus lumineux (spots encastrés 4,5) ;
- puits de lumière de la salle Elwafi : bleu pâle, plus de surexposition ;
- harmoniums : chêne verni brun à fil droit ;
- cube vitré près de l'entrée : une seule darbouka hadharya couchée (la verte est dans le cube des vents).

Écarts relevés puis corrigés :

| N° | Écart | Correction | Statut |
|---|---|---|---|
| 25 | Vitrine des qanuns rectangulaire ; la vraie a un pan coupé (`pano31`) | Angle sud-est de la salle fermé par un mur en biais (de x = 4,7 au mur est, z = 3) ; la vitrine s'y retourne sur 1,5 m avec l'instrument à chevilles incliné. **L'angle exact du biais est estimé** | H |
| 26 | Vitrines des percussions sans gradins (`pano33`) | Gradins gris tendus de tissu sous les naqqarat et les petites darboukas. Nombre et hauteurs estimés | H |
| 27 | Harmoniums et piano en volumes simples (`pano33`) | Colonnes tournées en balustre, consoles chantournées, panneaux moulurés, 2 × 6 registres à pastilles blanches + 1 central, équerres de pupitre ; piano à panneaux moulurés, couvercle et charnières | H |
| 28 | Tache blanche au-dessus des vitrines (capture `04`) | Lampe ponctuelle trop proche de l'auvent remplacée par un spot vers le bas ; rampes dans un profilé noir à lèvres | V |
| 29 | Ambiance plus sombre que les panoramas (photos HDR très exposées) : choix d'une salle « secrète » feutrée | — | H |

## Contrôle d'authenticité des instruments (2026-12-10)

Chaque prefab est rendu seul (`Ennejma/Outils/Captures - Instruments du musée`, fichiers `Screenshots/instr_*.png`)
et comparé à la photo de sa fiche. Cotes mesurées sur les rendus : toutes conformes aux fiches
(banga Ø 44, dongombri 55,5, darbouka 42, dound'fa Ø 35 × 70, guembri 109, mezoued 64, qanun 102, rbâb 34, saxophone 82, viole 82).

| Instrument | Écart avec la photo de la fiche | Correction |
|---|---|---|
| Rbâb | Haut de la caisse en bois uni, sans la plaque de cuivre | Plaque de cuivre gravée et ajourée (rosaces, triangles) sur la moitié haute ; parchemin en bas |
| Darbouka hadharya | Décor inventé (rayures, fleurs bleues) ; panse trop conique | Panse ronde ; cartouches ovales à rosaces (soleils jaunes et fleurs bleues) ; col blanc à feuillages, fleurs et oiseaux ; pied à dents jaunes, rouges, bleues |
| Qanun turki | Table trop claire, 3 rosaces, bandeau blanc uni, chevilles sans tête | Table brune, une grande rosace ajourée, bandeau de marqueterie (os sur bois sombre), chevilles à tête d'ivoire, cordes plus fines |
| Saxophone ténor | Bocal du même côté que le pavillon ; pavillon en coupe ; peu de clés | Bocal du côté opposé ; pavillon évasé à bord roulé ; plateaux, boutons de nacre, grands plateaux graves, tringles, garde |
| Mezoued | 77 cm ; sac ovale lisse ; pavillon noir | 64 cm ; outre de chèvre à poils avec moignons de pattes et cornes noires ; pavillon de corne claire recourbé ; gland noir |
| Guembri | Motif noir au centre de la peau | Taches de henné irrégulières ; sonnaille en demi-disque percé à anneaux |
| Dound'fa | Points blancs réguliers ; laçage fin qui traversait le fût | Éclaboussures blanches irrégulières, bandeau clair au milieu, grosse corde en X qui suit le fût, ceinture, cercles clairs, poignées de cuir à boucles |
| Banga | Bleu vif, cercles sombres, sangle par-dessus | Bleu pâle délavé, cercles de bois clair, sangle rayée pendue au flanc par deux anneaux |
| Dongombri | Caisse rectangulaire brune | Bout arrondi sur toute la hauteur, bois gris patiné, gravures sur la table |
| Monocorde | Sillets en simples blocs | Chevalets à crosses en volute, chevilles tournées verticales |
| Viole d'amour | Épaules pointues ; ouïes hors de la caisse | Contour de violon aux épaules arrondies ; ouïes à leur place |

Reste approché (sans fiche ou détail illisible) : décor exact des rosaces, gravure « el-Islamia » du saxophone (non lisible
sur la photo, non reproduite), tête sculptée de la viole d'amour (simplifiée), nombre exact de cordes du monocorde (hypothèse 17).

## Matériaux et ajouts de jeu (2026-12-10)

| N° | Élément | Choix | Statut |
|---|---|---|---|
| 30 | Sol | Marbre crème « nuageux », veines diffuses brun-beige, joints serrés (panoramas p31, p33) | V |
| 31 | Socles et auvents des vitrines | Bois brun très sombre (panoramas) au lieu du noir plat | V |
| 32 | Tirages photo | Tirages noir et blanc neutres à bord blanc : les photos du CMAM ne sont pas reproduites (droits) | H |
| 33 | Livre ancien sur lutrin, vestibule bleu | **Ajout de jeu, absent du vrai musée.** Contre le mur sud, face au couloir d'accès. Texte : `TextesLivres.Musee*` (faits établis uniquement) | H |
| 34 | Couloir d'accès sombre (depuis l'étage) | **Ajout de jeu, absent de la visite du CMAM.** Couloir en L de 1,1 m de large, plafond à 2,5 m, enduit et marbre du musée assombris, trois lanternes murales faibles ; porte de bois ancienne à l'arrivée ; débouche au milieu du mur nord du vestibule bleu (Snoussi à droite, Elwafi à gauche). On y arrive depuis l'atelier du baron (n° 35) | H |
| 35 | Passage secret dans l'atelier du baron (scène 3) | **Ajout de jeu, absent du vrai palais.** La niche peinte (toile du personnage arabe, frame 550), à gauche de l'entrée de l'atelier, est une porte dérobée ouverte vers l'atelier ; derrière, un court passage sombre (enduit, marbre et lanterne du couloir du musée) mène au musée (`08_Musee_Instruments`, arrivée `FromEtage`). Retour : `FromMusee`, devant la niche | H |
