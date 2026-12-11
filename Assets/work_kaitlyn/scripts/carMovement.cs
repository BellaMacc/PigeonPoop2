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
        float movementSpeed = speed * Time.deltaTime;

        //if moving z
        if (moveX == false)
        {
            //moving neg
            if (movePos == false)
            {
                newCord.z -= movementSpeed;
            }
            //moving pos
            else
            {
                newCord.z += movementSpeed;
            }
        }
        //if moving x
        else
        {
            //moving neg
            if (movePos == false)
            {
                newCord.x -= movementSpeed;
            }
            //moving pos
            else
            {
                newCord.x += movementSpeed;
            }
        }
        //set new position
        newCord.y = 0f;
        transform.position = newCord;
        
    }

    public void newPos()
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
            if (randChild.transform.position.z < -300f )
            {
                moveX = false;
                movePos = true;
                transform.eulerAngles = new Vector3(0f, 90f, 0f);
            }
            //if on main road move positively along z
            else
            {
                moveX = true;
                movePos = false;
                transform.eulerAngles = new Vector3(0f, 0f, 0f);
            }
        }
    }
    public void turn()
    {
        if (moveX)
        {
            moveX = false;
            movePos = false;
            transform.eulerAngles = new Vector3(0f, -90f, 0f);
        }
        else
        {
            moveX = true;
            movePos = false;
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
        }
    }
}
