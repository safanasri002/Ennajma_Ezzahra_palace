using System.Collections.Generic;
using UnityEngine;

namespace Ennejma.EditorTools
{
    /// <summary>
    /// Végétation réaliste par « cartes » de feuillage : textures de feuilles ajourées générées par code (une par espèce),
    /// posées en bouquets de cartes croisées autour d'un cœur sombre qui donne la densité.
    /// Espèces relevées sur les photos : eucalyptus, cyprès, olivier, bigaradier, pin, palmier des Canaries,
    /// pittosporum (haies), bougainvillier, lantana, géranium, lavande, soucis.
    /// </summary>
    public static partial class Pal
    {
        static Material MatFeuillage(string name, System.Func<Texture2D> tex) => Cutout(BuildKit.TexMat(name, tex, Vector2.one, 0.15f, Color.white));

        public static Material CarteEucalyptus => MatFeuillage("Cartes_Eucalyptus", () => TexVeg.Eucalyptus);
        public static Material CarteOlivier => MatFeuillage("Cartes_Olivier", () => TexVeg.Olivier);
        public static Material CarteBigaradier => MatFeuillage("Cartes_Bigaradier", () => TexVeg.Bigaradier);
        public static Material CarteMaquis => MatFeuillage("Cartes_Maquis", () => TexVeg.Maquis);
        public static Material CarteCypres => MatFeuillage("Cartes_Cypres", () => TexVeg.Cypres);
        public static Material CartePin => MatFeuillage("Cartes_Pin", () => TexVeg.Pin);
        public static Material CarteBougainvillier => MatFeuillage("Cartes_Bougainvillier", () => TexVeg.Bougainvillier);
        public static Material CarteLantana => MatFeuillage("Cartes_Lantana", () => TexVeg.Lantana);
        public static Material CarteGeranium => MatFeuillage("Cartes_Geranium", () => TexVeg.Geranium);
        public static Material CarteSoucis => MatFeuillage("Cartes_Soucis", () => TexVeg.Soucis);
        public static Material CarteLavande => MatFeuillage("Cartes_Lavande", () => TexVeg.Lavande);
        public static Material PalmeCanaries => MatFeuillage("Palme_Canaries", () => TexVeg.Palme);

        // Cœurs de couronne (opaques, plus sombres : l'ombre interne du feuillage)
        public static Material CoeurEucalyptus => BuildKit.Mat("Coeur_Eucalyptus", new Color(0.2f, 0.25f, 0.18f), 0.05f);
        public static Material CoeurOlivier => BuildKit.Mat("Coeur_Olivier", new Color(0.26f, 0.3f, 0.22f), 0.05f);
        public static Material CoeurSombre => BuildKit.Mat("Coeur_Sombre", new Color(0.07f, 0.14f, 0.06f), 0.05f);
        public static Material CoeurCypres => BuildKit.Mat("Coeur_Cypres", new Color(0.05f, 0.11f, 0.05f), 0.05f);

        // Écorces (textures sans raccord, UV en motifs : tiling 1)
        static Material Ecorce(string name, System.Func<Texture2D> tex, float lisse = 0.08f) => BuildKit.TexMat(name, tex, Vector2.one, lisse, Color.white);
        public static Material EcorceEucalyptusTex => Ecorce("Ecorce_Eucalyptus_Plaques", () => TexVeg.EcorceEucalyptus, 0.18f);
        public static Material EcorceCypresTex => Ecorce("Ecorce_Cypres_Fibres", () => TexVeg.EcorceCypres);
        public static Material EcorceOlivierTex => Ecorce("Ecorce_Olivier_Crevassee", () => TexVeg.EcorceOlivier);
        public static Material EcorcePinTex => Ecorce("Ecorce_Pin_Plaques", () => TexVeg.EcorcePin);
        public static Material EcorceGriseTex => Ecorce("Ecorce_Grise_Lisse", () => TexVeg.EcorceGrise, 0.12f);
        public static Material StipePalmier => Ecorce("Stipe_Palmier_Losanges", () => TexVeg.Stipe);

        static Material DoubleFace(Material m)
        {
            if (m.HasProperty("_Cull")) m.SetFloat("_Cull", 0f);
            m.doubleSidedGI = true;
            UnityEditor.EditorUtility.SetDirty(m);
            return m;
        }

        // Agave bleu-gris à bords épineux ; brins de graminée
        public static Material AgaveFeuille => DoubleFace(BuildKit.TexMat("Feuille_Agave_Epines", () => TexVeg.Agave, Vector2.one, 0.35f, Color.white));
        public static Material BrinGraminee => DoubleFace(BuildKit.Mat("Brin_Graminee", new Color(0.36f, 0.46f, 0.22f), 0.2f));

        /// <summary>Variante teintée d'un feuillage en cartes (même texture).</summary>
        public static Material Teinte(Material feuilles, Color tint, string suffixe)
        {
            var tex = (feuilles.HasProperty("_BaseMap") ? feuilles.GetTexture("_BaseMap") : feuilles.mainTexture) as Texture2D;
            return Cutout(BuildKit.TexMat(feuilles.name + suffixe, () => tex, Vector2.one, 0.15f, tint));
        }

        /// <summary>Feuillage à l'intérieur de la couronne : plus sombre (ombre propre), remplace le cœur opaque.</summary>
        public static Material Ombre(Material feuilles) => Teinte(feuilles, new Color(0.5f, 0.56f, 0.48f), "_Ombre");

        static readonly Color[] Nuances = { Color.white, new Color(0.84f, 0.92f, 0.82f), new Color(1f, 0.94f, 0.8f) };
        /// <summary>Nuance n° k (0 à 2) : chaque arbre a une teinte un peu différente, comme dans la réalité.</summary>
        public static Material Nuance(Material feuilles, int k) => k <= 0 ? feuilles : Teinte(feuilles, Nuances[Mathf.Min(k, 2)], "_N" + k);

        // Sols : terre sèche et herbe clairsemée sous les arbres (photos 01, 10, 129) ; maquis de la pente
        public static Material SolJardin => BuildKit.TexMat("Sol_Jardin_Terre_Herbe", () => TexVeg.SolJardin, Vector2.one / 4f, 0.05f, Color.white);
        public static Material SolMaquis => BuildKit.TexMat("Sol_Maquis_Pente", () => TexVeg.SolMaquis, Vector2.one / 6f, 0.04f, Color.white);
    }

    /// <summary>Textures de feuillage générées par code (alpha = feuilles).</summary>
    public static class TexVeg
    {
        static float Hh(int x, int y, int s)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + s * 1442695041);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        static readonly Color Vide = new Color(0f, 0f, 0f, 0f);

        /// <summary>
        /// Bouquet de feuilles en lentille dans un disque : cells = finesse de la grille, len/wid = demi-longueur et demi-largeur
        /// de la feuille (en UV), mode d'orientation 0 = aléatoire, 1 = pendantes (eucalyptus), 2 = rayonnantes.
        /// fleur : couleur de fleurs rondes (null = pas de fleurs), avec leur probabilité et leur rayon.
        /// </summary>
        static Color Bouquet(float u, float v, int cells, float len, float wid, Color c0, Color c1, int seed, float density, int mode,
                             Color? fleur = null, float pFleur = 0f, float rFleur = 0f, Color? fleur2 = null)
        {
            float dx = u - 0.5f, dy = v - 0.5f;
            float r = Mathf.Sqrt(dx * dx + dy * dy) * 2f;
            if (r > 1f) return Vide;
            int gx = Mathf.FloorToInt(u * cells), gy = Mathf.FloorToInt(v * cells);
            float best = -1f;
            Color col = Vide;
            for (int i = -2; i <= 2; i++)
                for (int j = -2; j <= 2; j++)
                {
                    int cx = gx + i, cy = gy + j;
                    float px = (cx + Hh(cx, cy, seed)) / cells, py = (cy + Hh(cx, cy, seed + 1)) / cells;
                    float rc = Mathf.Sqrt((px - 0.5f) * (px - 0.5f) + (py - 0.5f) * (py - 0.5f)) * 2f;
                    if (rc > 0.98f || Hh(cx, cy, seed + 3) > density * (1f - 0.75f * rc * rc)) continue;
                    float pri = Hh(cx, cy, seed + 4);
                    if (pri <= best) continue;
                    float ex = u - px, ey = v - py;
                    if (fleur.HasValue && Hh(cx, cy, seed + 5) < pFleur)
                    {
                        float d = Mathf.Sqrt(ex * ex + ey * ey);
                        if (d < rFleur)
                        {
                            // Petites fleurs agglomérées (ombelle) : grain plus sombre entre les fleurettes
                            float grain = Mathf.Repeat((ex * 97f + ey * 61f) * 7f, 1f);
                            var fc = fleur2.HasValue && Hh(cx, cy, seed + 6) < 0.5f ? fleur2.Value : fleur.Value;
                            col = fc * (0.8f + 0.25f * (1f - d / rFleur)) * (grain < 0.2f ? 0.8f : 1f);
                            col.a = 1f;
                            best = pri;
                        }
                        continue;
                    }
                    float ang;
                    if (mode == 1) ang = -Mathf.PI * 0.5f + (Hh(cx, cy, seed + 2) - 0.5f) * 1.6f;
                    else if (mode == 2) ang = Mathf.Atan2(py - 0.5f, px - 0.5f) + (Hh(cx, cy, seed + 2) - 0.5f) * 0.8f;
                    else ang = Hh(cx, cy, seed + 2) * Mathf.PI;
                    float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
                    float lx = ex * ca + ey * sa, ly = -ex * sa + ey * ca;
                    lx -= len * 0.6f;   // la feuille part de son point d'attache
                    if (Mathf.Abs(lx) > len) continue;
                    float t = lx / len;
                    float w = wid * (1f - t * t);
                    if (Mathf.Abs(ly) > w) continue;
                    float shade = 0.72f + 0.28f * (1f - Mathf.Abs(ly) / Mathf.Max(w, 1e-4f));
                    if (Mathf.Abs(ly) < w * 0.12f) shade *= 0.85f;   // nervure
                    col = Color.Lerp(c0, c1, pri) * shade;
                    col.a = 1f;
                    best = pri;
                }
            return col;
        }

        // Eucalyptus : feuilles longues et étroites, pendantes, vert-gris (photos 01, 12, 32, 138)
        public static Texture2D Eucalyptus => BuildKit.ProcTexture("Feuilles_Eucalyptus", 512, 512, (u, v) =>
            Bouquet(u, v, 13, 0.075f, 0.014f, new Color(0.36f, 0.44f, 0.33f), new Color(0.56f, 0.6f, 0.46f), 11, 0.85f, 1));
        // Olivier : petites feuilles étroites, gris argenté
        public static Texture2D Olivier => BuildKit.ProcTexture("Feuilles_Olivier", 512, 512, (u, v) =>
            Bouquet(u, v, 18, 0.045f, 0.01f, new Color(0.42f, 0.47f, 0.37f), new Color(0.62f, 0.65f, 0.55f), 23, 0.9f, 0));
        // Bigaradier : feuilles ovales vert sombre luisant et quelques fruits orange (photos 130, 145)
        public static Texture2D Bigaradier => BuildKit.ProcTexture("Feuilles_Bigaradier", 512, 512, (u, v) =>
            Bouquet(u, v, 14, 0.05f, 0.022f, new Color(0.1f, 0.24f, 0.08f), new Color(0.26f, 0.42f, 0.14f), 37, 0.95f, 0,
                    new Color(0.95f, 0.5f, 0.06f), 0.04f, 0.025f));
        // Maquis, pittosporum, haies : feuilles ovales vert moyen
        public static Texture2D Maquis => BuildKit.ProcTexture("Feuilles_Maquis", 512, 512, (u, v) =>
            Bouquet(u, v, 16, 0.04f, 0.02f, new Color(0.13f, 0.25f, 0.1f), new Color(0.3f, 0.43f, 0.18f), 41, 0.95f, 0));
        // Cyprès : écailles serrées vert très sombre
        public static Texture2D Cypres => BuildKit.ProcTexture("Feuilles_Cypres", 512, 512, (u, v) =>
            Bouquet(u, v, 30, 0.028f, 0.012f, new Color(0.06f, 0.15f, 0.06f), new Color(0.2f, 0.32f, 0.14f), 53, 1f, 2));
        // Pin : aiguilles fines rayonnantes
        public static Texture2D Pin => BuildKit.ProcTexture("Aiguilles_Pin", 512, 512, (u, v) =>
            Bouquet(u, v, 22, 0.06f, 0.0045f, new Color(0.1f, 0.2f, 0.1f), new Color(0.22f, 0.32f, 0.16f), 61, 1f, 2));
        // Bougainvillier : bractées magenta mêlées de feuilles (photos 125, 127, 82)
        public static Texture2D Bougainvillier => BuildKit.ProcTexture("Bractees_Bougainvillier", 512, 512, (u, v) =>
            Bouquet(u, v, 15, 0.04f, 0.026f, new Color(0.12f, 0.24f, 0.09f), new Color(0.22f, 0.36f, 0.14f), 71, 0.95f, 0,
                    new Color(0.82f, 0.1f, 0.5f), 0.65f, 0.045f, new Color(0.7f, 0.05f, 0.42f)));
        // Lantana : feuilles vert franc et ombelles orange et rouges (photos 124, 138)
        public static Texture2D Lantana => BuildKit.ProcTexture("Fleurs_Lantana", 512, 512, (u, v) =>
            Bouquet(u, v, 15, 0.04f, 0.022f, new Color(0.14f, 0.28f, 0.1f), new Color(0.28f, 0.42f, 0.16f), 83, 0.95f, 0,
                    new Color(0.95f, 0.42f, 0.08f), 0.3f, 0.035f, new Color(0.85f, 0.15f, 0.12f)));
        // Géranium : feuilles lobées arrondies, quelques fleurs rouges
        public static Texture2D Geranium => BuildKit.ProcTexture("Feuilles_Geranium_Hiver", 512, 512, (u, v) =>
            Bouquet(u, v, 11, 0.05f, 0.045f, new Color(0.16f, 0.32f, 0.11f), new Color(0.3f, 0.47f, 0.18f), 97, 0.95f, 2,
                    new Color(0.85f, 0.12f, 0.12f), 0.012f, 0.03f));
        // Soucis : fleurs orange et jaunes (carré du jardin persan, photo 130)
        public static Texture2D Soucis => BuildKit.ProcTexture("Fleurs_Soucis", 512, 512, (u, v) =>
            Bouquet(u, v, 14, 0.04f, 0.014f, new Color(0.2f, 0.34f, 0.14f), new Color(0.32f, 0.45f, 0.2f), 101, 0.95f, 2,
                    new Color(0.98f, 0.55f, 0.05f), 0.35f, 0.035f, new Color(0.98f, 0.8f, 0.1f)));
        // Lavande / santoline : feuilles fines gris-vert, quelques épis mauves
        public static Texture2D Lavande => BuildKit.ProcTexture("Feuilles_Lavande", 512, 512, (u, v) =>
            Bouquet(u, v, 20, 0.045f, 0.007f, new Color(0.45f, 0.5f, 0.45f), new Color(0.62f, 0.66f, 0.6f), 113, 0.95f, 2,
                    new Color(0.52f, 0.42f, 0.66f), 0.06f, 0.02f));

        /// <summary>Palme pennée (u = le long de la palme, v = en travers) : rachis central et folioles obliques.</summary>
        public static Texture2D Palme => BuildKit.ProcTexture("Palme_Canaries", 512, 256, (u, v) =>
        {
            float d = Mathf.Abs(v - 0.5f) * 2f;
            if (d < 0.045f) return new Color(0.42f, 0.4f, 0.22f, 1f);
            if (u < 0.08f) return Vide;
            float taper = 0.95f * Mathf.Pow(1f - u, 0.5f) + 0.05f;
            if (d > taper) return Vide;
            float phase = Mathf.Repeat(u * 42f + d * 5f, 1f);
            if (phase > 0.42f) return Vide;
            var c = Color.Lerp(new Color(0.18f, 0.32f, 0.12f), new Color(0.38f, 0.48f, 0.2f), d * 0.7f + Hh((int)(u * 42f), v > 0.5f ? 1 : 0, 5) * 0.3f);
            c *= 0.8f + 0.2f * (1f - phase / 0.42f);
            c.a = 1f;
            return c;
        });

        public static Texture2D SolJardin => BuildKit.ProcTexture("Sol_Jardin_Terre_Herbe", 512, 512, (u, v) =>
        {
            float n = Mathf.PerlinNoise(u * 5f + 3.1f, v * 5f + 7.7f) * 0.7f + Mathf.PerlinNoise(u * 23f, v * 23f) * 0.3f;
            var terre = new Color(0.4f, 0.33f, 0.24f);
            var herbe = new Color(0.3f, 0.37f, 0.18f);
            var c = Color.Lerp(terre, herbe, Mathf.SmoothStep(0.35f, 0.65f, n));
            float grain = Mathf.PerlinNoise(u * 120f, v * 120f);
            c *= 0.85f + 0.3f * grain;
            if (Hh((int)(u * 160f), (int)(v * 160f), 7) < 0.04f) c = Color.Lerp(c, new Color(0.55f, 0.45f, 0.3f), 0.6f);   // feuilles mortes, cailloux
            c.a = 1f;
            return c;
        });

        // ------------------------------------------------------------------ Bruits périodiques (textures sans raccord)
        static int Wrap(int a, int n) => ((a % n) + n) % n;

        static float VNoise(float u, float v, int fx, int fy, int s)
        {
            float x = u * fx, y = v * fy;
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float tx = x - x0, ty = y - y0;
            tx = tx * tx * (3f - 2f * tx);
            ty = ty * ty * (3f - 2f * ty);
            int xa = Wrap(x0, fx), xb = Wrap(x0 + 1, fx), ya = Wrap(y0, fy), yb = Wrap(y0 + 1, fy);
            return Mathf.Lerp(Mathf.Lerp(Hh(xa, ya, s), Hh(xb, ya, s), tx), Mathf.Lerp(Hh(xa, yb, s), Hh(xb, yb, s), tx), ty);
        }

        static float Fbm(float u, float v, int fx, int fy, int oct, int s)
        {
            float sum = 0f, amp = 0.5f, norm = 0f;
            for (int i = 0; i < oct; i++)
            {
                sum += amp * VNoise(u, v, fx, fy, s + i * 17);
                norm += amp;
                fx *= 2; fy *= 2; amp *= 0.5f;
            }
            return sum / norm;
        }

        /// <summary>Cellules de Voronoï périodiques : f1, f2 = distances aux deux germes les plus proches, cell = identifiant.</summary>
        static void Voronoi(float u, float v, int fx, int fy, int s, out float f1, out float f2, out int cell)
        {
            float x = u * fx, y = v * fy;
            int gx = Mathf.FloorToInt(x), gy = Mathf.FloorToInt(y);
            f1 = f2 = 9f;
            cell = 0;
            for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                {
                    int cx = gx + i, cy = gy + j, wx = Wrap(cx, fx), wy = Wrap(cy, fy);
                    float px = cx + 0.15f + 0.7f * Hh(wx, wy, s), py = cy + 0.15f + 0.7f * Hh(wx, wy, s + 1);
                    float d = Mathf.Sqrt((x - px) * (x - px) + (y - py) * (y - py));
                    if (d < f1) { f2 = f1; f1 = d; cell = wx * 131 + wy; }
                    else if (d < f2) f2 = d;
                }
        }

        static Color Opaque(Color c) { c.a = 1f; return c; }

        /// <summary>Transition douce de 0 (x ≤ a) à 1 (x ≥ b) ; Mathf.SmoothStep, lui, interpole entre a et b.</summary>
        static float Lisse(float a, float b, float x)
        {
            float t = Mathf.Clamp01((x - a) / (b - a));
            return t * t * (3f - 2f * t);
        }

        // ------------------------------------------------------------------ Écorces (motif 0,6 m × 1,2 m)
        /// <summary>Eucalyptus : écorce crème lisse, plaques gris-ocre qui se détachent en lanières verticales (photo 01).</summary>
        public static Texture2D EcorceEucalyptus => BuildKit.ProcTexture("Ecorce_Eucalyptus_Plaques_v2", 512, 512, (u, v) =>
        {
            float stries = Fbm(u, v, 24, 3, 2, 203);
            var c = Color.Lerp(new Color(0.76f, 0.74f, 0.66f), new Color(0.9f, 0.88f, 0.8f), stries);
            float g = Fbm(u, v, 5, 3, 3, 211);
            c = Color.Lerp(c, new Color(0.72f, 0.76f, 0.64f), Lisse(0.58f, 0.7f, g) * 0.55f);   // voile vert pâle
            float n = Fbm(u, v, 3, 2, 4, 201);
            var plaque = Color.Lerp(new Color(0.62f, 0.6f, 0.5f), new Color(0.72f, 0.66f, 0.52f), Fbm(u, v, 8, 6, 2, 207));
            c = Color.Lerp(c, plaque, Lisse(0.6f, 0.63f, n));
            float bord = 1f - Mathf.Abs(n - 0.615f) / 0.015f;
            if (bord > 0f) c *= 1f - 0.2f * bord;   // liseré sombre au bord des plaques
            c *= 0.92f + 0.12f * Fbm(u, v, 64, 32, 2, 213);
            return Opaque(c);
        });

        /// <summary>Cyprès : écorce gris clair en fibres verticales, sillons sombres (photos 10, 13).</summary>
        public static Texture2D EcorceCypres => BuildKit.ProcTexture("Ecorce_Cypres_Fibres_v2", 512, 512, (u, v) =>
        {
            float fib = Fbm(u, v, 36, 3, 3, 301);
            var c = Color.Lerp(new Color(0.34f, 0.31f, 0.28f), new Color(0.6f, 0.58f, 0.54f), Lisse(0.3f, 0.5f, fib));
            float roux = Fbm(u, v, 3, 2, 3, 303);
            c = Color.Lerp(c, c * new Color(1.06f, 0.98f, 0.9f), Lisse(0.45f, 0.7f, roux));
            c *= 0.88f + 0.18f * Fbm(u, v, 80, 12, 2, 305);
            return Opaque(c);
        });

        /// <summary>Olivier : écorce grise crevassée en écailles, quelques lichens.</summary>
        public static Texture2D EcorceOlivier => BuildKit.ProcTexture("Ecorce_Olivier_Crevassee", 512, 512, (u, v) =>
        {
            Voronoi(u, v, 7, 5, 401, out float f1, out float f2, out int cell);
            float k = Hh(cell, 3, 405);
            var c = Color.Lerp(new Color(0.38f, 0.36f, 0.32f), new Color(0.55f, 0.52f, 0.46f), k * 0.6f + Fbm(u, v, 16, 16, 3, 407) * 0.4f);
            c = Color.Lerp(new Color(0.13f, 0.11f, 0.1f), c, Lisse(0.02f, 0.16f, f2 - f1));   // crevasses
            float lichen = Fbm(u, v, 6, 6, 3, 409);
            c = Color.Lerp(c, new Color(0.62f, 0.64f, 0.52f), Lisse(0.66f, 0.72f, lichen) * 0.7f);
            return Opaque(c);
        });

        /// <summary>Pin : grandes plaques rousses séparées par des fissures sombres.</summary>
        public static Texture2D EcorcePin => BuildKit.ProcTexture("Ecorce_Pin_Plaques_v2", 512, 512, (u, v) =>
        {
            Voronoi(u, v, 5, 4, 501, out float f1, out float f2, out int cell);
            var c = Color.Lerp(new Color(0.38f, 0.29f, 0.23f), new Color(0.54f, 0.42f, 0.33f), Hh(cell, 7, 503));
            c *= 0.85f + 0.25f * Fbm(u, v, 20, 20, 3, 505);
            c = Color.Lerp(new Color(0.1f, 0.07f, 0.06f), c, Lisse(0.03f, 0.2f, f2 - f1));
            return Opaque(c);
        });

        /// <summary>Écorce lisse gris-brun (arbres caducs, vieux bougainvillier) : lenticelles horizontales.</summary>
        public static Texture2D EcorceGrise => BuildKit.ProcTexture("Ecorce_Grise_Lisse", 512, 512, (u, v) =>
        {
            var c = Color.Lerp(new Color(0.3f, 0.28f, 0.25f), new Color(0.47f, 0.44f, 0.4f), Fbm(u, v, 6, 4, 4, 601));
            c *= 0.9f + 0.15f * Fbm(u, v, 48, 12, 2, 603);
            int lx = Mathf.FloorToInt(u * 40f), ly = Mathf.FloorToInt(v * 160f);
            if (Hh(lx, ly, 605) < 0.05f && Mathf.Repeat(u * 40f, 1f) > 0.3f) c *= 0.6f;
            return Opaque(c);
        });

        /// <summary>Stipe de palmier des Canaries : bases des palmes coupées en losanges, joints sombres.</summary>
        public static Texture2D Stipe => BuildKit.ProcTexture("Stipe_Palmier_Losanges", 512, 512, (u, v) =>
        {
            float a = Mathf.Repeat(u * 4f + v * 4f, 1f), b = Mathf.Repeat(u * 4f - v * 4f, 1f);
            float bord = Mathf.Min(Mathf.Min(a, 1f - a), Mathf.Min(b, 1f - b));
            var c = Color.Lerp(new Color(0.4f, 0.32f, 0.22f), new Color(0.62f, 0.52f, 0.38f), Lisse(0.03f, 0.3f, bord));
            c *= 0.85f + 0.25f * Fbm(u, v, 32, 32, 3, 701);
            if (bord < 0.035f) c *= 0.5f;
            return Opaque(c);
        });

        /// <summary>Feuille d'agave (u en travers, v le long) : bleu-gris pruineux, base plus sombre, épines brunes au bord et à la pointe.</summary>
        public static Texture2D Agave => BuildKit.ProcTexture("Feuille_Agave_Epines", 128, 512, (u, v) =>
        {
            float e = Mathf.Abs(u - 0.5f) * 2f;
            var c = Color.Lerp(new Color(0.34f, 0.46f, 0.44f), new Color(0.56f, 0.67f, 0.65f), Lisse(0f, 0.35f, v));
            c = Color.Lerp(c, new Color(0.64f, 0.72f, 0.68f), e * 0.3f);
            c *= 0.93f + 0.1f * Fbm(u, v, 4, 32, 2, 801);
            if (e > 0.88f)
            {
                c = Color.Lerp(c, new Color(0.55f, 0.5f, 0.32f), 0.5f);
                if (e > 0.93f && Mathf.Repeat(v * 18f, 1f) < 0.2f) c = new Color(0.26f, 0.19f, 0.12f);
            }
            c = Color.Lerp(c, new Color(0.25f, 0.18f, 0.12f), Lisse(0.92f, 0.97f, v));
            return Opaque(c);
        });

        public static Texture2D SolMaquis => BuildKit.ProcTexture("Sol_Maquis_Pente", 512, 512, (u, v) =>
        {
            float n = Mathf.PerlinNoise(u * 4f + 1.3f, v * 4f + 2.9f) * 0.7f + Mathf.PerlinNoise(u * 19f, v * 19f) * 0.3f;
            var c = Color.Lerp(new Color(0.36f, 0.31f, 0.23f), new Color(0.2f, 0.27f, 0.13f), Mathf.SmoothStep(0.3f, 0.6f, n));
            c *= 0.85f + 0.3f * Mathf.PerlinNoise(u * 90f, v * 90f);
            c.a = 1f;
            return c;
        });
    }

    /// <summary>Port d'un arbre : comment ses branches se divisent (voir Veg.Branche).</summary>
    public class Port
    {
        public int EnfantsMin = 2, EnfantsMax = 3;
        public float Angle = 35f;        // ouverture des branches filles (°)
        public float Montee = 0.3f;      // tendance des branches à se redresser vers la lumière
        public float Chute = 0f;         // retombée sous leur poids
        public float Sinuosite = 0.15f;  // branches tortueuses
        public float RatioL = 0.68f, RatioR = 0.62f;
        public float Depart = 0.45f;     // les filles partent entre Depart et le bout de la mère
        public float Evase = 0.6f;       // empattement au pied du tronc
        public bool Fleche = true;       // la dernière fille prolonge l'axe
        public float Bosses = 0.06f;     // irrégularité du bois
    }

    /// <summary>Arbres et plantes : ramification en tubes d'écorce, frondaison en cartes de feuillage.</summary>
    public static class Veg
    {
        static Vector3 Hasard()
        {
            Vector3 r;
            do r = new Vector3(BuildKit.R(-1f, 1f), BuildKit.R(-1f, 1f), BuildKit.R(-1f, 1f)); while (r.sqrMagnitude > 1f);
            return r;
        }

        /// <summary>Direction d écartée de angle degrés, dans le plan repéré par azimut (°) autour de d.</summary>
        public static Vector3 Devier(Vector3 d, float angle, float azimut)
        {
            d.Normalize();
            Vector3 perp = Vector3.Cross(d, Mathf.Abs(d.y) < 0.95f ? Vector3.up : Vector3.right).normalized;
            perp = Quaternion.AngleAxis(azimut, d) * perp;
            return Quaternion.AngleAxis(angle, perp) * d;
        }

        /// <summary>
        /// Branche (ou tronc si tronc = true) de start dans la direction dir, puis ses filles jusqu'à la profondeur depth.
        /// Les extrémités finales (rameaux) sont ajoutées à tips. Renvoie l'axe de la branche.
        /// </summary>
        public static List<Vector3> Branche(MeshKit.Vegetal bois, List<Vector3> tips, Vector3 start, Vector3 dir, float len, float r0, int depth, Port p, bool tronc = false)
        {
            int segs = Mathf.Clamp(Mathf.RoundToInt(len / 0.4f), 2, 12);
            var pts = new List<Vector3>(segs + 1);
            var radii = new List<float>(segs + 1);
            Vector3 pos = start, d = dir.normalized;
            for (int i = 0; i <= segs; i++)
            {
                float s = i / (float)segs;
                float r = Mathf.Lerp(r0, r0 * 0.62f, s);
                if (tronc) r *= 1f + p.Evase * Mathf.Exp(-s * len * 2.5f);
                pts.Add(pos);
                radii.Add(Mathf.Max(r, 0.012f));
                if (i < segs)
                {
                    d = (d + Hasard() * p.Sinuosite + Vector3.up * (p.Montee * 0.12f) + Vector3.down * (p.Chute * 0.12f)).normalized;
                    pos += d * (len / segs);
                }
            }
            bois.Tube(pts, radii, p.Bosses * (tronc ? 1.5f : 1f));
            if (depth <= 0)
            {
                tips?.Add(pos);
                return pts;
            }
            int n = BuildKit.RI(p.EnfantsMin, p.EnfantsMax + 1);
            float az0 = BuildKit.R(0f, 360f);
            for (int c = 0; c < n; c++)
            {
                bool fleche = p.Fleche && c == n - 1;
                float s = fleche ? 1f : BuildKit.R(p.Depart, 0.95f);
                int idx = Mathf.Clamp(Mathf.RoundToInt(s * segs), 1, segs);
                Vector3 bd = idx < segs ? (pts[idx + 1] - pts[idx]).normalized : d;
                float ang = fleche ? BuildKit.R(0f, p.Angle * 0.35f) : p.Angle * BuildKit.R(0.75f, 1.25f);
                Vector3 cd = Devier(bd, ang, az0 + c * 137.5f);
                float cl = len * p.RatioL * BuildKit.R(0.8f, 1.1f) * (fleche ? 1f : 0.9f);
                float cr = Mathf.Min(radii[idx] * (fleche ? 0.92f : 0.8f), r0 * p.RatioR);
                Branche(bois, tips, pts[idx], cd, cl, cr, depth - 1, p);
            }
            return pts;
        }

        /// <summary>Collider de tronc (capsule) : le visiteur bute sur l'arbre, pas sur ses branches.</summary>
        public static void ColliderTronc(Transform g, float r, float h)
        {
            var go = new GameObject("Collider_Tronc");
            go.transform.SetParent(g, false);
            go.transform.localPosition = new Vector3(0f, h * 0.5f, 0f);
            var c = go.AddComponent<CapsuleCollider>();
            c.radius = r;
            c.height = h;
            go.isStatic = true;
        }

        /// <summary>
        /// Frondaison d'un arbre : cartes extérieures (feuillage éclairé) et intérieures (teinte d'ombre),
        /// réunies en deux maillages. Les normales s'écartent du centre de la couronne entière (éclairage doux et global)
        /// ou d'un point propre à chaque carte (axe d'un cyprès).
        /// </summary>
        public class Frondaison
        {
            readonly List<Vector3>[] pts = { new List<Vector3>(), new List<Vector3>() };
            readonly List<Vector3>[] ctr = { new List<Vector3>(), new List<Vector3>() };
            readonly List<float>[] sz = { new List<float>(), new List<float>() };
            static readonly Vector3 Libre = new Vector3(float.NaN, 0f, 0f);

            public void Carte(Vector3 p, float s, bool interieur, Vector3? centre = null)
            {
                int k = interieur ? 1 : 0;
                pts[k].Add(p);
                sz[k].Add(s);
                ctr[k].Add(centre ?? Libre);
            }

            /// <summary>Grappe de n cartes dans un ellipsoïde (30 % à l'intérieur, à l'ombre).</summary>
            public void Grappe(Vector3 c, Vector3 radii, int n, float carte)
            {
                for (int i = 0; i < n; i++)
                {
                    bool interieur = BuildKit.Chance(0.3f);
                    Vector3 d = Hasard().normalized * (interieur ? BuildKit.R(0.1f, 0.55f) : BuildKit.R(0.6f, 1f));
                    Carte(c + Vector3.Scale(d, radii), carte * BuildKit.R(0.8f, 1.2f), interieur);
                }
            }

            public void Build(Transform parent, Material feuilles, Vector3? centre = null)
            {
                Vector3 m = Vector3.zero;
                int total = 0;
                foreach (var l in pts) foreach (var p in l) { m += p; total++; }
                if (total == 0) return;
                Vector3 c = centre ?? m / total - Vector3.up * 0.3f;
                for (int k = 0; k < 2; k++)
                {
                    if (pts[k].Count == 0) continue;
                    var cc = ctr[k].ToArray();
                    for (int i = 0; i < cc.Length; i++) if (float.IsNaN(cc[i].x)) cc[i] = c;
                    MeshKit.Cards(k == 0 ? "Feuillage" : "Feuillage_Ombre", parent, Vector3.zero, pts[k].ToArray(), sz[k].ToArray(), cc, c,
                                  k == 0 ? feuilles : Pal.Ombre(feuilles));
                }
            }
        }

        /// <summary>
        /// Couronne : n bouquets répartis dans un ellipsoïde (rayons radii, centre local c) ; bouquets intérieurs à l'ombre ;
        /// cœur opaque sombre (facultatif, pour les masses denses : haies, arbustes).
        /// </summary>
        public static void Couronne(Transform parent, Vector3 c, Vector3 radii, int n, float carte, Material feuilles, Material coeur, float coeurEchelle = 0.62f)
        {
            var f = new Frondaison();
            f.Grappe(c, radii, n + n / 2, carte);
            f.Build(parent, feuilles, c);
            if (coeur != null)
                BuildKit.Sph("Coeur", parent, c, radii * 2f * coeurEchelle * 0.6f, coeur);   // petit : caché par les cartes
        }

        /// <summary>Haie taillée feuillue entre a et b (cœur opaque + cartes en surface).</summary>
        public static void Haie(Transform parent, Vector3 a, Vector3 b, float h, float w, Material feuilles, Material coeur)
        {
            var g = BuildKit.Group("Haie_Feuillue", parent);
            BuildKit.Wall("Coeur_Haie", g, a, b, h * 0.92f, w * 0.85f, coeur);
            Vector3 d = b - a; d.y = 0f;
            float len = d.magnitude;
            Vector3 dir = d / Mathf.Max(len, 0.01f), side = new Vector3(-dir.z, 0f, dir.x);
            int n = Mathf.RoundToInt(len * h * 2.2f);
            var pts = new Vector3[n];
            var sz = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = BuildKit.R(0f, 1f);
                int face = BuildKit.RI(0, 3);
                float y = face == 2 ? h - 0.1f : BuildKit.R(0.2f, h - 0.15f);
                float sOff = face == 0 ? w * 0.45f : face == 1 ? -w * 0.45f : BuildKit.R(-w * 0.4f, w * 0.4f);
                pts[i] = Vector3.Lerp(a, b, t) + side * sOff + Vector3.up * y;
                sz[i] = BuildKit.R(0.6f, 0.9f);
            }
            MeshKit.Cards("Feuillage", g, Vector3.zero, pts, sz, (a + b) * 0.5f + Vector3.up * (h * 0.4f), feuilles);
        }

        /// <summary>Massif bas (géraniums, soucis, lavandes) couvrant un rectangle sx × sz à la hauteur y.</summary>
        public static void Massif(Transform parent, Vector3 c, float sx, float sz, float h, Material feuilles, float densite = 4f)
        {
            int n = Mathf.Max(4, Mathf.RoundToInt(sx * sz * densite));
            var pts = new Vector3[n];
            var s = new float[n];
            for (int i = 0; i < n; i++)
            {
                pts[i] = c + new Vector3(BuildKit.R(-sx * 0.5f, sx * 0.5f), BuildKit.R(h * 0.3f, h), BuildKit.R(-sz * 0.5f, sz * 0.5f));
                s[i] = BuildKit.R(0.45f, 0.7f);
            }
            MeshKit.Cards("Massif", parent, Vector3.zero, pts, s, c, feuilles);
        }

        /// <summary>Olivier : tronc court, tordu et crevassé, penché, qui se divise bas ; feuillage argenté en touffes (photos 01, 147).</summary>
        public static void Olivier(Transform parent, Vector3 pos)
        {
            var g = BuildKit.Group("Olivier", parent, pos, new Vector3(0f, BuildKit.R(0f, 360f), 0f));
            var bois = new MeshKit.Vegetal();
            var port = new Port { EnfantsMin = 2, EnfantsMax = 3, Angle = 42f, Montee = 0.3f, Sinuosite = 0.32f, RatioL = 0.72f, RatioR = 0.6f,
                                  Depart = 0.6f, Evase = 0.8f, Bosses = 0.14f };
            float r0 = BuildKit.R(0.22f, 0.3f);
            var tips = new List<Vector3>();
            Branche(bois, tips, new Vector3(0f, -0.2f, 0f), Devier(Vector3.up, BuildKit.R(5f, 18f), BuildKit.R(0f, 360f)), BuildKit.R(1.3f, 1.8f), r0, 3, port, true);
            bois.Build("Bois", g, Pal.EcorceOlivierTex);
            var fr = new Frondaison();
            foreach (var t in tips) fr.Grappe(t, new Vector3(0.95f, 0.6f, 0.95f) * BuildKit.R(0.8f, 1.2f), 8, 1.0f);
            fr.Build(g, Pal.Nuance(Pal.CarteOlivier, BuildKit.RI(0, 3)));
            ColliderTronc(g, r0, 2.5f);
        }
    }
}
