using System;
using System.Collections.Generic;

namespace MangaStudio.Core
{
    // Progres dari stage pertama sampai terakhir: deck, uang, bintang.
    public class Campaign
    {
        public readonly List<Employee> Pool = GameData.CreateEmployeePool();
        public readonly List<Week> Weeks = GameData.CreateWeeks();
        public readonly List<Employee> Deck = new List<Employee>();
        public readonly Random Rng;

        public int WeekIndex { get; private set; }
        public int Money { get; private set; }
        public int Stars { get; private set; }

        public Campaign() : this(new Random()) { }
        public Campaign(Random rng) { Rng = rng; }

        public bool IsFinished { get { return WeekIndex >= Weeks.Count; } }
        public Week CurrentWeek { get { return Weeks[Math.Min(WeekIndex, Weeks.Count - 1)]; } }
        public bool IsDeckReady { get { return Deck.Count == GameData.DeckSize; } }

        // Pilih / batal pilih kartu. Return false kalau deck sudah penuh.
        public bool ToggleDeck(Employee e)
        {
            if (Deck.Remove(e)) return true;
            if (Deck.Count >= GameData.DeckSize) return false;
            Deck.Add(e);
            return true;
        }

        // Isi deck otomatis secara bergiliran per speciality supaya seimbang.
        public void AutoFillDeck()
        {
            int roleCount = Enum.GetValues(typeof(Role)).Length;
            while (Deck.Count < GameData.DeckSize)
            {
                Employee pick = null;
                int bestHave = int.MaxValue;
                for (int r = 0; r < roleCount; r++)
                {
                    int have = Deck.FindAll(d => d.Role == (Role)r).Count;
                    var candidate = Pool.Find(p => p.Role == (Role)r && !Deck.Contains(p));
                    if (candidate != null && have < bestHave)
                    {
                        pick = candidate;
                        bestHave = have;
                    }
                }
                if (pick == null) break;
                Deck.Add(pick);
            }
        }

        // Gacha seperti poker: kocok deck, ambil kartu teratas (tidak mungkin dobel).
        public List<Employee> DrawEmployees()
        {
            if (!IsDeckReady) throw new InvalidOperationException("Deck belum berisi 10 kartu");
            var shuffled = new List<Employee>(Deck);
            Shuffle(shuffled, Rng);
            return shuffled.GetRange(0, GameData.DrawCount);
        }

        public WeekSession StartWeek(IList<Employee> drawn)
        {
            return new WeekSession(CurrentWeek, drawn, Rng);
        }

        // Uang dan bintang hanya disimpan kalau minggu berhasil.
        public void CompleteWeek(WeekResult result)
        {
            if (!result.Success || IsFinished) return;
            Money += result.Income;
            Stars += result.Stars;
            WeekIndex++;
        }

        public static void Shuffle<T>(IList<T> list, Random rng)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                T tmp = list[i];
                list[i] = list[j];
                list[j] = tmp;
            }
        }
    }
}
