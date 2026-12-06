using System;
using MangaStudio.Core;
using UnityEngine;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Layar pilih 10 kartu karyawan
    public class DeckScreen : MonoBehaviour
    {
        public KartuKaryawanView[] kartu;
        public Text penghitung;
        public Text ringkasan;
        public Button tombolKosongkan;
        public Button tombolOtomatis;
        public Button tombolMulai;
        public Button tombolMenu;

        GameManager game;

        public void Init(GameManager manager)
        {
            game = manager;
            for (int i = 0; i < kartu.Length; i++)
            {
                int index = i;
                kartu[i].tombol.onClick.AddListener(() =>
                {
                    if (index >= game.Selection.Pool.Count) return;
                    game.Selection.Toggle(game.Selection.Pool[index]);
                    Refresh();
                });
            }
            tombolKosongkan.onClick.AddListener(() => { game.Selection.Deck.Clear(); Refresh(); });
            tombolOtomatis.onClick.AddListener(() => { game.Selection.AutoFill(); Refresh(); });
            tombolMulai.onClick.AddListener(game.StartGame);
            tombolMenu.onClick.AddListener(game.BackToMenu);
        }

        public void Open()
        {
            gameObject.SetActive(true);
            var pool = game.Selection.Pool;
            for (int i = 0; i < kartu.Length; i++)
            {
                kartu[i].gameObject.SetActive(i < pool.Count);
                if (i < pool.Count) kartu[i].Tampilkan(pool[i], game.Foto(pool[i]));
            }
            if (pool.Count > kartu.Length)
                Debug.LogWarning("Karyawan lebih banyak daripada slot kartu. Duplikat kartu di Layar_PilihKaryawan lalu masukkan ke daftar Kartu.");
            tombolMenu.gameObject.SetActive(game.HasMenuScene);
            Refresh();
        }

        void Refresh()
        {
            var pool = game.Selection.Pool;
            var deck = game.Selection.Deck;
            for (int i = 0; i < kartu.Length && i < pool.Count; i++)
                kartu[i].bingkai.color = deck.Contains(pool[i]) ? Theme.Select : new Color(0, 0, 0, 0.15f);

            penghitung.text = "Klik kartu untuk memilih: " + deck.Count + " / " + GameData.DeckSize;

            string s = "";
            foreach (Role r in Enum.GetValues(typeof(Role)))
                s += RoleInfo.Name(r) + ": " + deck.FindAll(e => e.Role == r).Count + "      ";
            ringkasan.text = s;

            tombolMulai.interactable = game.Selection.IsReady;
        }
    }
}
