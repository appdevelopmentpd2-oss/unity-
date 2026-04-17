using UnityEngine;

public class sprite : MonoBehaviour
{


    public int speed;
    public float TimeNSpeed;
    public float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        TimeNSpeed = Time.deltaTime * speed;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > -1)
        {
            TimeNSpeed = Time.deltaTime * speed;
            timer = 0;
        }



        if (Input.GetKey(KeyCode.W))
        {
            transform.position += new Vector3(0f, 1f, 0f) * TimeNSpeed;
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.position += new Vector3(0f, -1f, 0f) * TimeNSpeed;
        }
        if (Input.GetKey(KeyCode.A))
        {
            transform.position += new Vector3(-1f, 0f, 0f) * TimeNSpeed;
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.position += new Vector3(1f, 0f, 0f) * TimeNSpeed;
        }





    }
}


