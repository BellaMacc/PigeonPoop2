using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;
using static UnityEngine.InputSystem.LowLevel.InputStateHistory;

public class carMovement : MonoBehaviour
{
    public bool moveX;
    public bool movePos;
    public float speed;
    public bool stop;

    public GameObject startpos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     
    }

    // Update is called once per frame
    void Update()
    {
        if (stop)
        {
            return;
        }

        Vector3 newCord = transform.position;

        //if moving z
        if (moveX == false)
        {
            //moving neg
            if (movePos == false)
            {
                newCord.z -= speed;
            }
            //moving pos
            else
            {
                newCord.z += speed;
            }
        }
        //if moving x
        else
        {
            //moving neg
            if (movePos == false)
            {
                newCord.x -= speed;
            }
            //moving pos
            else
            {
                newCord.x += speed;
            }
        }
        //set new position
        newCord.y = 0f;
        transform.position = newCord;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "npc"|| other.tag == "car")
        {
            stop = true;
        }
        else if (other.tag == "wall")
        {
            newPos();
            Debug.Log("hit wall");
        }
        else if (other.tag == "turn")
        {
            if(moveX==false && movePos == false)
            {
                return;
            }
            if (moveX)
            {
                moveX = false;
                movePos = false;
                transform.eulerAngles = new Vector3(0f, 90f, 0f);
            }
            else
            {
                moveX = true;
                movePos = false;
                transform.eulerAngles = new Vector3(0f, 0f, 0f);
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "npc" || other.tag == "car")
        {
            stop = false;
        }
    }

    private void newPos()
    {
        int childCount = startpos.transform.childCount;

        //if there are children then pick random child
        if (childCount > 0)
        {
            //pick random start location and move there
            int randomLoc = Random.Range(0, childCount);
            Transform randChild = startpos.transform.GetChild(randomLoc);
            transform.position = randChild.position;

            //if on side road move negatively along x
            if (randChild.transform.position.x > 300f )
            {
                moveX = true;
                movePos = false;
                transform.eulerAngles = new Vector3(0f, 0f, 0f);
            }
            //if on main road move positively along z
            else
            {
                moveX = false;
                movePos = true;
                transform.eulerAngles = new Vector3(0f, 90f, 0f);
            }
        }
    }
}
