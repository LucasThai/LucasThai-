using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerWeapon : MonoBehaviour
{


    [SerializeField] GameObject[] Lasers;
    [SerializeField] RectTransform crosshair;
    [SerializeField] Transform TargetPoint;
    [SerializeField] float TargetDistance = 10f; // Distance from the camera to the target point

    bool isFiring = false;

    void Start()
    {
        Cursor.visible = false; // Hide the cursor
    }

    private void Update()
    {
        ProcessFiring();
        MoveCrosshair();
        MoveTargetPoint();
        AimLaser();
    }

    public void OnFire(InputValue value)
    {
        isFiring = value.isPressed;
    }

    void ProcessFiring()
    {
        foreach (var laser in Lasers)
        {
            var emmissionModule = laser.GetComponent<ParticleSystem>().emission;
            emmissionModule.enabled = isFiring;
        }

    }

    void MoveCrosshair()
    {
        crosshair.position = Mouse.current.position.ReadValue(); // ✅ new Input System


    }
    void MoveTargetPoint()
    {
        Vector3 TargetPointPos = new Vector3(Mouse.current.position.ReadValue().x, Mouse.current.position.ReadValue().y, TargetDistance);
        TargetPoint.position = Camera.main.ScreenToWorldPoint(TargetPointPos);
    }
    void AimLaser()
    {
        foreach (var laser in Lasers)
        {
            Vector3 fireDirection = TargetPoint.position - this.transform.position;
            Quaternion rotation = Quaternion.LookRotation(fireDirection);
            laser.transform.rotation = rotation;
        }
    }



}

