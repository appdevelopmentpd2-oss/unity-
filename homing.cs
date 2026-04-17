using UnityEngine;

public class homing : MonoBehaviour
{

    public Camera cam1;
    public Vector3 aim;
    public Vector3 mouse;
    public float speed;
    public float TimeNSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        TimeNSpeed = Time.deltaTime * speed;


        mouse = Input.mousePosition;
        aim = new Vector3(cam1.ScreenToWorldPoint(mouse).x, cam1.ScreenToWorldPoint(mouse).y,transform.position.z);
        transform.position = Vector3.MoveTowards(transform.position, aim, TimeNSpeed);




    }
}
