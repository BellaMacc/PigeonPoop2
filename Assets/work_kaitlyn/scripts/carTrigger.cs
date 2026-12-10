using UnityEngine;
using UnityEngine.Rendering;

public class carTrigger : MonoBehaviour
{
    public carMovement car;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "npc" ||  other.tag == "carBody")
        {
            car.stop = true;
            Invoke("failSafe", 7);
        }
        else if (other.tag == "car")
        {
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
                car.turn();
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

    private void failSafe()
    {
        if (car.stop)
        {
            car.stop = false;
        }
    }
}
