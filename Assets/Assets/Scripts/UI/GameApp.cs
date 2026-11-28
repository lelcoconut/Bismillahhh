using System.Collections.Generic;
using MangaStudio.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Pasang script ini di SATU GameObject kosong. Seluruh UI dibuat otomatis saat Play.
    public class GameApp : MonoBehaviour
    {
        public Campaign Campaign { get; private set; }

        RectTransform canvasRoot;
        ScreenBase current;

        void Start()
        {
            CreateEventSystem();
            CreateCanvas();
            ShowMainMenu();
        }

        void CreateCanvas()
        {
            var go = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(transform, false);
            go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            canvasRoot = go.GetComponent<RectTransform>();
        }

        void CreateEventSystem()
        {
            if (EventSystem.current != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem));
            // Mendukung Input System baru maupun Input Manager lama
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            var module = go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            module.AssignDefaultActions();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
        }

        T Show<T>() where T : ScreenBase
        {
            if (current != null)
            {
                current.gameObject.SetActive(false);
                Destroy(current.gameObject);
            }
            var rt = UIFactory.Panel(canvasRoot, typeof(T).Name, Theme.Background);
            UIFactory.Stretch(rt);
            var screen = rt.gameObject.AddComponent<T>();
            screen.App = this;
            current = screen;
            return screen;
        }

        // ---------- Alur game ----------
        public void ShowMainMenu() { Show<MainMenuScreen>().Build(); }

        public void NewGame()
        {
            Campaign = new Campaign();
            Show<DeckBuilderScreen>().Build();
        }

        public void ShowGacha() { Show<GachaScreen>().Build(); }

        public void StartWeek(List<Employee> drawn)
        {
            Show<GameplayScreen>().Build(Campaign.StartWeek(drawn));
        }

        public void FinishWeek(WeekResult result)
        {
            string title = "Minggu " + (Campaign.WeekIndex + 1) + " - " + Campaign.CurrentWeek.Title;
            Campaign.CompleteWeek(result);
            Show<ResultScreen>().Build(title, result);
        }

        public void ShowFinal() { Show<FinalScreen>().Build(); }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }

    public abstract class ScreenBase : MonoBehaviour
    {
        public GameApp App;
        protected RectTransform Root { get { return (RectTransform)transform; } }
    }
}
