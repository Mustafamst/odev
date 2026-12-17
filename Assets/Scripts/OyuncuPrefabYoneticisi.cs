using UnityEngine;

public class OyuncuPrefabYoneticisi : MonoBehaviour
{
    [Header("Durum Prefab'ları")]
    [SerializeField] private GameObject normalOyuncuPrefab;
    [SerializeField] private GameObject atesEtmeOyuncuPrefab;

    [Header("Konum ve Sınırlar")]
    [SerializeField] private float baslangicX = 0f;
    [SerializeField] private float ekranAltY = -4f;
    [SerializeField] private float minX = -7.5f;
    [SerializeField] private float maxX = 7.5f;

    [Header("Başlangıç Durumu")]
    [SerializeField] private bool baslangictaAtesEtmeDurumu = false;

    public OyuncuNormalDurumu AktifOyuncu { get; private set; }
    public bool AtesEtmeDurumunda { get; private set; }

    private void Awake()
    {
        DurumUygula(baslangictaAtesEtmeDurumu, baslangicX, ekranAltY);
    }

    public void DurumDegistir(bool hedefAtesEtmeDurumu)
    {
        float mevcutX = AktifOyuncu != null ? AktifOyuncu.transform.position.x : baslangicX;
        float mevcutY = AktifOyuncu != null ? AktifOyuncu.transform.position.y : ekranAltY;

        if (AktifOyuncu != null)
        {
            Destroy(AktifOyuncu.gameObject);
        }

        DurumUygula(hedefAtesEtmeDurumu, mevcutX, mevcutY);
    }

    private void DurumUygula(bool aktif, float x, float y)
    {
        AtesEtmeDurumunda = aktif;
        GameObject secilenPrefab = aktif ? atesEtmeOyuncuPrefab : normalOyuncuPrefab;
        if (secilenPrefab == null) return;

        Vector3 spawnKonumu = new Vector3(Mathf.Clamp(x, minX, maxX), y, 0f);
        GameObject yeniNesne = Instantiate(secilenPrefab, spawnKonumu, Quaternion.identity);
        yeniNesne.name = aktif ? "oyuncu_ates_durumu" : "oyuncu_normal_durumu";

        AktifOyuncu = yeniNesne.GetComponent<OyuncuNormalDurumu>();
        if (AktifOyuncu != null)
        {
            AktifOyuncu.DurumDegistir(aktif);
        }
    }
}