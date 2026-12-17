using UnityEngine;

public class OyuncuNormalDurumu : MonoBehaviour
{
    [Header("Ekran Alt Konumu ve Yatay Sınırlar")]
    [SerializeField] private float ekranAltY = -4f;
    [SerializeField] private float minX = -7.5f;
    [SerializeField] private float maxX = 7.5f;

    [Header("Ateş Etme Ayarları")]
    [SerializeField] private bool atesEtmeDurumunda = false;
    [SerializeField] private Transform namluNoktasi;
    [SerializeField] private float atisAraligi = 0.25f;

    private float _sonrakiAtisZamani;

    public void YatayHareketEt(float deltaX)
    {
        Vector3 pos = transform.position;
        float yeniX = Mathf.Clamp(pos.x + deltaX, minX, maxX);
        transform.position = new Vector3(yeniX, ekranAltY, pos.z);
    }

    public void DurumDegistir(bool aktif)
    {
        atesEtmeDurumunda = aktif;
    }

    public void AtesEt()
    {
        if (!atesEtmeDurumunda) return;
        if (Time.time < _sonrakiAtisZamani) return;
        if (DusmanVurusSayaci.Instance == null) return;

        Vector3 cikisKonumu = namluNoktasi != null
            ? namluNoktasi.position
            : transform.position + Vector3.up * 0.6f;

        DusmanVurusSayaci.Instance.MermiUret(cikisKonumu, Quaternion.identity);
        _sonrakiAtisZamani = Time.time + atisAraligi;
    }
}