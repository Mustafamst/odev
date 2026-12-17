using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class HareketKontrolcusu : MonoBehaviour
{
    [SerializeField] private OyuncuPrefabYoneticisi oyuncuYoneticisi;
    [SerializeField] private float hareketHizi = 8f;
    [SerializeField] private float normalDonusGecikmesi = 0.15f;

    private IKomut _solKomut;
    private IKomut _sagKomut;
    private IKomut _atesEtKomutu;
    private float _sonAtesZamani = -999f;

    private void Awake()
    {
        if (oyuncuYoneticisi == null)
        {
            oyuncuYoneticisi = FindFirstObjectByType<OyuncuPrefabYoneticisi>();
        }

        if (oyuncuYoneticisi != null)
        {
            _atesEtKomutu = new AtesEtKomutu(oyuncuYoneticisi);
        }
    }

    private void Update()
    {
        if (oyuncuYoneticisi == null) return;

        float adim = hareketHizi * Time.deltaTime;
        _solKomut = new SolaHareketKomutu(oyuncuYoneticisi, adim);
        _sagKomut = new SagaHareketKomutu(oyuncuYoneticisi, adim);

        if (SolTusBasiliMi())
        {
            _solKomut.Calistir();
        }

        if (SagTusBasiliMi())
        {
            _sagKomut.Calistir();
        }

        if (AtesTusuBasiliMi())
        {
            _sonAtesZamani = Time.time;

            if (!oyuncuYoneticisi.AtesEtmeDurumunda)
            {
                new DurumDegistirKomutu(oyuncuYoneticisi, true).Calistir();
            }

            _atesEtKomutu?.Calistir();
        }
        else if (oyuncuYoneticisi.AtesEtmeDurumunda && Time.time - _sonAtesZamani >= normalDonusGecikmesi)
        {
            new DurumDegistirKomutu(oyuncuYoneticisi, false).Calistir();
        }
    }

    private bool SolTusBasiliMi()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed))
            return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            return true;
#endif
        return false;
    }

    private bool SagTusBasiliMi()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed))
            return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            return true;
#endif
        return false;
    }

    private bool AtesTusuBasiliMi()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.spaceKey.isPressed)
            return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKey(KeyCode.Space))
            return true;
#endif
        return false;
    }
}