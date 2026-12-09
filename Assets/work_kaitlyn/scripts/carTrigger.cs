using UnityEngine;
using UnityEngine.Rendering;

public class carTrigger : MonoBehaviour
{
    public carMovement car;
    bool turnStarted;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        turnStarted = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "npc" ||  other.tag == "carBody")
        {
            if (turnStarted)
            {
                return;
            }
            car.stop = true;
        }
        else if (other.tag == "car")
        {
            if (turnStarted)
            {
                return;
            }
            if (car.moveX)
            {
                car.stop = true;
            }
        }
        else if (other.tag == "wall")
        {
            car.newPos();
        }
        else if (other.tag == "turn")
        {
            Debug.Log("hit corner");
            if (car.moveX == false && car.movePos == false)
            {
                return;
            }
            else if (car.moveX == true && (transform.parent.position.x > 100f || transform.parent.position.x < -300f))
            {
                return;
            }
            else
            {
                turnStarted = true;
                Invoke("turn", 0.5f);
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "npc" || other.tag == "car" || other.tag == "carBody")
        {
            car.stop = false;
        }
    }

    void turn()
    {
        turnStarted = false;
        car.turn();
    }
}
