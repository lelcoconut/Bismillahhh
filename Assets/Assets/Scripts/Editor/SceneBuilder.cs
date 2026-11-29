using System.Collections.Generic;
using System.IO;
using MangaStudio.Core;
using MangaStudio.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MangaStudio.EditorTools
{
    // Dipastikan memakai GameManager milik game ini, walau project punya script lain bernama sama
    using GameManager = MangaStudio.UI.GameManager;

    // Menu "Manga Studio > Buat Scene Game": membuat scene, prefab, dan placeholder.
    // Hasilnya objek Unity biasa yang bisa digeser dan diedit. Cukup dijalankan sekali.
    public static class SceneBuilder
    {
        const string ScenePath = "Assets/Scenes/Gameplay.unity";
        const string PrefabFolder = "Assets/Prefabs";

        static Sprite kotak, spriteMeja, spriteKursi, spriteGaris, spriteKartuTugas, spriteLatar;
        static readonly List<Sprite> foto = new List<Sprite>();
        static List<Employee> pool;

        [MenuItem("Manga Studio/Buat Scene Game")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("Stop dulu", "Matikan Play sebelum membuat scene.", "OK");
                return;
            }
            if (File.Exists(ScenePath) && !EditorUtility.DisplayDialog("Buat ulang scene?",
                    "Scene Gameplay dan prefab sudah ada. Perubahan yang kamu buat di sana akan DITIMPA. " +
                    "Gambar PNG tetap aman.", "Timpa", "Batal"))
                return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory(PrefabFolder);
            AssetDatabase.Refresh();
            LoadArt();

            var camera = Camera.main;
            if (camera != null)
            {
                camera.orthographic = true;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = Theme.Background;
            }

            var prefabKaryawan = SavePrefab(BuildEmployeeCard(), "KartuKaryawan");
            var prefabTugas = SavePrefab(BuildTaskCard(), "KartuTugas");
            var prefabMeja = SavePrefab(BuildDesk(), "Meja");

            var canvas = BuildCanvas();
            BuildEventSystem();

            var deck = BuildDeckScreen(canvas, prefabKaryawan);
            var gameplay = BuildGameplayScreen(canvas, prefabTugas, prefabMeja);
            var dayStart = BuildDayStart(canvas, prefabKaryawan);
            var report = BuildDayReport(canvas);
            var result = BuildResult(canvas);

            var manager = new GameObject("GameManager").AddComponent<GameManager>();
            FillContent(manager);
            manager.layarPilih = deck;
            manager.layarKerja = gameplay;
            manager.layarHariBaru = dayStart;
            manager.layarHasilHari = report;
            manager.layarPeringkat = result;

            // Saat diedit yang tampil layar kerja. Layar lain bisa diaktifkan lewat Hierarchy.
            deck.gameObject.SetActive(false);
            dayStart.gameObject.SetActive(false);
            report.gameObject.SetActive(false);
            result.gameObject.SetActive(false);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuild();
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = manager.gameObject;
            Debug.Log("Scene game dibuat di " + ScenePath + ". Tekan Play.");
        }

        // ---------- Aset dan data ----------
        static void LoadArt()
        {
            kotak = PlaceholderArt.Kotak("kotak");
            spriteKartuTugas = PlaceholderArt.Kotak("kartu_tugas");
            spriteLatar = PlaceholderArt.Latar();
            spriteMeja = PlaceholderArt.Meja();
            spriteKursi = PlaceholderArt.Kursi();
            spriteGaris = PlaceholderArt.Garis();
            pool = GameData.CreateEmployeePool();
            foto.Clear();
            foreach (var e in pool) foto.Add(PlaceholderArt.Foto(e.Id, e.Name, e.Role));
        }

        static void FillContent(GameManager manager)
        {
            manager.karyawan = new List<DataKaryawan>();
            foreach (var e in pool)
                manager.karyawan.Add(new DataKaryawan { nama = e.Name, role = e.Role, foto = foto[e.Id] });
            manager.tugas = new List<DataTugas>();
            foreach (var t in GameData.CreateTaskTemplates())
                manager.tugas.Add(new DataTugas { judul = t.Title, role = t.Role, jamKerja = t.Hours });
        }

        static void AddToBuild()
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (scenes.Exists(s => s.path == ScenePath)) return;
            scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        static GameObject SavePrefab(GameObject temp, string name)
        {
            var prefab = PrefabUtility.SaveAsPrefabAsset(temp, PrefabFolder + "/" + name + ".prefab");
            Object.DestroyImmediate(temp);
            return prefab;
        }

        // Buat salinan prefab di scene lalu atur posisinya
        static GameObject Spawn(GameObject prefab, Transform parent, string name, float x, float y,
                                float anchorY = 0.5f, float scale = 1f)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.name = name;
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, anchorY);
            rt.anchoredPosition = new Vector2(x, y);
            rt.localScale = new Vector3(scale, scale, 1f);
            Record(go);
            Record(rt);
            return go;
        }

        // Wajib untuk perubahan lewat script pada salinan prefab, supaya ikut tersimpan
        static void Record(Object target) { PrefabUtility.RecordPrefabInstancePropertyModifications(target); }

        // ---------- Elemen dasar ----------
        static RectTransform Empty(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            if (parent != null) go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        static Image Box(Transform parent, string name, Color color, bool rounded = true)
        {
            var img = Empty(parent, name).gameObject.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            if (rounded)
            {
                img.sprite = kotak;
                img.type = Image.Type.Sliced;
            }
            return img;
        }

        static Image Picture(Transform parent, string name, Sprite sprite)
        {
            var img = Empty(parent, name).gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.raycastTarget = false;
            return img;
        }

        static Text Label(Transform parent, string name, string text, int size, Color color,
                          bool bold = false, TextAnchor align = TextAnchor.MiddleCenter)
        {
            var t = Empty(parent, name).gameObject.AddComponent<Text>();
#if UNITY_2022_2_OR_NEWER
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
#endif
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        static Button Btn(Transform parent, string name, string text, int size, Color background)
        {
            var img = Box(parent, name, background);
            img.raycastTarget = true;
            var button = img.gameObject.AddComponent<Button>();
            button.targetGraphic = img;
            var label = Label(img.transform, "Teks", text, size, Theme.TextLight, true);
            Stretch(label.rectTransform);
            return button;
        }

        static T Place<T>(T c, float x, float y, float w, float h, float ax = 0.5f, float ay = 0.5f) where T : Component
        {
            var rt = (RectTransform)c.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(ax, ay);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
            return c;
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        // Progress bar; isinya diatur lewat anchorMax.x
        static Image Bar(Transform parent, string name, float x, float y, float w, float h, Color color)
        {
            var back = Place(Box(parent, name, Theme.Ink, false), x, y, w, h);
            var fill = Box(back.transform, "Isi", color, false);
            Stretch(fill.rectTransform);
            fill.rectTransform.anchorMax = new Vector2(0f, 1f);
            return fill;
        }

        static RectTransform ScreenRoot(Transform canvas, string name, Color color, bool blockClicks)
        {
            var img = Box(canvas, name, color, false);
            img.raycastTarget = blockClicks;
            Stretch(img.rectTransform);
            return img.rectTransform;
        }

        static RectTransform BuildCanvas()
        {
            var go = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            return (RectTransform)go.transform;
        }

        static void BuildEventSystem()
        {
            var go = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
        }

        // ---------- Prefab ----------
        static GameObject BuildEmployeeCard()
        {
            var frame = Place(Box(null, "KartuKaryawan", Color.clear), 0, 0, 216, 316);
            frame.raycastTarget = true;
            var view = frame.gameObject.AddComponent<KartuKaryawanView>();
            view.bingkai = frame;
            view.tombol = frame.gameObject.AddComponent<Button>();
            view.tombol.transition = Selectable.Transition.None;

            var card = Place(Box(frame.transform, "Kartu", Theme.Paper), 0, 0, 200, 300);
            var photoBack = Place(Box(card.transform, "LatarFoto", Theme.Light), 0, 45, 170, 180);
            view.foto = Place(Picture(photoBack.transform, "Foto", foto[0]), 0, 0, 160, 160);
            view.nama = Place(Label(card.transform, "Nama", "Nama", 28, Theme.Ink, true), 0, -70, 180, 36);
            view.latarRole = Place(Box(card.transform, "LatarRole", Theme.RoleColor(Role.Penulis)), 0, -115, 170, 40);
            view.role = Label(view.latarRole.transform, "Role", "Penulis", 22, Color.white, true);
            Stretch(view.role.rectTransform);
            return frame.gameObject;
        }

        static GameObject BuildTaskCard()
        {
            var card = Place(Box(null, "KartuTugas", Theme.Card), 0, 0, 250, 330);
            card.sprite = spriteKartuTugas;
            card.raycastTarget = true;
            var view = card.gameObject.AddComponent<KartuTugasView>();
            view.grup = card.gameObject.AddComponent<CanvasGroup>();

            view.pitaRole = Place(Box(card.transform, "PitaRole", Theme.RoleColor(Role.Penulis)), 0, 132, 226, 46);
            view.role = Label(view.pitaRole.transform, "Role", "PENULIS", 26, Color.white, true);
            Stretch(view.role.rectTransform);
            view.judul = Place(Label(card.transform, "Judul", "Tulis Naskah", 30, Theme.TextLight, true), 0, 68, 220, 72);
            view.tersimpan = Place(Label(card.transform, "Tersimpan", "", 22, Theme.Warn, true), 0, 16, 220, 28);
            view.info = Place(Label(card.transform, "Info", "7 jam kerja", 24, Theme.Light), 0, -35, 220, 80);
            Place(Label(card.transform, "Petunjuk", "Seret ke karyawan", 20, Theme.Light), 0, -125, 220, 30);
            return card.gameObject;
        }

        static GameObject BuildDesk()
        {
            var root = Place(Box(null, "Meja", Color.clear, false), 0, 0, 270, 310);
            var view = root.gameObject.AddComponent<DeskView>();
            view.bidangKlik = root;

            Place(Picture(root.transform, "Kursi", spriteKursi), 0, 20, 96, 128);
            view.wajah = Place(Picture(root.transform, "Wajah", foto[0]), 0, 52, 96, 96);
            Place(Picture(root.transform, "GambarMeja", spriteMeja), 0, -40, 192, 128);
            view.papanNama = Place(Box(root.transform, "PapanNama", Theme.RoleColor(Role.Penulis)), 0, 132, 250, 34);
            view.nama = Label(view.papanNama.transform, "Nama", "Nama - Role", 21, Color.white, true);
            Stretch(view.nama.rectTransform);
            view.isiBar = Bar(root.transform, "Bar", 0, 104, 220, 12, Theme.Good);
            view.bar = view.isiBar.transform.parent.gameObject;
            view.bar.SetActive(false);
            view.status = Place(Label(root.transform, "Status", "Menganggur", 20, Theme.Warn, true), 0, -125, 270, 30);
            view.garis = Box(root.transform, "Garis", Color.clear);
            view.garis.sprite = spriteGaris;
            Stretch(view.garis.rectTransform);
            return root.gameObject;
        }

        // ---------- Layar ----------
        static DeckScreen BuildDeckScreen(Transform canvas, GameObject cardPrefab)
        {
            var root = ScreenRoot(canvas, "Layar_PilihKaryawan", Theme.Background, false);
            var view = root.gameObject.AddComponent<DeckScreen>();

            Place(Label(root, "Judul", "PILIH KARYAWAN", 56, Theme.TextLight, true), 0, 470, 1400, 80);
            view.penghitung = Place(Label(root, "Penghitung", "Klik kartu untuk memilih", 32, Theme.Light), 0, 405, 1400, 44);

            view.kartu = new KartuKaryawanView[pool.Count];
            for (int i = 0; i < pool.Count; i++)
            {
                var go = Spawn(cardPrefab, root, "Kartu_" + pool[i].Name,
                               (i % 8 - 3.5f) * 224f, i < 8 ? 185f : -150f);
                view.kartu[i] = go.GetComponent<KartuKaryawanView>();
                Preview(view.kartu[i], pool[i]);
            }

            view.ringkasan = Place(Label(root, "Ringkasan", "", 28, Theme.TextLight), 0, -355, 1500, 40);
            view.tombolKosongkan = Place(Btn(root, "TombolKosongkan", "KOSONGKAN", 28, Theme.Dark), -460, -440, 280, 80);
            view.tombolOtomatis = Place(Btn(root, "TombolOtomatis", "PILIH OTOMATIS", 28, Theme.CardAlt), -100, -440, 340, 80);
            view.tombolMulai = Place(Btn(root, "TombolMulai", "MULAI PRODUKSI", 32, Theme.Accent), 370, -440, 460, 90);
            view.tombolMenu = Place(Btn(root, "TombolMenu", "MENU", 24, Theme.Dark), -24, -24, 130, 56, 1f, 1f);
            return view;
        }

        static void Preview(KartuKaryawanView card, Employee e)
        {
            card.Tampilkan(e, foto[e.Id]);
            Record(card.foto);
            Record(card.nama);
            Record(card.role);
            Record(card.latarRole);
        }

        static GameplayScreen BuildGameplayScreen(Transform canvas, GameObject cardPrefab, GameObject deskPrefab)
        {
            var root = ScreenRoot(canvas, "Layar_Kerja", Theme.Background, false);
            var view = root.gameObject.AddComponent<GameplayScreen>();

            var background = Box(root, "Latar", Color.white, false);
            background.sprite = spriteLatar;
            Stretch(background.rectTransform);

            // Meja: urutan array menentukan kursi karyawan (4 pertama terisi)
            var desks = Empty(root, "Meja");
            Stretch(desks);
            var boss = Place(Picture(desks, "MejaBos", spriteMeja), -480, 20, 192, 128);
            boss.rectTransform.localEulerAngles = new Vector3(0, 0, 90);
            Vector2[] positions =
            {
                new Vector2(90, 190), new Vector2(410, 190), new Vector2(-230, -140),
                new Vector2(90, -140), new Vector2(-230, 190), new Vector2(410, -140)
            };
            view.meja = new DeskView[positions.Length];
            var sample = new[] { pool[0], pool[4], pool[8], pool[12] };
            for (int i = 0; i < positions.Length; i++)
            {
                var go = Spawn(deskPrefab, desks, "Meja_" + (i + 1), positions[i].x, positions[i].y);
                var desk = go.GetComponent<DeskView>();
                view.meja[i] = desk;
                Employee e = i < sample.Length ? sample[i] : null;
                desk.SetWorker(e == null ? null : new Worker(e), e == null ? null : foto[e.Id]);
                Record(desk.bidangKlik);
                Record(desk.wajah);
                Record(desk.wajah.gameObject);
                Record(desk.papanNama);
                Record(desk.papanNama.gameObject);
                Record(desk.nama);
                Record(desk.status.gameObject);
                Record(desk.garis);
            }

            // Bar atas
            view.tombolJeda = Place(Btn(root, "TombolJeda", "", 30, Theme.Dark), -520, 450, 90, 76);
            var pause = Empty(view.tombolJeda.transform, "IkonJeda");
            Stretch(pause);
            Place(Box(pause, "Garis1", Color.white, false), -13, 0, 14, 42);
            Place(Box(pause, "Garis2", Color.white, false), 13, 0, 14, 42);
            pause.gameObject.SetActive(false);
            view.ikonJeda = pause.gameObject;
            var play = Label(view.tombolJeda.transform, "IkonMain", ">", 52, Color.white, true);
            Stretch(play.rectTransform);
            view.ikonMain = play.gameObject;

            view.kotakHari = new Image[GameData.Days];
            view.teksHari = new Text[GameData.Days];
            view.isiBarHari = new Image[GameData.Days];
            for (int d = 0; d < GameData.Days; d++)
            {
                float x = (d - 2) * 175f;
                view.kotakHari[d] = Place(Box(root, "Hari_" + (d + 1), Theme.Light), x, 462, 160, 66);
                view.teksHari[d] = Label(view.kotakHari[d].transform, "Teks", "Hari " + (d + 1), 20, Theme.Ink, true);
                Stretch(view.teksHari[d].rectTransform);
                view.isiBarHari[d] = Bar(root, "BarHari_" + (d + 1), x, 415, 170, 14, Theme.Warn);
            }

            view.tombolCepat = Place(Btn(root, "TombolCepat", ">> x1", 32, Theme.Dark), 530, 450, 120, 76);
            view.teksCepat = view.tombolCepat.GetComponentInChildren<Text>();
            view.info = Place(Label(root, "Info", "Selesai: 0\nPeringkat: C", 26, Theme.TextLight, true,
                                    TextAnchor.UpperLeft), 24, -20, 330, 110, 0f, 1f);
            view.tombolMenu = Place(Btn(root, "TombolMenu", "MENU", 24, Theme.Dark), -24, -24, 130, 56, 1f, 1f);
            view.teksMenu = view.tombolMenu.GetComponentInChildren<Text>();
            view.pesan = Place(Label(root, "Pesan", "", 30, Theme.TextLight, true), 0, 360, 1200, 44);

            // Laci daftar tugas
            var drawer = Place(Box(root, "Laci_DaftarTugas", Theme.Dark), 0, 0, 370, 640, 0f, 0.5f);
            drawer.raycastTarget = true;
            view.laci = drawer.rectTransform;
            Place(Label(drawer.transform, "Judul", "DAFTAR TUGAS", 28, Theme.TextLight, true), 0, 275, 340, 40);
            view.daftarTugas = Place(Label(drawer.transform, "Daftar", "Daftar tugas muncul saat Play", 23,
                                           Theme.TextLight, false, TextAnchor.UpperLeft), 0, -35, 320, 540);
            view.daftarTugas.supportRichText = true;
            view.tombolLaci = Place(Btn(drawer.transform, "Tab", "<", 36, Theme.Dark), 50, 0, 62, 170, 1f, 0.5f);
            view.teksTombolLaci = view.tombolLaci.GetComponentInChildren<Text>();

            // Kartu tugas di tangan
            var hand = Empty(root, "Tangan_KartuTugas");
            Stretch(hand);
            view.tangan = new KartuTugasView[GameData.HandSize];
            var templates = GameData.CreateTaskTemplates();
            for (int i = 0; i < GameData.HandSize; i++)
            {
                var go = Spawn(cardPrefab, hand, "KartuTugas_" + (i + 1), (i - 2) * 230f, -165f, 0f);
                view.tangan[i] = go.GetComponent<KartuTugasView>();
                var card = view.tangan[i];
                card.Gambar(new TaskCard(i, templates[i * 3 % templates.Count]));
                Record(card.pitaRole);
                Record(card.role);
                Record(card.judul);
                Record(card.info);
                Record(card.tersimpan);
            }

            view.tombolMulai = Place(Btn(root, "TombolMulaiShift", "MULAI SHIFT", 32, Theme.Accent), -30, 40, 290, 90, 1f, 0f);
            view.panel = BuildEmployeePanel(root, cardPrefab);

            // Bayangan kartu yang mengikuti mouse (paling atas)
            var ghost = Spawn(cardPrefab, root, "BayanganSeret", 0, 0);
            view.bayangan = ghost.GetComponent<KartuTugasView>();
            view.bayangan.grup.alpha = 0.9f;
            view.bayangan.grup.blocksRaycasts = false;
            Record(view.bayangan.grup);
            ghost.SetActive(false);
            Record(ghost);
            return view;
        }

        static EmployeePanel BuildEmployeePanel(Transform root, GameObject cardPrefab)
        {
            var back = Place(Box(root, "Panel_Karyawan", Theme.Paper), -20, 10, 390, 740, 1f, 0.5f);
            back.raycastTarget = true;
            var panel = back.gameObject.AddComponent<EmployeePanel>();
            var t = back.transform;

            var photoBack = Place(Box(t, "LatarFoto", Theme.Light), 0, 255, 200, 180);
            panel.foto = Place(Picture(photoBack.transform, "Foto", foto[0]), 0, 0, 160, 160);
            var nameBack = Place(Box(t, "LatarNama", Theme.Light), 0, 135, 300, 40);
            panel.nama = Label(nameBack.transform, "Nama", "Nama", 22, Theme.Ink, true);
            Stretch(panel.nama.rectTransform);
            panel.latarRole = Place(Box(t, "LatarRole", Theme.RoleColor(Role.Penulis)), 0, 85, 220, 40);
            panel.role = Label(panel.latarRole.transform, "Role", "Role", 22, Color.white, true);
            Stretch(panel.role.rectTransform);

            var area = Place(Box(t, "AreaKartu", Theme.Light), 0, -140, 340, 390);
            panel.teksKosong = Label(area.transform, "Kosong", "KARTU KOSONG\n\nSeret kartu tugas\nke sini", 28, Theme.Ink);
            Stretch(panel.teksKosong.rectTransform);

            var content = Empty(area.transform, "IsiTugas");
            Stretch(content);
            panel.isiTugas = content.gameObject;
            var card = Spawn(cardPrefab, content, "KartuAktif", 0, 40, 0.5f, 0.82f);
            panel.kartu = card.GetComponent<KartuTugasView>();
            panel.kartu.grup.blocksRaycasts = false; // biar drop ke panel tetap jalan
            Record(panel.kartu.grup);
            panel.isiBar = Bar(content, "Bar", 0, -115, 300, 18, Theme.Good);
            panel.tombolBatal = Place(Btn(content, "TombolBatal", "BATALKAN", 22, Theme.Accent), 0, -160, 220, 48);
            content.gameObject.SetActive(false);

            panel.tombolTutup = Place(Btn(t, "TombolTutup", "X", 24, Theme.Accent), 165, 345, 44, 44);
            back.gameObject.SetActive(false);
            return panel;
        }

        static DayStartOverlay BuildDayStart(Transform canvas, GameObject cardPrefab)
        {
            var root = ScreenRoot(canvas, "Layar_HariBaru", new Color(0f, 0f, 0f, 0.8f), true);
            var view = root.gameObject.AddComponent<DayStartOverlay>();
            view.judul = Place(Label(root, "Judul", "HARI 1", 80, Theme.TextLight, true), 0, 380, 1200, 110);
            Place(Label(root, "Keterangan", "Karyawan hari ini diacak dari 10 kartu deck", 32, Theme.Light), 0, 295, 1200, 50);

            view.kartu = new KartuKaryawanView[GameData.DrawCount];
            view.penutup = new RectTransform[GameData.DrawCount];
            for (int i = 0; i < GameData.DrawCount; i++)
            {
                float x = (i - 1.5f) * 330f;
                var back = Place(Box(root, "Penutup_" + (i + 1), Theme.Card), x, 0, 200, 300);
                back.rectTransform.localScale = new Vector3(1.35f, 1.35f, 1f);
                var mark = Label(back.transform, "Tanda", "?", 110, Theme.TextLight, true);
                Stretch(mark.rectTransform);
                view.penutup[i] = back.rectTransform;

                var go = Spawn(cardPrefab, root, "Kartu_" + (i + 1), x, 0, 0.5f, 1.35f);
                view.kartu[i] = go.GetComponent<KartuKaryawanView>();
                Preview(view.kartu[i], pool[i * 4]);
                go.SetActive(false);
                Record(go);
            }
            view.tombolLanjut = Place(Btn(root, "TombolLanjut", "KE MEJA KERJA", 36, Theme.Accent), 0, -360, 480, 100);
            return view;
        }

        static DayReportOverlay BuildDayReport(Transform canvas)
        {
            var root = ScreenRoot(canvas, "Layar_HasilHari", new Color(0f, 0f, 0f, 0.8f), true);
            var view = root.gameObject.AddComponent<DayReportOverlay>();
            var box = Place(Box(root, "Kotak", Theme.Dark), 0, 0, 1300, 880).transform;

            view.judul = Place(Label(box, "Judul", "HASIL HARI 1", 56, Theme.TextLight, true), 0, 375, 1200, 80);
            view.judulSelesai = Place(Label(box, "JudulSelesai", "SELESAI HARI INI", 30, Theme.Good, true), -315, 250, 580, 40);
            view.daftarSelesai = Place(Label(box, "DaftarSelesai", "", 24, Theme.TextLight, false, TextAnchor.UpperLeft), -315, -25, 560, 490);
            view.judulBelum = Place(Label(box, "JudulBelum", "BELUM SELESAI", 30, Theme.Warn, true), 315, 250, 580, 40);
            view.daftarBelum = Place(Label(box, "DaftarBelum", "", 24, Theme.TextLight, false, TextAnchor.UpperLeft), 315, -25, 560, 490);
            view.ringkasan = Place(Label(box, "Ringkasan", "", 30, Theme.TextLight, true), 0, -305, 1240, 44);
            view.tombolLanjut = Place(Btn(box, "TombolLanjut", "LANJUT", 32, Theme.Accent), 0, -380, 480, 86);
            view.teksTombol = view.tombolLanjut.GetComponentInChildren<Text>();
            return view;
        }

        static ResultScreen BuildResult(Transform canvas)
        {
            var root = ScreenRoot(canvas, "Layar_Peringkat", Theme.Background, false);
            var view = root.gameObject.AddComponent<ResultScreen>();
            var box = Place(Box(root, "Kotak", Theme.Dark), 0, 0, 1000, 900).transform;

            Place(Label(box, "Judul", "PRODUKSI SELESAI", 52, Theme.TextLight, true), 0, 380, 940, 70);
            view.peringkat = Place(Label(box, "Peringkat", "S", 220, Theme.Warn, true), 0, 200, 600, 270);
            view.jumlah = Place(Label(box, "Jumlah", "Tugas selesai: 0", 40, Theme.TextLight, true), 0, 35, 940, 60);
            view.perHari = Place(Label(box, "PerHari", "", 28, Theme.Light), 0, -40, 960, 44);
            view.keterangan = Place(Label(box, "Keterangan", "", 26, Theme.Light), 0, -185, 600, 180);
            view.tombolLagi = Place(Btn(box, "TombolLagi", "MAIN LAGI", 34, Theme.Accent), 190, -365, 360, 90);
            view.tombolMenu = Place(Btn(box, "TombolMenu", "MENU UTAMA", 30, Theme.CardAlt), -210, -365, 320, 90);
            return view;
        }
    }
}
