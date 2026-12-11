using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Ennejma
{
    /// <summary>
    /// Affichage correct de l'arabe avec le texte IMGUI / uGUI de Unity, qui ne lie pas les lettres
    /// et écrit tout de gauche à droite :
    ///  1. mise en forme : chaque lettre prend sa forme isolée, initiale, médiane ou finale
    ///     (formes de présentation Unicode FE70–FEFF), ligatures lam-alif ;
    ///  2. ordre visuel : algorithme bidirectionnel simplifié (niveaux 0/1/2) ; les mots français
    ///     et les nombres insérés dans une phrase arabe gardent leur sens de lecture, et inversement ;
    ///  3. balises de texte enrichi (&lt;b&gt;, &lt;color=…&gt;, &lt;size=…&gt;) conservées et réappariées ;
    ///  4. retour à la ligne calculé à la largeur réelle (le retour automatique d'IMGUI, appliqué
    ///     au texte déjà retourné, mettrait la première ligne en bas).
    /// À appeler uniquement à l'affichage : les données restent en arabe logique (ordre de saisie).
    /// </summary>
    public static class TexteArabe
    {
        // Formes : isolée, finale, initiale, médiane (0 = n'existe pas)
        static readonly Dictionary<char, char[]> Formes = new Dictionary<char, char[]>
        {
            { 'ء', new[] { 'ﺀ', '\0', '\0', '\0' } },
            { 'آ', new[] { 'ﺁ', 'ﺂ', '\0', '\0' } },
            { 'أ', new[] { 'ﺃ', 'ﺄ', '\0', '\0' } },
            { 'ؤ', new[] { 'ﺅ', 'ﺆ', '\0', '\0' } },
            { 'إ', new[] { 'ﺇ', 'ﺈ', '\0', '\0' } },
            { 'ئ', new[] { 'ﺉ', 'ﺊ', 'ﺋ', 'ﺌ' } },
            { 'ا', new[] { 'ﺍ', 'ﺎ', '\0', '\0' } },
            { 'ب', new[] { 'ﺏ', 'ﺐ', 'ﺑ', 'ﺒ' } },
            { 'ة', new[] { 'ﺓ', 'ﺔ', '\0', '\0' } },
            { 'ت', new[] { 'ﺕ', 'ﺖ', 'ﺗ', 'ﺘ' } },
            { 'ث', new[] { 'ﺙ', 'ﺚ', 'ﺛ', 'ﺜ' } },
            { 'ج', new[] { 'ﺝ', 'ﺞ', 'ﺟ', 'ﺠ' } },
            { 'ح', new[] { 'ﺡ', 'ﺢ', 'ﺣ', 'ﺤ' } },
            { 'خ', new[] { 'ﺥ', 'ﺦ', 'ﺧ', 'ﺨ' } },
            { 'د', new[] { 'ﺩ', 'ﺪ', '\0', '\0' } },
            { 'ذ', new[] { 'ﺫ', 'ﺬ', '\0', '\0' } },
            { 'ر', new[] { 'ﺭ', 'ﺮ', '\0', '\0' } },
            { 'ز', new[] { 'ﺯ', 'ﺰ', '\0', '\0' } },
            { 'س', new[] { 'ﺱ', 'ﺲ', 'ﺳ', 'ﺴ' } },
            { 'ش', new[] { 'ﺵ', 'ﺶ', 'ﺷ', 'ﺸ' } },
            { 'ص', new[] { 'ﺹ', 'ﺺ', 'ﺻ', 'ﺼ' } },
            { 'ض', new[] { 'ﺽ', 'ﺾ', 'ﺿ', 'ﻀ' } },
            { 'ط', new[] { 'ﻁ', 'ﻂ', 'ﻃ', 'ﻄ' } },
            { 'ظ', new[] { 'ﻅ', 'ﻆ', 'ﻇ', 'ﻈ' } },
            { 'ع', new[] { 'ﻉ', 'ﻊ', 'ﻋ', 'ﻌ' } },
            { 'غ', new[] { 'ﻍ', 'ﻎ', 'ﻏ', 'ﻐ' } },
            { 'ف', new[] { 'ﻑ', 'ﻒ', 'ﻓ', 'ﻔ' } },
            { 'ق', new[] { 'ﻕ', 'ﻖ', 'ﻗ', 'ﻘ' } },
            { 'ك', new[] { 'ﻙ', 'ﻚ', 'ﻛ', 'ﻜ' } },
            { 'ل', new[] { 'ﻝ', 'ﻞ', 'ﻟ', 'ﻠ' } },
            { 'م', new[] { 'ﻡ', 'ﻢ', 'ﻣ', 'ﻤ' } },
            { 'ن', new[] { 'ﻥ', 'ﻦ', 'ﻧ', 'ﻨ' } },
            { 'ه', new[] { 'ﻩ', 'ﻪ', 'ﻫ', 'ﻬ' } },
            { 'و', new[] { 'ﻭ', 'ﻮ', '\0', '\0' } },
            { 'ى', new[] { 'ﻯ', 'ﻰ', '\0', '\0' } },
            { 'ي', new[] { 'ﻱ', 'ﻲ', 'ﻳ', 'ﻴ' } },
            { 'ٱ', new[] { 'ﭐ', 'ﭑ', '\0', '\0' } },
            { 'پ', new[] { 'ﭖ', 'ﭗ', 'ﭘ', 'ﭙ' } },
            { 'چ', new[] { 'ﭺ', 'ﭻ', 'ﭼ', 'ﭽ' } },
            { 'ڤ', new[] { 'ﭪ', 'ﭫ', 'ﭬ', 'ﭭ' } },
            { 'گ', new[] { 'ﮒ', 'ﮓ', 'ﮔ', 'ﮕ' } },
            { 'ی', new[] { 'ﯼ', 'ﯽ', 'ﯾ', 'ﯿ' } },
        };

        // Lam + alif : ligature isolée, finale
        static readonly Dictionary<char, char[]> LamAlif = new Dictionary<char, char[]>
        {
            { 'آ', new[] { 'ﻵ', 'ﻶ' } },
            { 'أ', new[] { 'ﻷ', 'ﻸ' } },
            { 'إ', new[] { 'ﻹ', 'ﻺ' } },
            { 'ا', new[] { 'ﻻ', 'ﻼ' } },
        };

        const char Tatweel = 'ـ';

        static bool Diacritique(char c) => (c >= 'ً' && c <= 'ٟ') || c == 'ٰ' || (c >= 'ۖ' && c <= 'ۭ');
        static bool Lettre(char c) => Formes.ContainsKey(c) || c == Tatweel;
        /// <summary>La lettre se lie à la suivante (a une forme initiale).</summary>
        static bool LieApres(char c) => c == Tatweel || (Formes.TryGetValue(c, out var f) && f[2] != '\0');
        /// <summary>La lettre se lie à la précédente (a une forme finale).</summary>
        static bool LieAvant(char c) => c == Tatweel || (Formes.TryGetValue(c, out var f) && f[1] != '\0');

        static bool EstRtl(char c) =>
            (c >= '֐' && c <= 'ࣿ') || (c >= 'יִ' && c <= '﷿') || (c >= 'ﹰ' && c <= '﻿');

        /// <summary>Vrai si la chaîne contient de l'arabe (ou de l'hébreu).</summary>
        public static bool ContientArabe(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            foreach (char c in s) if (EstRtl(c)) return true;
            return false;
        }

        // ------------------------------------------------------------------ 1. Mise en forme (ordre logique)
        /// <summary>Remplace les lettres par leurs formes contextuelles, ordre logique inchangé.</summary>
        public static string Lier(string s)
        {
            if (!ContientArabe(s)) return s;
            var sb = new StringBuilder(s.Length);
            int n = s.Length;
            for (int i = 0; i < n; i++)
            {
                char c = s[i];
                if (!Formes.TryGetValue(c, out var f)) { sb.Append(c); continue; }

                // Voisins en sautant les signes diacritiques (transparents)
                int p = i - 1; while (p >= 0 && Diacritique(s[p])) p--;
                int q = i + 1; while (q < n && Diacritique(s[q])) q++;
                bool avant = p >= 0 && Lettre(s[p]) && LieApres(s[p]) && LieAvant(c);

                // Ligature lam-alif
                if (c == 'ل' && q < n && LamAlif.TryGetValue(s[q], out var lig))
                {
                    sb.Append(avant ? lig[1] : lig[0]);
                    for (int k = i + 1; k < q; k++) sb.Append(s[k]);   // diacritiques du lam
                    i = q;
                    continue;
                }

                bool apres = q < n && Lettre(s[q]) && LieAvant(s[q]) && LieApres(c);
                char forme = avant && apres && f[3] != '\0' ? f[3]
                           : avant && f[1] != '\0' ? f[1]
                           : apres && f[2] != '\0' ? f[2]
                           : f[0];
                sb.Append(forme);
            }
            return sb.ToString();
        }

        // ------------------------------------------------------------------ 2. Ordre visuel
        enum Classe { Gauche, Droite, Nombre, Neutre }

        struct Jeton
        {
            public string texte;
            public Classe classe;
            public bool balise;
            public int paire;    // indice du jeton apparié (balise), sinon -1
            public int niveau;
        }

        /// <summary>
        /// Texte prêt à afficher : lettres liées et ordre visuel, ligne par ligne.
        /// rtl : sens de base imposé (null = d'après le premier caractère fort de chaque ligne).
        /// </summary>
        public static string Affiche(string s, bool? rtl = null)
        {
            if (!ContientArabe(s)) return s;
            var lignes = s.Split('\n');
            for (int i = 0; i < lignes.Length; i++) lignes[i] = LigneVisuelle(Lier(lignes[i]), rtl);
            return string.Join("\n", lignes);
        }

        static List<Jeton> Decouper(string s)
        {
            var j = new List<Jeton>(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '<')
                {
                    int fin = s.IndexOf('>', i);
                    if (fin > i && EstBalise(s.Substring(i, fin - i + 1)))
                    {
                        j.Add(new Jeton { texte = s.Substring(i, fin - i + 1), classe = Classe.Neutre, balise = true, paire = -1 });
                        i = fin;
                        continue;
                    }
                }
                Classe k = EstRtl(c) ? Classe.Droite
                         : char.IsDigit(c) ? Classe.Nombre
                         : char.IsLetter(c) ? Classe.Gauche
                         : Classe.Neutre;
                // Les surrogates (émojis) restent groupés
                if (char.IsHighSurrogate(c) && i + 1 < s.Length)
                {
                    j.Add(new Jeton { texte = s.Substring(i, 2), classe = Classe.Neutre, paire = -1 });
                    i++;
                    continue;
                }
                j.Add(new Jeton { texte = c.ToString(), classe = k, paire = -1 });
            }
            return j;
        }

        static bool EstBalise(string t)
        {
            string n = t.TrimStart('<', '/').ToLowerInvariant();
            return n.StartsWith("b>") || n.StartsWith("i>") || n.StartsWith("color") || n.StartsWith("size") || n.StartsWith("material") || n.StartsWith("quad");
        }

        static string NomBalise(string t)
        {
            string n = t.Trim('<', '>', '/');
            int k = n.IndexOfAny(new[] { '=', ' ' });
            return (k >= 0 ? n.Substring(0, k) : n).ToLowerInvariant();
        }

        static string LigneVisuelle(string s, bool? rtl)
        {
            var j = Decouper(s);
            int n = j.Count;
            if (n == 0) return s;

            // Appariement des balises (ordre logique)
            var pile = new List<int>();
            for (int i = 0; i < n; i++)
            {
                if (!j[i].balise) continue;
                if (j[i].texte.StartsWith("</"))
                {
                    string nom = NomBalise(j[i].texte);
                    for (int k = pile.Count - 1; k >= 0; k--)
                        if (NomBalise(j[pile[k]].texte) == nom)
                        {
                            var a = j[pile[k]]; a.paire = i; j[pile[k]] = a;
                            var b = j[i]; b.paire = pile[k]; j[i] = b;
                            pile.RemoveAt(k);
                            break;
                        }
                }
                else pile.Add(i);
            }

            // Sens de base : premier caractère fort (lettre)
            bool baseRtl = rtl ?? false;
            if (!rtl.HasValue)
                foreach (var t in j)
                    if (t.classe == Classe.Droite) { baseRtl = true; break; }
                    else if (t.classe == Classe.Gauche) { baseRtl = false; break; }

            // Nombres : sens du dernier caractère fort qui précède (règle W2/W7 simplifiée)
            var sens = new bool?[n];   // vrai = droite à gauche, pour la résolution des neutres
            bool dernier = baseRtl;
            for (int i = 0; i < n; i++)
            {
                if (j[i].classe == Classe.Droite) { dernier = true; sens[i] = true; }
                else if (j[i].classe == Classe.Gauche) { dernier = false; sens[i] = false; }
                else if (j[i].classe == Classe.Nombre) sens[i] = dernier;
            }

            // Neutres : sens des voisins forts s'ils concordent, sinon sens de base
            for (int i = 0; i < n; i++)
            {
                if (sens[i].HasValue) continue;
                int d = i;
                while (d < n && !sens[d].HasValue) d++;
                bool av = i > 0 ? sens[i - 1].Value : baseRtl;
                bool ap = d < n ? sens[d].Value : baseRtl;
                bool r = av == ap ? av : baseRtl;
                for (int k = i; k < d; k++) sens[k] = r;
                i = d - 1;
            }

            // Niveaux d'imbrication
            int max = 0;
            for (int i = 0; i < n; i++)
            {
                var t = j[i];
                bool r = sens[i].Value;
                if (!baseRtl) t.niveau = t.classe == Classe.Nombre ? (r ? 2 : 0) : (r ? 1 : 0);
                else t.niveau = t.classe == Classe.Nombre ? 2 : (r ? 1 : 2);
                if (r && !t.balise && t.classe == Classe.Neutre) t.texte = Miroir(t.texte);
                j[i] = t;
                max = Mathf.Max(max, t.niveau);
            }

            // Réordonnancement : du niveau max à 1, on retourne chaque suite de niveau ≥ k
            var ordre = new List<int>(n);
            for (int i = 0; i < n; i++) ordre.Add(i);
            for (int k = max; k >= 1; k--)
            {
                int i = 0;
                while (i < n)
                {
                    if (j[ordre[i]].niveau < k) { i++; continue; }
                    int d = i;
                    while (d < n && j[ordre[d]].niveau >= k) d++;
                    ordre.Reverse(i, d - i);
                    i = d;
                }
            }

            // Balises : si la fermante passe devant l'ouvrante, on échange leurs textes
            var pos = new int[n];
            for (int v = 0; v < n; v++) pos[ordre[v]] = v;
            var textes = new string[n];
            for (int i = 0; i < n; i++) textes[i] = j[i].texte;
            for (int i = 0; i < n; i++)
            {
                if (!j[i].balise || j[i].paire < 0 || j[i].texte.StartsWith("</")) continue;
                int c = j[i].paire;
                if (pos[c] < pos[i]) { textes[i] = j[c].texte; textes[c] = j[i].texte; }
            }

            var sb = new StringBuilder(s.Length);
            foreach (int idx in ordre) sb.Append(textes[idx]);
            return sb.ToString();
        }

        static string Miroir(string t)
        {
            switch (t)
            {
                case "(": return ")";
                case ")": return "(";
                case "[": return "]";
                case "]": return "[";
                case "{": return "}";
                case "}": return "{";
                case "«": return "»";
                case "»": return "«";
                default: return t;
            }
        }

        // ------------------------------------------------------------------ 3. Paragraphes (retour à la ligne)
        /// <summary>
        /// Paragraphe arabe coupé en lignes de largeur max (pixels) selon style, chaque ligne en ordre visuel.
        /// Le retour automatique du style doit être désactivé à l'affichage (les lignes sont déjà coupées).
        /// </summary>
        public static string Paragraphe(string texte, GUIStyle style, float largeur, bool rtl = true)
        {
            if (!ContientArabe(texte) || style == null || largeur <= 1f) return Affiche(texte, rtl);
            var mesure = new GUIStyle(style) { wordWrap = false };
            var sortie = new StringBuilder();
            foreach (var para in texte.Split('\n'))
            {
                var mots = para.Split(' ');
                var ligne = new StringBuilder();
                foreach (var mot in mots)
                {
                    string essai = ligne.Length == 0 ? mot : ligne + " " + mot;
                    if (ligne.Length > 0 && mesure.CalcSize(new GUIContent(Affiche(essai, rtl))).x > largeur)
                    {
                        sortie.Append(Affiche(ligne.ToString(), rtl)).Append('\n');
                        ligne.Length = 0;
                        ligne.Append(mot);
                    }
                    else
                    {
                        ligne.Length = 0;
                        ligne.Append(essai);
                    }
                }
                sortie.Append(Affiche(ligne.ToString(), rtl)).Append('\n');
            }
            if (sortie.Length > 0) sortie.Length--;
            return sortie.ToString();
        }

        /// <summary>
        /// Équivalent de GUILayout.Label pour un paragraphe arabe : aligné à droite, coupé à la largeur
        /// réellement attribuée par la mise en page.
        /// </summary>
        public static void Label(string texte, GUIStyle style, params GUILayoutOption[] options)
        {
            var st = new GUIStyle(style) { wordWrap = true, richText = true, alignment = TextAnchor.UpperRight };
            // Hauteur estimée sur le texte lié (même nombre de mots, coupure proche)
            Rect r = GUILayoutUtility.GetRect(new GUIContent(Affiche(texte, true)), st, options);
            if (r.width <= 1f) return;
            var dessin = new GUIStyle(st) { wordWrap = false };
            GUI.Label(r, Paragraphe(texte, dessin, r.width - st.padding.horizontal, true), dessin);
        }
    }
}
