using MangaStudio.Core;
using UnityEngine;

namespace MangaStudio.UI
{
    // Tampilan kartu yang dipakai di beberapa layar.
    public static class CardViews
    {
        public const float EmployeeWidth = 200f;
        public const float EmployeeHeight = 300f;

        public static RectTransform EmployeeCard(Transform parent, Employee e)
        {
            var card = UIFactory.Panel(parent, "Card " + e.Name, Theme.Paper, true);
            card.sizeDelta = new Vector2(EmployeeWidth, EmployeeHeight);

            var photo = UIFactory.Panel(card, "Photo", Theme.Light, true);
            UIFactory.Place(photo, 0, 55, 170, 160);
            var face = UIFactory.Picture(photo, "Face", Art.Face(e));
            UIFactory.Place(face, 0, 0, 144, 144);

            var name = UIFactory.Label(card, e.Name, 28, Theme.Ink, TextAnchor.MiddleCenter, true);
            UIFactory.Place(name, 0, -47, 180, 36);

            var role = UIFactory.Panel(card, "Role", Theme.RoleColor(e.Role), true);
            UIFactory.Place(role, 0, -86, 170, 36);
            var roleText = UIFactory.Label(role, e.Role.ToString(), 22, Color.white, TextAnchor.MiddleCenter, true);
            UIFactory.Stretch(roleText.rectTransform);

            var skill = UIFactory.Label(card, "Skill", 18, Theme.Ink, TextAnchor.MiddleLeft);
            UIFactory.Place(skill, -52, -124, 60, 28);
            UIFactory.Pips(card, 26, -124, e.Skill, 3, 20, Theme.Warn);
            return card;
        }
    }
}
