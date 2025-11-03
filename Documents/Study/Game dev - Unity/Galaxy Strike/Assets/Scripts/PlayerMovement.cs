using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float controlSpeed = 10f;
    [SerializeField] float xClampRange = 5f;
    [SerializeField] float yClampRange = 5f;
    [SerializeField] float controlPitchFactor = 5f; // This is not used in the current implementation, but can be used for future pitch adjustments.
    [SerializeField] float controlRollFactor = 20f;
    [SerializeField] float rotationSpeed = 5f;
    Vector2 movement; // Store the movement input



    void Update()
    {
        TranslationPosition();
        RotationProcess();
    }

    void TranslationPosition()
    {
        float xOffset = movement.x * controlSpeed * Time.deltaTime;
        float yOffset = movement.y * controlSpeed * Time.deltaTime;
        float RawxPos = transform.localPosition.x + xOffset;
        float RawyPos = transform.localPosition.y + yOffset;
        float clampedX = Mathf.Clamp(RawxPos, -xClampRange, xClampRange);
        float clampedY = Mathf.Clamp(RawyPos, -yClampRange, yClampRange);

        transform.localPosition = new Vector3(clampedX, clampedY, 0f);
    }

    public void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();
   

    } 
    
    void RotationProcess()
    {
        float pitch =  -controlPitchFactor * movement.y;
        float roll =  -controlRollFactor * movement.x;


        Quaternion targetRotation = Quaternion.Euler(pitch, 0f, roll); 
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, Time.deltaTime * rotationSpeed);
    
    }   
    
    

}
