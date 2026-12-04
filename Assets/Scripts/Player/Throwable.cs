using UnityEngine;
using UnityEngine.InputSystem;

public class Throwable : MonoBehaviour
{
    [SerializeField] private Rigidbody objectToThrow;
    [SerializeField] private Transform throwPoint;
    [SerializeField] private float throwForce = 10f;
    [SerializeField] private float upwardForce = 2f;

    public void OnThrow(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        Rigidbody thrownObject = Instantiate(
            objectToThrow,
            throwPoint.position,
            throwPoint.rotation
        );

        Vector3 force = throwPoint.forward * throwForce + Vector3.up * upwardForce;
        thrownObject.AddForce(force, ForceMode.Impulse);
    }
}
