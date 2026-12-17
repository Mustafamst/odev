using System.Collections.Generic;
using UnityEngine;

public class DusmanDonguYoneticisi : MonoBehaviour, IDusmanGozlemcisi
{
    [SerializeField] private Dusman[] dusmanPrefablari = new Dusman[3];
    [SerializeField] private float spawnAraligi = 1.5f;
    [SerializeField] private float ustSpawnY = 5.5f;
    [SerializeField] private float minSpawnX = -7f;
    [SerializeField] private float maxSpawnX = 7f;

    private readonly List<Dusman> _aktifDusmanlar = new List<Dusman>();
    private float _tempoSayaci;

    private void Update()
    {
        float deltaTime = Time.deltaTime;

        _tempoSayaci += deltaTime;
        if (_tempoSayaci >= spawnAraligi)
        {
            _tempoSayaci = 0f;
            RastgeleDusmanUret();
        }

        for (int i = _aktifDusmanlar.Count - 1; i >= 0; i--)
        {
            Dusman d = _aktifDusmanlar[i];
            if (d == null)
            {
                _aktifDusmanlar.RemoveAt(i);
                continue;
            }
            d.HareketEt(deltaTime);
        }
    }

    private void RastgeleDusmanUret()
    {
        if (dusmanPrefablari == null || dusmanPrefablari.Length == 0) return;

        List<Dusman> gecerli = new List<Dusman>();
        foreach (var p in dusmanPrefablari)
        {
            if (p != null) gecerli.Add(p);
        }
        if (gecerli.Count == 0) return;

        Dusman secilen = gecerli[Random.Range(0, gecerli.Count)];
        Vector3 pos = new Vector3(Random.Range(minSpawnX, maxSpawnX), ustSpawnY, 0f);

        Dusman yeni = Instantiate(secilen, pos, Quaternion.identity);
        yeni.GozlemciEkle(this);
        _aktifDusmanlar.Add(yeni);
    }

    public void CanDegisti(Dusman dusman, int mevcutCan, int maksCan) { }

    public void DusmanOldu(Dusman dusman)
    {
        _aktifDusmanlar.Remove(dusman);
        DusmanVurusSayaci.Instance?.DusmanVuruldu();
    }
}