using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class GridControlls : MonoBehaviour
{

    [SerializeField] private Camera cam;

    private Vector3 lastPosition;

    [SerializeField]
    private LayerMask placmentLayer;


    public event Action OnClicked, OnExit;


    private void Update()
    {


        



        if (Input.GetMouseButtonDown(0))
        {
            OnClicked?.Invoke();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OnExit?.Invoke();
        }
    }


    public bool IsPointerOverUI() => EventSystem.current.IsPointerOverGameObject();

    public Vector3 GetMousePositionOnMap()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = cam.nearClipPlane;

        Ray ray = cam.ScreenPointToRay(mousePos);

        RaycastHit hit;

        if(Physics.Raycast(ray,out hit, 100, placmentLayer))
        {

            lastPosition = hit.point;

        }




        return lastPosition;
    }





}
