using UnityEngine;
using UnityEngine.InputSystem;
public class DriveScript : MonoBehaviour
{
    [SerializeField] float steerSpeed = 2;
     [SerializeField]float moveSpeed = .1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.wKey.isPressed)
        {
            Debug.Log("We are moving forward");
         }
      if (Keyboard.current.aKey.isPressed)
        {
            Debug.Log("We are moving left");
         }
          if (Keyboard.current.sKey.isPressed)
        {
            Debug.Log("We are moving backward");
         } if (Keyboard.current.dKey.isPressed)
        {
            Debug.Log("We are moving right");
         }
        transform.Rotate(0, 0, steerSpeed);
        transform.Translate(0, moveSpeed, 0);
    }
}
