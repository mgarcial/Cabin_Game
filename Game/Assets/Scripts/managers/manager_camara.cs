using Unity.VisualScripting;
using UnityEngine;
using DG.Tweening;

public enum Direccion
{
    up,
    down,
    left,
    right
}

public class manager_camara : MonoBehaviour
{
    public static manager_camara instance { get; private set; }

    [SerializeField] Vector2 coordenadasMovimiento = new Vector2(5.5f, 11);
    [SerializeField] float velMovimiento = 1;

    Transform camara_transform;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        camara_transform = GetComponent<Transform>();
    }

    public void MoverCamara(Direccion dir)
    {
        Vector3 poscicionNueva;

        switch (dir)
        {
            case Direccion.up:
                poscicionNueva = new Vector3(transform.position.x,transform.position.y + coordenadasMovimiento.y, transform.position.z);
                break;
            case Direccion.down:
                poscicionNueva = new Vector3(transform.position.x, transform.position.y - coordenadasMovimiento.y, transform.position.z);
                break;
            case Direccion.left:
                poscicionNueva = new Vector3(transform.position.x - coordenadasMovimiento.x, transform.position.y, transform.position.z);
                break;
            case Direccion.right:
                poscicionNueva = new Vector3(transform.position.x + coordenadasMovimiento.x, transform.position.y, transform.position.z);
                break;
            default:
                poscicionNueva = transform.position;
                break;
        }

        transform.DOMove(poscicionNueva, velMovimiento, false);
    }
}
