using UnityEngine;

public class Mermi : MonoBehaviour, IMermiPrototip
{
    [SerializeField] private float hiz = 14f;
    [SerializeField] private float ustSinirY = 6f;

    public GameObject Klonla(Vector3 pozisyon, Quaternion donus)
    {
        return Instantiate(gameObject, pozisyon, donus);
    }

    private void Update()
    {
        transform.Translate(Vector3.up * (hiz * Time.deltaTime));

        if (transform.position.y > ustSinirY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Dusman dusman = other.GetComponent<Dusman>();
        if (dusman != null)
        {
            dusman.HasarAl(1);
            Destroy(gameObject);
        }
    }
}