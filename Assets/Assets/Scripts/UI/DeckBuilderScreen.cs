using System;
using System.Collections.Generic;
using MangaStudio.Core;
using UnityEngine;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Sebelum stage 1: pilih 10 kartu karyawan.
    public class DeckBuilderScreen : ScreenBase
    {
        readonly Dictionary<Employee, Image> frames = new Dictionary<Employee, Image>();
        Text counter, summary;
        Button startButton;

        public void Build()
        {
            var title = UIFactory.Label(Root, "SUSUN DECK KARYAWAN", 56, Theme.TextLight, TextAnchor.MiddleCenter, true);
            UIFactory.Place(title, 0, 470, 1400, 80);

            counter = UIFactory.Label(Root, "", 32, Theme.Light);
            UIFactory.Place(counter, 0, 405, 1400, 44);

            // Grid 8 kolom x 2 baris
            var pool = App.Campaign.Pool;
            for (int i = 0; i < pool.Count; i++)
            {
                Employee e = pool[i];
                float x = (i % 8 - 3.5f) * 224f;
                float y = i < 8 ? 185f : -150f;

                var frame = UIFactory.Panel(Root, "Frame", Color.clear, true);
                UIFactory.Place(frame, x, y, CardViews.EmployeeWidth + 16, CardViews.EmployeeHeight + 16);
                var image = frame.GetComponent<Image>();
                image.raycastTarget = true;
                var button = frame.gameObject.AddComponent<Button>();
                button.transition = Selectable.Transition.None;
                button.onClick.AddListener(() =>
                {
                    App.Campaign.ToggleDeck(e);
                    Refresh();
                });

                var card = CardViews.EmployeeCard(frame, e);
                UIFactory.Place(card, 0, 0, CardViews.EmployeeWidth, CardViews.EmployeeHeight);
                frames[e] = image;
            }

            summary = UIFactory.Label(Root, "", 28, Theme.TextLight);
            UIFactory.Place(summary, 0, -355, 1500, 40);

            var back = UIFactory.Button(Root, "KEMBALI", 28, Theme.Dark, Theme.TextLight, App.ShowMainMenu);
            UIFactory.Place(back, -460, -440, 280, 80);

            var auto = UIFactory.Button(Root, "PILIH OTOMATIS", 28, Theme.CardAlt, Theme.TextLight, () =>
            {
                App.Campaign.AutoFillDeck();
                Refresh();
            });
            UIFactory.Place(auto, -100, -440, 340, 80);

            startButton = UIFactory.Button(Root, "LANJUT KE GACHA", 32, Theme.Accent, Theme.TextLight, App.ShowGacha);
            UIFactory.Place(startButton, 370, -440, 460, 90);

            Refresh();
        }

        void Refresh()
        {
            var deck = App.Campaign.Deck;
            foreach (var pair in frames)
                pair.Value.color = deck.Contains(pair.Key) ? Theme.Select : new Color(0, 0, 0, 0.15f);

            counter.text = "Klik kartu untuk memilih: " + deck.Count + " / " + GameData.DeckSize;

            string s = "";
            foreach (Role role in Enum.GetValues(typeof(Role)))
                s += role + ": " + deck.FindAll(e => e.Role == role).Count + "      ";
            summary.text = s;

            startButton.interactable = App.Campaign.IsDeckReady;
        }
    }
}
