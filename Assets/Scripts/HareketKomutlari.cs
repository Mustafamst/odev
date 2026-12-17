public class SagaHareketKomutu : IKomut
{
    private readonly OyuncuPrefabYoneticisi _yonetici;
    private readonly float _mesafe;

    public SagaHareketKomutu(OyuncuPrefabYoneticisi yonetici, float mesafe)
    {
        _yonetici = yonetici;
        _mesafe = mesafe;
    }

    public void Calistir()
    {
        _yonetici.AktifOyuncu?.YatayHareketEt(_mesafe);
    }
}

public class SolaHareketKomutu : IKomut
{
    private readonly OyuncuPrefabYoneticisi _yonetici;
    private readonly float _mesafe;

    public SolaHareketKomutu(OyuncuPrefabYoneticisi yonetici, float mesafe)
    {
        _yonetici = yonetici;
        _mesafe = mesafe;
    }

    public void Calistir()
    {
        _yonetici.AktifOyuncu?.YatayHareketEt(-_mesafe);
    }
}

public class AtesEtKomutu : IKomut
{
    private readonly OyuncuPrefabYoneticisi _yonetici;

    public AtesEtKomutu(OyuncuPrefabYoneticisi yonetici)
    {
        _yonetici = yonetici;
    }

    public void Calistir()
    {
        _yonetici.AktifOyuncu?.AtesEt();
    }
}

public class DurumDegistirKomutu : IKomut
{
    private readonly OyuncuPrefabYoneticisi _yonetici;
    private readonly bool _hedefAtesEtmeDurumu;

    public DurumDegistirKomutu(OyuncuPrefabYoneticisi yonetici, bool hedefAtesEtmeDurumu)
    {
        _yonetici = yonetici;
        _hedefAtesEtmeDurumu = hedefAtesEtmeDurumu;
    }

    public void Calistir()
    {
        _yonetici.DurumDegistir(_hedefAtesEtmeDurumu);
    }
}