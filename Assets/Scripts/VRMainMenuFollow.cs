using UnityEngine;

using UnityEngine;

public class VRMainMenuFollow : MonoBehaviour
{
    [Header("Камера та дистанція")]
    [SerializeField] private Transform targetCamera;
    [SerializeField] private float distance = 1.75f;
    [SerializeField] private float heightOffset = -0.05f;
    [SerializeField] private float followSpeed = 6.0f;

    [Header("Провайдери руху (вимкнути до натискання 'Почати')")]
    [SerializeField] private Behaviour[] locomotionComponentsToDisable;

    private bool isFollowing = true;

    private void Awake()
    {
        if (targetCamera == null && Camera.main != null)
        {
            targetCamera = Camera.main.transform;
        }

        SetLocomotionEnabled(false);
    }

    private void LateUpdate()
    {
        if (!isFollowing || targetCamera == null) return;

        Vector3 flatForward = targetCamera.forward;
        flatForward.y = 0f;
        if (flatForward.sqrMagnitude < 0.0001f)
        {
            flatForward = Vector3.forward;
        }
        flatForward.Normalize();

        Vector3 desiredPosition = targetCamera.position
            + flatForward * distance
            + Vector3.up * heightOffset;

        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * followSpeed);

        Vector3 lookDirection = transform.position - targetCamera.position;
        if (lookDirection.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * followSpeed);
        }
    }

    // Викликайте цей метод з кнопки "Почати"
    public void StartFromMainMenu()
    {
        isFollowing = false;
        SetLocomotionEnabled(true);
        gameObject.SetActive(false);
    }

    private void SetLocomotionEnabled(bool enabledState)
    {
        if (locomotionComponentsToDisable == null) return;

        foreach (var comp in locomotionComponentsToDisable)
        {
            if (comp != null)
            {
                comp.enabled = enabledState;
            }
        }
    }
}