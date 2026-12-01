using System;
using UnityEngine;

public class PlacementSystem : MonoBehaviour
{
    [SerializeField] GameObject ghostPreview;
    [SerializeField] GridControlls gc;
    [SerializeField] private Grid grid;


    [SerializeField] private ScriptablesDataBaseSO odb;
    private int selectedObjectIndex = -1;


    private void Start()
    {
        StopPlacement();
    }

    public void StartPlacement(int ID)
    {
        StopPlacement();
        selectedObjectIndex = odb.objectsData.FindIndex(data => data.ID == ID);

        if(selectedObjectIndex < 0)
        {
            Debug.LogError($"NO ID found {ID}");
            return;
        }

        //activar el selector visual de celdas

        gc.OnClicked += PlaceStructure;
        gc.OnExit += StopPlacement;
    }

    private void PlaceStructure()
    {
        if (gc.IsPointerOverUI())
        {
            return;
        }


        Vector3 mousePosition = gc.GetMousePositionOnMap();
        Vector3Int gridPosition = grid.WorldToCell(mousePosition);
        GameObject newObject = Instantiate(odb.objectsData[selectedObjectIndex].Prefab);
        newObject.transform.position = grid.CellToWorld(gridPosition);



    }

    public void StopPlacement()
    {
        selectedObjectIndex = -1;
        //desactivar el selector visual de celdas

        gc.OnClicked -= PlaceStructure;
        gc.OnExit -= StopPlacement;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
           StartPlacement(0);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            StartPlacement(1);
        }





        if (selectedObjectIndex < 0)
        {
            return;
        }

        Vector3 mousePosition = gc.GetMousePositionOnMap();
        Vector3Int gridPosition = grid.WorldToCell(mousePosition);
        ghostPreview.transform.position = grid.CellToWorld(gridPosition);


    }








}
