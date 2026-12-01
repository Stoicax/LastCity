using UnityEngine;

public class GridControlls : MonoBehaviour
{

    [SerializeField] private Camera cam;

    private Vector3 lastPosition;

    [SerializeField]
    private LayerMask placmentLayer;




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
