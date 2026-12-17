using UnityEngine;

public class DusmanVurusSayaci : MonoBehaviour
{
    public static DusmanVurusSayaci Instance { get; private set; }

    [SerializeField] private Mermi mermiTip1Prototip;
    [SerializeField] private Mermi mermiTip2Prototip;
    [SerializeField] private Mermi mermiTip3Prototip;

    [SerializeField] private int tip2Esigi = 2;
    [SerializeField] private int tip3Esigi = 5;

    public int VurulanDusmanSayisi { get; private set; }

    private IMermiPrototip _aktifPrototip;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        PrototipiGuncelle();
    }

    public void DusmanVuruldu()
    {
        VurulanDusmanSayisi++;
        PrototipiGuncelle();
    }

    public GameObject MermiUret(Vector3 pozisyon, Quaternion donus)
    {
        PrototipiGuncelle();
        return _aktifPrototip?.Klonla(pozisyon, donus);
    }

    private void PrototipiGuncelle()
    {
        if (VurulanDusmanSayisi >= tip3Esigi && mermiTip3Prototip != null)
            _aktifPrototip = mermiTip3Prototip;
        else if (VurulanDusmanSayisi >= tip2Esigi && mermiTip2Prototip != null)
            _aktifPrototip = mermiTip2Prototip;
        else
            _aktifPrototip = mermiTip1Prototip;
    }
}