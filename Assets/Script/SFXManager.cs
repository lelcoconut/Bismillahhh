using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager instance;

    // Tiga suara saja
    public AudioClip suaraHover;
    public AudioClip suaraKlik;
    public AudioClip suaraBack;

    AudioSource sumber;

    void Awake()
    {
        instance = this;

        // Pemutar suara dibuat otomatis, tidak perlu dipasang manual
        sumber = GetComponent(typeof(AudioSource)) as AudioSource;
        if (sumber == null)
        {
            sumber = gameObject.AddComponent(typeof(AudioSource)) as AudioSource;
        }
        sumber.playOnAwake = false;

        // Pakai volume SFX yang tersimpan dari slider
        sumber.volume = PlayerPrefs.GetFloat("VolumeSFX", 0.5f);
    }

    public void MainkanHover() { sumber.PlayOneShot(suaraHover); }
    public void MainkanKlik() { sumber.PlayOneShot(suaraKlik); }
    public void MainkanBack() { sumber.PlayOneShot(suaraBack); }
}