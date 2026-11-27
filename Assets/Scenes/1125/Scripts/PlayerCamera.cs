using UnityEngine;

public class PlayerFixedCamera : MonoBehaviour
{
    [SerializeField] GameObject mainCamera;   
    [SerializeField] Transform followTarget;
    [SerializeField] float yValue;
    [SerializeField] BoxCollider camBorder;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Camera cam = Camera.current;
    }

    // Update is called once per frame
    void Update()
    {
        mainCamera.transform.position = new Vector3(followTarget.position.x, yValue, followTarget.position.z);
        

    }
}
