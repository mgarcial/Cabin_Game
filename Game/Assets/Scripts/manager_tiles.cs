using UnityEngine;

public class manager_tiles : MonoBehaviour
{

    [SerializeField] TilesSO tileInicial;

    private void Awake()
    {
        CrearTile(tileInicial, Vector3.zero);
    }

    private void CrearTile(TilesSO tile, Vector3 posicion)
    {
        GameObject tileNueva;
        tileNueva = Instantiate(tile.tileBase, posicion, Quaternion.Euler(90 * tile.rotacion, 90, -90));
    }
}
