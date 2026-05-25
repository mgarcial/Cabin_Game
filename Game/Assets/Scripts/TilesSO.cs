using UnityEngine;

[CreateAssetMenu(menuName ="misSO/Tile")]
public class TilesSO : ScriptableObject
{
    public GameObject tileBase;
    [Range(0,4)] public int rotacion;
    public int xPos;
    public int xNeg;
    public int yPos;
    public int yNeg;
}
