using UnityEngine;
using UnityEngine.UIElements;

public class Fronteras : MonoBehaviour
{
    [SerializeField] float distanciaFrontera;
    Transform transformPadre;

    private void Awake()
    {
        transformPadre = GetComponentInParent<Transform>();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other == null || !other.CompareTag("Player")) return;

        Direccion dir;

        if (other.transform.position.x - transformPadre.position.x > distanciaFrontera) dir = Direccion.right;
        else if (other.transform.position.x - transformPadre.position.x < -distanciaFrontera) dir = Direccion.left;
        else if (other.transform.position.y - transformPadre.position.y > distanciaFrontera) dir = Direccion.up;
        else if (other.transform.position.y - transformPadre.position.y < -distanciaFrontera) dir = Direccion.down;
        else dir = Direccion.up;

        manager_camara.instance.MoverCamara(dir);
    }
}
