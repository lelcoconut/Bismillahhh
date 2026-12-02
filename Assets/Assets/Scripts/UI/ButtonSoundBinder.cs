using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Menambahkan suara hover dan klik ke semua Button di bawah objek yang ditentukan,
/// tanpa perlu AudioManager dan tanpa mengubah file scene (komponen ditambahkan saat game berjalan).
///
/// Suara diputar lewat satu AudioSource, jadi volumenya mengikuti slider SFX di pause menu.
/// Pasang di objek yang selalu aktif (misalnya PausePanelControl).
/// </summary>
public class ButtonSoundBinder : MonoBehaviour
{
    [Header("Sumber dan klip suara")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip hoverClip;
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip backClip;

    [Header("Tombol yang diberi suara")]
    [Tooltip("Semua Button di dalam objek ini (termasuk yang tersembunyi) akan diberi suara")]
    [SerializeField] private Transform[] buttonRoots;
    [Tooltip("Tombol yang memakai suara Back, bukan suara Click")]
    [SerializeField] private Button[] backButtons;

    private readonly HashSet<Button> boundButtons = new HashSet<Button>();

    private void Start()
    {
        foreach (Transform root in buttonRoots)
        {
            if (root == null) continue;

            // true = ikut mencari di objek yang sedang tidak aktif
            foreach (Button button in root.GetComponentsInChildren<Button>(true))
            {
                if (boundButtons.Add(button)) Bind(button);
            }
        }
    }

    private void Bind(Button button)
    {
        EventTrigger trigger = button.GetComponent<EventTrigger>();
        if (trigger == null) trigger = button.gameObject.AddComponent<EventTrigger>();

        bool isBackButton = Array.IndexOf(backButtons, button) >= 0;
        AudioClip clipOnClick = isBackButton ? backClip : clickClip;

        AddEntry(trigger, EventTriggerType.PointerEnter, () => Play(button, hoverClip));
        AddEntry(trigger, EventTriggerType.PointerClick, () => Play(button, clipOnClick));
    }

    private void AddEntry(EventTrigger trigger, EventTriggerType type, Action action)
    {
        EventTrigger.Entry entry = new EventTrigger.Entry { eventID = type };
        entry.callback.AddListener(_ => action());
        trigger.triggers.Add(entry);
    }

    private void Play(Button button, AudioClip clip)
    {
        // Tombol yang dinonaktifkan tidak bersuara
        if (!button.interactable) return;
        if (sfxSource == null || clip == null) return;

        sfxSource.PlayOneShot(clip);
    }
}