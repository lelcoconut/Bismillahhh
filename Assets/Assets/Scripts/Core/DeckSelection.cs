using System;
using System.Collections.Generic;

namespace MangaStudio.Core
{
    // Pilihan 10 kartu karyawan yang dibawa pemain.
    public class DeckSelection
    {
        public readonly List<Employee> Pool;
        public readonly List<Employee> Deck = new List<Employee>();

        public DeckSelection(List<Employee> pool) { Pool = pool; }

        public bool IsReady { get { return Deck.Count == GameData.DeckSize; } }

        // Pilih / batal pilih. Return false kalau deck sudah penuh.
        public bool Toggle(Employee e)
        {
            if (Deck.Remove(e)) return true;
            if (Deck.Count >= GameData.DeckSize) return false;
            Deck.Add(e);
            return true;
        }

        // Lengkapi deck secara bergiliran per speciality supaya seimbang.
        public void AutoFill()
        {
            var specialities = (Speciality[])Enum.GetValues(typeof(Speciality));
            while (Deck.Count < GameData.DeckSize)
            {
                Employee pick = null;
                int fewest = int.MaxValue;
                foreach (var s in specialities)
                {
                    int have = Deck.FindAll(d => d.Speciality == s).Count;
                    var candidate = Pool.Find(p => p.Speciality == s && !Deck.Contains(p));
                    if (candidate != null && have < fewest)
                    {
                        pick = candidate;
                        fewest = have;
                    }
                }
                if (pick == null) break;
                Deck.Add(pick);
            }
        }
    }
}
