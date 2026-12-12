    using UnityEngine;
using UnityEngine.InputSystem;

public class PickupDrop : MonoBehaviour
{
    [Header("Components")]
    public GameObject cam;
    public Transform rightHandPos;

    [Header("Held items")]
    public GameObject heldItemRight;
        
    public bool hasItemRight = false;

    [Header("Raycast")]
    RaycastHit hit;
    public float pickupDistance;
    public LayerMask pickupLayer;


    private void Start()
    {
        cam = GameObject.FindGameObjectWithTag("MainCamera");
    }
    public void PickupItem()
    {
        //shoots raycast
        bool hasHit = Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, pickupDistance, pickupLayer);
        Debug.DrawRay(cam.transform.position, cam.transform.forward * 5, Color.red);
        //raycast checks hit object for the Pickup tag
        if(hasHit)
        {
            //if true, objects rigidbody becomes static
            hit.rigidbody.isKinematic = true;
            hit.collider.enabled = false;
            //childs the gameobject to the player
            hit.transform.SetParent(cam.transform);

            //then the objects position becomes the hand's position
            hit.transform.position = rightHandPos.position;

            //makes hasitem true
            hasItemRight = true;

            heldItemRight = hit.transform.gameObject;

            hit.transform.rotation = cam.transform.rotation;
            //object becomes Usable
        }

    }

    public void DropItem()
    {
        GameObject dropitem = null;

        //Checks for item in hand

        if(hasItemRight)
        {
            dropitem = heldItemRight;
            //Makes hasitem false
            hasItemRight = false;
            heldItemRight = null;
        }
        
        //unchilds the object in hand
        dropitem.transform.SetParent(null);
        //rigidbody becomes affected by gravity again
        dropitem.GetComponent<Rigidbody>().isKinematic = false;
        dropitem.GetComponent<Collider>().enabled = true;
        //Object becomes unusable

    }
    

    public void GetInput(InputAction.CallbackContext context)
    {

        if (context.performed && !hasItemRight)
        {
            PickupItem();
        }
        else if (context.performed && hasItemRight)
        {
            DropItem();
        }
    }
}
