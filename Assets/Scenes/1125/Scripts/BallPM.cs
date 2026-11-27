using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class BallPM: MonoBehaviour
{
    public bool canMove = false;
    [SerializeField] float accSpeed = 1.0f;
    [SerializeField] float maxSpeed = 10.0f;
    [SerializeField] float spdDecayRate = 0.005f;

    [SerializeField] Transform visualMesh;
    GameObject player;

    Vector3 curDir;
    Vector3 dirSpeed;
    float curDirSpeed;
    float radius;

    // tart is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        radius = visualMesh.lossyScale.x * 0.5f;
        player = GetComponent<GameObject>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!canMove) return;

        curDir = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));

        if (dirSpeed.magnitude < maxSpeed)
            dirSpeed += curDir * Time.deltaTime * accSpeed;

        float distance = dirSpeed.magnitude;

        transform.position += dirSpeed;

        if (distance < 0.0001f) return;

        Vector3 axis = Vector3.Cross(Vector3.up, dirSpeed / distance);

        float angle = distance / radius * Mathf.Rad2Deg;

        visualMesh.rotation = Quaternion.AngleAxis(angle, axis) * visualMesh.rotation; // 매쉬 회전

        dirSpeed = dirSpeed * (1-spdDecayRate);
    }
}
