using NUnit.Framework.Constraints;
using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.UIElements;

public class npcMovement : MonoBehaviour
{
    public bool moveX;
    public bool movePos;
    public float speed;
    public int moveDirection = 0;
    Material ogMat;
    public Material poopMat;
    public bool stop = false;
    public GameObject head;
    public RenderTexture texture;
    public poopCamTexture poopCam;

    public AudioSource sound;

    public bool isFan;
 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ogMat = head.GetComponent<Renderer>().material;
    }

    // Update is called once per frame
    void Update()
    {
        if (stop == true)
        {
            return;
        }

        //get position
        Vector3 newCord = transform.position;

        //makes it stop
        if (moveDirection != 0)
        {
            return;
        }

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
        newCord.y = 0.85f;
        transform.position = newCord;
    }

    void OnTriggerEnter(Collider intersection)
    {
        //if you get to a corner intersection
        if (intersection.CompareTag("corner"))
        {
            transform.position = intersection.transform.position;
            //checks which way the road allows
            bool posX = intersection.gameObject.GetComponent<roadRestrictions>().posX;
            bool negX = intersection.gameObject.GetComponent<roadRestrictions>().negX;
            bool posZ = intersection.gameObject.GetComponent<roadRestrictions>().posZ;
            bool negZ = intersection.gameObject.GetComponent<roadRestrictions>().negZ;

            //sees if the way isnt allowed
            bool wrongWay = true;

            //loops until right direction
            while (wrongWay == true)
            {
                //generates random direction
                int newDirection = Random.Range(0, 4);

                //goes through all direction cases
                switch (newDirection)
                {
                    //go posx
                    case 0:
                        if (posX)
                        {
                            //dont turn around
                            if(moveX && !movePos)
                            {
                                break;
                            }
                            moveX = true;
                            movePos = true;
                            wrongWay = false;
                            transform.eulerAngles = new Vector3(0f, 180f, 0f);

                        }
                        break;
                    //go negX
                    case 1:
                        if (negX)
                        {
                            //dont turn around
                            if (moveX && movePos)
                            {
                                break;
                            }

                            moveX = true;
                            movePos = false;
                            wrongWay = false;
                            transform.eulerAngles = new Vector3(0f, 0f, 0f);
                        }

                        break;
                    //go posZ
                    case 2:
                        if (posZ)
                        {
                            //dont turn around
                            if (!moveX && movePos)
                            {
                                break;
                            }

                            moveX = false;
                            movePos = true;
                            wrongWay = false;
                            transform.eulerAngles = new Vector3(0f, 90f, 0f);
                        }
                        break;
                    //go negZ
                    case 3:
                        if (negZ)
                        {
                            //dont turn around
                            if (!moveX && !movePos)
                            {
                                break;
                            }

                            moveX = false;
                            movePos = false;
                            wrongWay = false;
                            transform.eulerAngles = new Vector3(0f, 270f, 0f);
                        }
                        break;
                    //ruh roh thats not right
                    default:
                        break;
                }
            }
        }
        if (intersection.tag == "sideRoad" || intersection.tag == "mainRoad")
        {
            newPos();
        }
    }

    int checkTraffic()
    {
        return (1);
    }

    void newPos()
    {
        //get manager script from parent
        npcManager manager = GetComponentInParent<npcManager>();
        if (manager != null)
        {
            //get the number of children
            int childCount = manager.startLocations.transform.childCount;

            //if there are children then pick random child
            if (childCount > 0)
            {
                //pick random start location and move there
                int randomLoc = Random.Range(0, childCount);
                Transform randChild = manager.startLocations.transform.GetChild(randomLoc);
                transform.position = randChild.position;

                //if on side road move negatively along x
                if (randChild.CompareTag("sideRoad"))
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
    public void gotHit()
    {
        stop = true;

        Debug.Log("Ive Been Hit!!");

        head.GetComponent<Renderer>().material = poopMat;

        poopCam.switchCam(texture);

        sound.Play();

        Invoke("resetWalk", 3);
    }

    void resetWalk()
    {
        stop = false;
        head.GetComponent<Renderer>().material = ogMat;
    }
}
