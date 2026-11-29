using System;
using System.Collections;
using System.Collections.Generic;
using MangaStudio.Core;
using UnityEngine;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Awal hari: 4 kartu karyawan dibalik satu per satu
    public class DayStartOverlay : MonoBehaviour
    {
        public Text judul;
        public KartuKaryawanView[] kartu;     // 4 kartu
        public RectTransform[] penutup;       // 4 punggung kartu
        public Button tombolLanjut;

        GameManager game;
        Action onDone;

        public void Init(GameManager manager)
        {
            game = manager;
            tombolLanjut.onClick.AddListener(() =>
            {
                var action = onDone;
                if (action == null) return;
                onDone = null;
                gameObject.SetActive(false);
                action();
            });
        }

        public void Show(int day, List<Worker> workers, Action done)
        {
            onDone = done;
            gameObject.SetActive(true);
            judul.text = "HARI " + (day + 1);
            tombolLanjut.interactable = false;

            for (int i = 0; i < kartu.Length; i++)
            {
                kartu[i].Tampilkan(workers[i].Data, game.Foto(workers[i].Data));
                kartu[i].gameObject.SetActive(false);
                penutup[i].gameObject.SetActive(true);
                SetLebar(penutup[i], 1f);
            }
            StopAllCoroutines();
            StartCoroutine(Buka());
        }

        IEnumerator Buka()
        {
            yield return new WaitForSecondsRealtime(0.3f);
            for (int i = 0; i < kartu.Length; i++)
            {
                yield return Balik(penutup[i], 1f, 0f);
                penutup[i].gameObject.SetActive(false);
                var card = (RectTransform)kartu[i].transform;
                SetLebar(card, 0f);
                kartu[i].gameObject.SetActive(true);
                yield return Balik(card, 0f, 1f);
            }
            tombolLanjut.interactable = true;
        }

        // Skala X dihitung dari skala Y, jadi ukuran kartu bebas diatur di Scene
        static void SetLebar(RectTransform card, float amount)
        {
            card.localScale = new Vector3(card.localScale.y * amount, card.localScale.y, 1f);
        }

        static IEnumerator Balik(RectTransform card, float from, float to)
        {
            const float duration = 0.12f;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                SetLebar(card, Mathf.Lerp(from, to, t / duration));
                yield return null;
            }
            SetLebar(card, to);
        }
    }
}
