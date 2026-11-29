using UnityEngine;

public enum FaseGame { Persiapan, Produksi, HasilHarian, Selesai }

public class GameManager : MonoBehaviour
{
    public FaseGame fase = FaseGame.Persiapan;
    public int hari = 1;
    public int totalHari = 5;
    public float durasiHari = 10f;
    public float waktu;

    [ContextMenu("Mulai Produksi")]
    public void MulaiProduksi()
    {
    }

    void Update()
    {
    }

    void AkhiriHari()
    {
    }

    [ContextMenu("Lanjut Hari")]
    public void LanjutHari()
    {
    }
}