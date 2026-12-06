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

        static Sprite kotak, spriteMeja, spriteKursi, spriteGaris, spriteKartuTugas, spriteLatar, spriteBulat, spriteKepala;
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

            RecordAll(canvas.gameObject);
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
            spriteLatar = PlaceholderArt.LatarStudio();
            spriteBulat = PlaceholderArt.Bulat();
            spriteKepala = PlaceholderArt.KepalaPanah();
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
                manager.karyawan.Add(new DataKaryawan { nama = e.Name, speciality = e.Speciality, foto = foto[e.Id] });
            manager.tugas = new List<DataTugas>();
            foreach (var t in GameData.CreateTaskTemplates())
                manager.tugas.Add(new DataTugas { judul = t.Title, speciality = t.Speciality, jamKerja = t.Hours });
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
                                float anchorY = 0.5f, float scale = 1f, float rotZ = 0f)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.name = name;
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, anchorY);
            rt.anchoredPosition = new Vector2(x, y);
            rt.localScale = new Vector3(scale, scale, 1f);
            rt.localEulerAngles = new Vector3(0f, 0f, rotZ);
            Record(go);
            Record(rt);
            return go;
        }

        // Wajib untuk perubahan lewat script pada salinan prefab, supaya ikut tersimpan
        static void Record(Object target)
        {
            if (PrefabUtility.IsPartOfPrefabInstance(target)) PrefabUtility.RecordPrefabInstancePropertyModifications(target);
        }

        // Catat semua perubahan lewat script pada salinan prefab supaya ikut tersimpan di scene
        static void RecordAll(GameObject root)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                Record(t.gameObject);
                foreach (var c in t.GetComponents<Component>()) Record(c);
            }
        }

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
            var photoBack = Place(Box(card.transform, "LatarFoto", Theme.Light), 0, 50, 170, 170);
            view.foto = Place(Picture(photoBack.transform, "Foto", foto[0]), 0, 0, 150, 150);
            view.nama = Place(Label(card.transform, "Nama", "Nama", 28, Theme.Ink, true), 0, -55, 180, 36);
            // Pita berwarna Role, isinya nama Speciality. Di bawahnya nama Role (divisi).
            view.latarRole = Place(Box(card.transform, "LatarRole", Theme.RoleColor(Role.Story)), 0, -96, 190, 34);
            view.role = Label(view.latarRole.transform, "Speciality", "Story Writer", 18, Color.white, true);
            Stretch(view.role.rectTransform);
            view.divisi = Place(Label(card.transform, "Divisi", "Story Division", 17, Theme.RoleColor(Role.Story), true), 0, -130, 190, 26);
            return frame.gameObject;
        }

        static GameObject BuildTaskCard()
        {
            var frame = Place(Box(null, "KartuTugas", Theme.RoleColor(Role.Story)), 0, 0, 250, 330);
            frame.raycastTarget = true;
            var view = frame.gameObject.AddComponent<KartuTugasView>();
            view.grup = frame.gameObject.AddComponent<CanvasGroup>();
            view.bingkai = frame;

            var body = Place(Box(frame.transform, "Isi", Theme.Card), 0, 0, 238, 318).transform;

            var banner = Place(Box(body, "Spanduk", Theme.Dark), 0, 138, 206, 46);
            view.judul = Label(banner.transform, "Judul", "Tulis Naskah", 22, Theme.TextLight, true);
            Stretch(view.judul.rectTransform);

            view.seni = Place(Box(body, "Seni", Theme.RoleColor(Role.Story)), 0, 56, 206, 114);
            view.hurufSeni = Label(view.seni.transform, "Huruf", "SW", 84, new Color(1f, 1f, 1f, 0.6f), true);
            Stretch(view.hurufSeni.rectTransform);

            view.pitaRole = Place(Box(body, "PitaRole", Theme.RoleColor(Role.Story)), 0, -20, 196, 28);
            view.role = Label(view.pitaRole.transform, "Speciality", "Story Writer", 18, Color.white, true);
            Stretch(view.role.rectTransform);

            var desc = Place(Box(body, "Deskripsi", Theme.Light), 0, -84, 206, 88);
            view.info = Label(desc.transform, "Info", "Story Division\n7 jam kerja\nSpeciality lain: lambat", 20, Theme.Ink);
            Stretch(view.info.rectTransform);
            view.tersimpan = Place(Label(body, "Tersimpan", "", 20, Theme.Warn, true), 0, -142, 206, 26);

            var orb = Place(Box(frame.transform, "OrbJam", Theme.Select, false), -108, 152, 60, 60);
            orb.sprite = spriteBulat;
            view.jam = Label(orb.transform, "Jam", "7", 32, Color.white, true);
            Stretch(view.jam.rectTransform);
            return frame.gameObject;
        }

        static GameObject BuildDesk()
        {
            var root = Place(Box(null, "Meja", Color.clear, false), 0, 0, 340, 500);
            root.raycastTarget = true;
            var view = root.gameObject.AddComponent<DeskView>();
            view.bidangKlik = root;

            Place(Picture(root.transform, "Kursi", spriteKursi), 0, 35, 120, 160);
            view.wajah = Place(Picture(root.transform, "Wajah", foto[0]), 0, 95, 190, 190);
            Place(Picture(root.transform, "GambarMeja", spriteMeja), 0, -35, 270, 180);

            view.papanNama = Place(Box(root.transform, "PapanNama", Theme.RoleColor(Role.Story)), 0, -125, 330, 38);
            view.nama = Label(view.papanNama.transform, "Nama", "Nama - Speciality", 20, Color.white, true);
            Stretch(view.nama.rectTransform);

            view.isiBar = Bar(root.transform, "Bar", 0, -160, 250, 16, Theme.Good);
            view.bar = view.isiBar.transform.parent.gameObject;

            view.garis = Place(Box(root.transform, "Garis", Color.clear), 0, 30, 330, 330);
            view.garis.sprite = spriteGaris;

            // Gelembung "niat" di atas kepala
            var bubble = Place(Box(root.transform, "Gelembung", Theme.Dark), 0, 205, 280, 76);
            view.gelembung = bubble.gameObject;
            view.latarGelembung = Place(Box(bubble.transform, "Isi", Theme.CardAlt), -22, 0, 218, 64);
            view.teksTugas = Place(Label(view.latarGelembung.transform, "Tugas", "Menganggur", 22, Color.white, true), 0, 12, 210, 30);
            view.teksPersen = Place(Label(view.latarGelembung.transform, "Persen", "zZ", 19, Theme.TextLight), 0, -15, 210, 24);
            view.tombolBatal = Place(Btn(bubble.transform, "TombolBatal", "X", 24, Theme.Accent), 112, 0, 44, 52);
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
                // 10 kartu per baris (satu set lengkap 10 speciality), kartu diperkecil supaya muat
                var go = Spawn(cardPrefab, root, "Kartu_" + pool[i].Name,
                               (i % 10 - 4.5f) * 180f, i < 10 ? 165f : -110f, 0.5f, 0.78f);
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
            Record(card.divisi);
            Record(card.latarRole);
        }

        static GameplayScreen BuildGameplayScreen(Transform canvas, GameObject cardPrefab, GameObject deskPrefab)
        {
            var root = ScreenRoot(canvas, "Layar_Kerja", Theme.Background, false);
            var view = root.gameObject.AddComponent<GameplayScreen>();

            var background = Box(root, "Latar", Color.white, false);
            background.sprite = spriteLatar;
            Stretch(background.rectTransform);

            // Karyawan berjajar di panggung
            var staff = Empty(root, "Karyawan");
            Stretch(staff);
            float[] xs = { -585f, -195f, 195f, 585f };
            view.meja = new DeskView[GameData.DrawCount];
            var templates = GameData.CreateTaskTemplates();
            var sample = new[] { pool[0], pool[4], pool[8], pool[12] };
            for (int i = 0; i < GameData.DrawCount; i++)
            {
                var go = Spawn(deskPrefab, staff, "Meja_" + (i + 1), xs[i], 60f);
                var desk = go.GetComponent<DeskView>();
                view.meja[i] = desk;
                var worker = new Worker(sample[i]);
                if (i < 2)
                {
                    var task = new TaskCard(100 + i, templates[i * 2]);
                    task.Progress = task.Template.Hours * (0.3f + 0.35f * i);
                    worker.Current = task;
                }
                desk.SetWorker(worker, foto[sample[i].Id]);
                desk.Refresh(null, false);
            }

            // Bar atas
            Place(Box(root, "BarAtas", new Color(Theme.Dark.r, Theme.Dark.g, Theme.Dark.b, 0.95f), false), 0, 492, 2600, 96);
            view.info = Place(Label(root, "Info", "Selesai 0 / 40     Peringkat C\nBerikutnya: B di 12 tugas", 22, Theme.TextLight, true,
                                    TextAnchor.UpperLeft), 24, -12, 420, 80, 0f, 1f);

            view.kotakHari = new Image[GameData.Days];
            view.teksHari = new Text[GameData.Days];
            view.isiBarHari = new Image[GameData.Days];
            for (int d = 0; d < GameData.Days; d++)
            {
                float x = (d - 2) * 160f;
                view.kotakHari[d] = Place(Box(root, "Hari_" + (d + 1), Theme.Light), x, 506, 150, 52);
                view.teksHari[d] = Label(view.kotakHari[d].transform, "Teks", "Hari " + (d + 1), 18, Theme.Ink, true);
                Stretch(view.teksHari[d].rectTransform);
                view.isiBarHari[d] = Bar(root, "BarHari_" + (d + 1), x, 466, 150, 12, Theme.Warn);
            }

            view.tombolJeda = Place(Btn(root, "TombolJeda", "", 30, Theme.CardAlt), -470, 492, 72, 64);
            var pause = Empty(view.tombolJeda.transform, "IkonJeda");
            Stretch(pause);
            Place(Box(pause, "Garis1", Color.white, false), -11, 0, 12, 34);
            Place(Box(pause, "Garis2", Color.white, false), 11, 0, 12, 34);
            pause.gameObject.SetActive(false);
            view.ikonJeda = pause.gameObject;
            var play = Label(view.tombolJeda.transform, "IkonMain", ">", 44, Color.white, true);
            Stretch(play.rectTransform);
            view.ikonMain = play.gameObject;

            view.tombolCepat = Place(Btn(root, "TombolCepat", ">> x1", 30, Theme.CardAlt), 470, 492, 120, 64);
            view.teksCepat = view.tombolCepat.GetComponentInChildren<Text>();
            view.tombolDaftar = Place(Btn(root, "TombolDaftar", "TUGAS", 28, Theme.Accent), 640, 492, 200, 64);
            view.tombolMenu = Place(Btn(root, "TombolMenu", "MENU", 24, Theme.CardAlt), -24, -20, 130, 56, 1f, 1f);
            view.pesan = Place(Label(root, "Pesan", "", 30, Theme.TextLight, true), 0, 405, 1300, 44);

            // Kartu tugas melengkung di tangan
            var hand = Empty(root, "Tangan_KartuTugas");
            Stretch(hand);
            view.tangan = new KartuTugasView[GameData.HandSize];
            for (int i = 0; i < GameData.HandSize; i++)
            {
                float t = i - (GameData.HandSize - 1) * 0.5f;
                var go = Spawn(cardPrefab, hand, "KartuTugas_" + (i + 1), t * 215f, -395f - t * t * 14f, 0.5f, 1f, -t * 3f);
                var card = go.GetComponent<KartuTugasView>();
                view.tangan[i] = card;
                card.Gambar(new TaskCard(i, templates[i * 3 % templates.Count]));
            }

            // Pojok kiri bawah: orb karyawan menganggur + tumpukan tugas
            var orb = Place(Box(root, "OrbNganggur", Theme.Accent, false), -815, -290, 120, 120);
            orb.sprite = spriteBulat;
            view.jumlahNganggur = Place(Label(orb.transform, "Jumlah", "4", 54, Color.white, true), 0, 8, 110, 70);
            Place(Label(orb.transform, "Keterangan", "NGANGGUR", 15, Color.white, true), 0, -34, 110, 22);

            view.tombolTumpukan = Place(Btn(root, "TumpukanTugas", "TUGAS", 17, Theme.CardAlt), -860, -440, 150, 150);
            view.tumpukanTarik = (RectTransform)view.tombolTumpukan.transform;
            Place(view.tombolTumpukan.GetComponentInChildren<Text>(), 0, -52, 140, 24);
            view.jumlahTarik = Place(Label(view.tombolTumpukan.transform, "Jumlah", "20", 58, Color.white, true), 0, 8, 140, 70);

            // Pojok kanan bawah: tombol mulai shift + tumpukan selesai
            view.tombolMulai = Place(Btn(root, "TombolMulaiShift", "MULAI SHIFT", 34, Theme.Accent), 790, -300, 330, 100);
            view.teksMulai = view.tombolMulai.GetComponentInChildren<Text>();
            var done = Place(Box(root, "TumpukanSelesai", Theme.Dark), 860, -440, 150, 150);
            view.jumlahSelesai = Place(Label(done.transform, "Jumlah", "0", 58, Color.white, true), 0, 8, 140, 70);
            Place(Label(done.transform, "Keterangan", "SELESAI", 17, Theme.TextLight, true), 0, -52, 140, 24);

            // Panah bidik (muncul saat kartu diseret)
            var arrow = Empty(root, "Panah");
            Stretch(arrow);
            view.akarPanah = arrow;
            view.asalPanah = Place(Empty(arrow, "AsalPanah"), 0, -240, 10, 10);
            view.titikPanah = new Image[18];
            for (int i = 0; i < view.titikPanah.Length; i++)
                view.titikPanah[i] = Place(Picture(arrow, "TitikPanah_" + (i + 1), spriteBulat), 0, 0, 26, 26);
            view.kepalaPanah = Place(Picture(arrow, "KepalaPanah", spriteKepala), 0, 0, 56, 56);
            arrow.gameObject.SetActive(false);

            // Jendela daftar tugas
            var dim = ScreenRoot(root, "Jendela_DaftarTugas", new Color(0f, 0f, 0f, 0.78f), true);
            view.panelDaftar = dim.gameObject;
            view.latarDaftar = dim.gameObject.AddComponent<Button>();
            view.latarDaftar.targetGraphic = dim.GetComponent<Image>();
            view.latarDaftar.transition = Selectable.Transition.None;
            var box = Place(Box(dim, "Kotak", Theme.Dark), 0, 0, 760, 820);
            box.raycastTarget = true;
            Place(Label(box.transform, "Judul", "DAFTAR TUGAS", 44, Theme.TextLight, true), 0, 360, 700, 60);
            view.daftarTugas = Place(Label(box.transform, "Daftar", "", 28, Theme.TextLight, false, TextAnchor.UpperLeft), 0, -10, 680, 650);
            view.daftarTugas.supportRichText = true;
            view.tombolTutupDaftar = Place(Btn(box.transform, "TombolTutup", "TUTUP", 30, Theme.Accent), 0, -355, 260, 80);
            dim.gameObject.SetActive(false);

            // Menu jeda: Lanjut, Pengaturan, kembali ke menu utama
            var dimJeda = ScreenRoot(root, "Jendela_Jeda", new Color(0f, 0f, 0f, 0.78f), true);
            var menu = dimJeda.gameObject.AddComponent<PauseMenu>();
            var boxJeda = Place(Box(dimJeda, "Kotak", Theme.Dark), 0, 0, 620, 580);
            boxJeda.raycastTarget = true;
            Place(Label(boxJeda.transform, "Judul", "JEDA", 54, Theme.TextLight, true), 0, 225, 560, 70);
            menu.tombolLanjut = Place(Btn(boxJeda.transform, "TombolLanjut", "LANJUT", 32, Theme.Accent), 0, 105, 480, 80);
            menu.tombolPengaturan = Place(Btn(boxJeda.transform, "TombolPengaturan", "PENGATURAN", 32, Theme.CardAlt), 0, 5, 480, 80);
            menu.tombolKeMenu = Place(Btn(boxJeda.transform, "TombolKeMenu", "KE MENU UTAMA", 26, Theme.CardAlt), 0, -95, 480, 80);
            menu.teksKeMenu = menu.tombolKeMenu.GetComponentInChildren<Text>();
            menu.catatan = Place(Label(boxJeda.transform, "Catatan", "", 21, Theme.Warn, true), 0, -210, 560, 80);
            dimJeda.gameObject.SetActive(false);
            view.menuJeda = menu;
            return view;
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
