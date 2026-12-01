using UnityEngine;

public class PlacementSystem : MonoBehaviour
{
    [SerializeField] GameObject ghostPreview;
    [SerializeField] GridControlls gc;
    [SerializeField] private Grid grid;


    private void Update()
    {
        Vector3 mousePosition = gc.GetMousePositionOnMap();
        Vector3Int gridPosition = grid.WorldToCell(mousePosition);
        ghostPreview.transform.position = grid.CellToWorld(gridPosition);



    }








}
