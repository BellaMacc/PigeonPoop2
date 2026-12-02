using System;
using Unity.Cinemachine;
using UnityEngine;

public class CollisionDetectionScript : MonoBehaviour
{

    public event Action<BasicFoodObject> OnEat;
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        
        

        if (hit.collider.GetComponent<BasicFoodObject>() != null)
        {
            BasicFoodObject food = hit.collider.GetComponent<BasicFoodObject>();
            Debug.Log("I found food");
            OnEat?.Invoke(food);
        }

        if(hit.collider.GetComponent<ColliderBoundary>() != null)
        {
            Debug.Log("I hit a boundart");
            GlobalGameEvents.Instance.AnnounceDeath( hit.collider.GetComponent<ColliderBoundary>().GetBoundaryType() );
        }
    }
}
