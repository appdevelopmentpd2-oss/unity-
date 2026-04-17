using UnityEngine;

public class evilll : MonoBehaviour
{
    public Vector3 aim;
    public GameObject player;
    public int speed;

    public float timer;
    public int deathClock;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        aim = player.transform.position;
    }




    // Update is called once per frame
    void Update()
    {
        aim= player.transform.position;
        transform.position = Vector3.MoveTowards(transform.position, aim, Time.deltaTime*speed);



        timer += Time.deltaTime;
        if (timer > deathClock)
        {
            Destroy(gameObject);
        }
    }
}
