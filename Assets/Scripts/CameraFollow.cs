using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    public GameObject target;
    public float CameraSpeed;
    public float CameraDistance;
    



    void Start()
    {
        
    }

    
    void Update()
    {
        CameraMovement();
    }
    public void CameraMovement()
    {
        Vector3 targetPosition = target.transform.position + new Vector3(0, 0, -CameraDistance);
        transform.position = Vector3.Lerp(transform.position, targetPosition, CameraSpeed * Time.deltaTime);
    }






}
