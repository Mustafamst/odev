using System.Collections.Generic;
using UnityEngine;

public class Dusman : MonoBehaviour
{
    [SerializeField] private int maksCan = 1;
    [SerializeField] private float inisHizi = 2.5f;
    [SerializeField] private float altSinirY = -6f;

    private readonly List<IDusmanGozlemcisi> _gozlemciler = new List<IDusmanGozlemcisi>();
    private int _mevcutCan;

    private void Awake()
    {
        _mevcutCan = Mathf.Max(1, maksCan);
    }

    public void GozlemciEkle(IDusmanGozlemcisi gozlemci)
    {
        if (gozlemci != null && !_gozlemciler.Contains(gozlemci))
        {
            _gozlemciler.Add(gozlemci);
        }
    }

    public void HareketEt(float deltaTime)
    {
        transform.Translate(Vector3.down * (inisHizi * deltaTime));

        if (transform.position.y < altSinirY)
        {
            Destroy(gameObject);
        }
    }

    public void HasarAl(int miktar = 1)
    {
        if (_mevcutCan <= 0) return;

        _mevcutCan = Mathf.Max(0, _mevcutCan - miktar);

        var anlikGozlemciler = new List<IDusmanGozlemcisi>(_gozlemciler);
        foreach (var gozlemci in anlikGozlemciler)
        {
            gozlemci.CanDegisti(this, _mevcutCan, maksCan);
        }

        if (_mevcutCan <= 0)
        {
            foreach (var gozlemci in anlikGozlemciler)
            {
                gozlemci.DusmanOldu(this);
            }

            Destroy(gameObject);
        }
    }
}