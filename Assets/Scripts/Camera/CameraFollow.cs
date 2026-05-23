using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Default Follow Settings")]
    public Vector3 offset = new Vector3(0f, 6f, -5f);
    public Vector3 rotationOffset = new Vector3(35f, 0f, 0f);

    [Header("Focus Point")]
    public Transform focusPoint;

    [Header("Smooth Settings")]
    public float followSpeed = 5f;
    public float focusSpeed = 8f;

    [Header("Return Smoothness")]
    public float returnSpeed = 3f;

    private bool wasFocusing;

    void LateUpdate()
    {
        if (player == null)
            return;

        bool isFocusing = Input.GetMouseButton(1);

        // =========================
        // FOCUS MODE
        // =========================
        if (isFocusing && focusPoint != null)
        {
            transform.position = Vector3.Lerp(
                transform.position,
                focusPoint.position,
                focusSpeed * Time.deltaTime
            );

            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                focusPoint.rotation,
                focusSpeed * Time.deltaTime
            );

            wasFocusing = true;
        }
        else
        {
            Vector3 targetPosition = player.position + offset;

            // Slower smoother return after releasing RMB
            float currentSpeed = wasFocusing ? returnSpeed : followSpeed;

            transform.position = Vector3.Lerp(
                transform.position,
                targetPosition,
                currentSpeed * Time.deltaTime
            );

            Quaternion targetRotation = Quaternion.Euler(rotationOffset);

            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                targetRotation,
                currentSpeed * Time.deltaTime
            );

            // Reset after camera gets close enough
            if (Vector3.Distance(transform.position, targetPosition) < 0.05f)
            {
                wasFocusing = false;
            }
        }
    }
}