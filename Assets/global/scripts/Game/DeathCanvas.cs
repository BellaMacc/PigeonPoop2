using TMPro;
using UnityEngine;

public class DeathCanvas : MonoBehaviour
{
    [SerializeField] GameObject rootObject;
    [SerializeField] TextMeshProUGUI deathText;


    private void OnEnable()
    {
        rootObject.SetActive(false);
        GlobalGameEvents.OnDeathCall += WriteDeathMessage;
    }
    private void OnDisable()
    {
        rootObject.SetActive(false);
        GlobalGameEvents.OnDeathCall -= WriteDeathMessage;
    }
    public void WriteDeathMessage(BoundaryType type)
    {
        string message = null;

        switch (type)
        {
            case BoundaryType.City:
                message = "Look both ways before you... oh you're dead";
                break;
            case BoundaryType.Construction:
                message = "You got decapitated by a crane";
                break;

            case BoundaryType.River:
                message = "Pigeons Can't Swim :/";
                break;

            case BoundaryType.Sky:
                message = "Yeeted By A Plane";
                break;

            case BoundaryType.Train:
                message = "WOO WOOOOOOOOO dead pigeon";
                break;
        }

        deathText.text = message;
        rootObject.SetActive(true);
    }
}
