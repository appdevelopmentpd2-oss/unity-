using UnityEngine;

public class mimu : MonoBehaviour
{

    public float speed;
    public float TimeNSpeed;
    public GameObject projectile;
    public float x;
    public float y;
    public Vector3 direction;
    public GameObject EVIL;
    public int ProjectileClock;
    public float timerForProjectiles;
   

    public bool movement;
    public bool shootProjectiles;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {





        if (movement)
        {
            TimeNSpeed = Time.deltaTime * speed;
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                transform.position += new Vector3(-1f, 0f, 0f) * TimeNSpeed;
                x = -1;
            }
            if (Input.GetKey(KeyCode.RightArrow))
            {
                transform.position += new Vector3(1f, 0f, 0f) * TimeNSpeed;
                x = 1;
            }
            if (Input.GetKey(KeyCode.UpArrow))
            {
                transform.position += new Vector3(0f, 1f, 0f) * TimeNSpeed;
                y = 1;
            }
            if (Input.GetKey(KeyCode.DownArrow))
            {
                transform.position += new Vector3(0f, -1f, 0f) * TimeNSpeed;
                y = -1;
            }

            direction = new Vector3(x, y, transform.position.z).normalized;

            if (direction.magnitude > 0.001)
            {
                Debug.Log("shits working");

            }
        }





        if (shootProjectiles)
        {
            if (timerForProjectiles > ProjectileClock)
            {
                Debug.Log("ima firin my lazar!!!");
                Instantiate(EVIL, transform.position, Quaternion.identity);
                timerForProjectiles = 0;
            }
            timerForProjectiles += Time.deltaTime;
        }










    }
}
