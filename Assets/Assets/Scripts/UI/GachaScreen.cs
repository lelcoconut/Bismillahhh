using System.Collections;
using System.Collections.Generic;
using MangaStudio.Core;
using UnityEngine;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Gacha mingguan: 4 kartu dibagikan tertutup lalu dibalik satu per satu.
    public class GachaScreen : ScreenBase
    {
        public void Build()
        {
            var campaign = App.Campaign;
            var week = campaign.CurrentWeek;
            var drawn = campaign.DrawEmployees();

            var title = UIFactory.Label(Root,
                "MINGGU " + (campaign.WeekIndex + 1) + " / " + campaign.Weeks.Count + " - " + week.Title,
                56, Theme.TextLight, TextAnchor.MiddleCenter, true);
            UIFactory.Place(title, 0, 420, 1600, 80);

            var need = UIFactory.Label(Root, Describe(week), 30, Theme.Light);
            UIFactory.Place(need, 0, 340, 1600, 80);

            var backs = new List<RectTransform>();
            for (int i = 0; i < drawn.Count; i++)
            {
                var back = UIFactory.Panel(Root, "CardBack", Theme.Card, true);
                UIFactory.Place(back, (i - (drawn.Count - 1) / 2f) * 330f, 0, CardViews.EmployeeWidth, CardViews.EmployeeHeight);
                back.localScale = Vector3.one * 1.35f;
                var mark = UIFactory.Label(back, "?", 110, Theme.TextLight, TextAnchor.MiddleCenter, true);
                UIFactory.Stretch(mark.rectTransform);
                backs.Add(back);
            }

            var start = UIFactory.Button(Root, "MULAI BEKERJA", 36, Theme.Accent, Theme.TextLight,
                                         () => App.StartWeek(drawn));
            UIFactory.Place(start, 0, -390, 480, 100);
            start.interactable = false;

            StartCoroutine(Reveal(drawn, backs, start));
        }

        static string Describe(Week week)
        {
            var count = new int[4];
            foreach (var t in week.Tasks) count[(int)t.Role]++;
            string s = week.Tasks.Length + " tugas dalam " + GameData.Days + " hari\n";
            for (int i = 0; i < count.Length; i++) s += (Role)i + ": " + count[i] + "      ";
            return s;
        }

        IEnumerator Reveal(List<Employee> drawn, List<RectTransform> backs, Button start)
        {
            yield return new WaitForSecondsRealtime(0.5f);
            for (int i = 0; i < drawn.Count; i++)
            {
                var back = backs[i];
                yield return Flip(back, 1f, 0f);

                var card = CardViews.EmployeeCard(Root, drawn[i]);
                UIFactory.Place(card, back.anchoredPosition.x, back.anchoredPosition.y,
                                CardViews.EmployeeWidth, CardViews.EmployeeHeight);
                back.gameObject.SetActive(false);

                yield return Flip(card, 0f, 1f);
                yield return new WaitForSecondsRealtime(0.15f);
            }
            start.interactable = true;
        }

        static IEnumerator Flip(RectTransform card, float from, float to)
        {
            const float duration = 0.15f;
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                card.localScale = new Vector3(Mathf.Lerp(from, to, t / duration) * 1.35f, 1.35f, 1f);
                yield return null;
            }
            card.localScale = new Vector3(to * 1.35f, 1.35f, 1f);
        }
    }
}
