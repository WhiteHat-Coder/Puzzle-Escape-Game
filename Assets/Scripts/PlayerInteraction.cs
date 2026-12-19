using UnityEngine;
using UnityEngine.Events;

public class PlayerInteraction : MonoBehaviour
{

    private Camera playerCamera;
    private Interactable currentInteractable;
    public float rotationSpeed = 5f;

    public float rayDistance = 2f;
    public UnityEvent OnView;
    public UnityEvent OnStopViewing;
    private Vector3 originPosition;
    private Quaternion originRotation;
    private bool isViewing;
    private bool canFinish;

    public Transform objectViewer;

    private void Start()
    {
        playerCamera = Camera.main;
    }

    private void Update()
    {
        CheckInteractable();
    }

    private void CheckInteractable()
    {

        if (isViewing)
        {
            if (currentInteractable.item.isGrabbable && Input.GetMouseButton(0))
            {
                RotateObject();
            }

            if (canFinish && Input.GetMouseButtonDown(1))
            {
                FinishViewing();
            }

            return;
        }

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance))
        {
            var interactable = hit.collider.GetComponent<Interactable>();

            if (interactable != null)
            {
                UIManager.instance.SetHandCursor(true);
                if (Input.GetMouseButtonDown(0))
                {
                    if (interactable.isMoving || interactable.item == null) return;
                    currentInteractable = interactable;
                    isViewing = true;
                    UIManager.instance.SetBackImage(false);
                    OnView?.Invoke();
                    Invoke(nameof(CanFinish), 1f);
                    if (currentInteractable.item.isGrabbable)
                    {
                        originPosition = currentInteractable.transform.position;
                        originRotation = currentInteractable.transform.rotation;

                        StartCoroutine(MoveObject(currentInteractable, objectViewer.position));
                    }
                }
            }
            else
            {
                UIManager.instance.SetHandCursor(false);
            }
        }
        else
        {
            UIManager.instance.SetHandCursor(false);
        }

    }

    private void CanFinish()
    {
        canFinish = true;
        UIManager.instance.SetBackImage(true);
    }

    private void FinishViewing()
    {
        canFinish = false;
        CancelInvoke(nameof(CanFinish));
        isViewing = false;
        UIManager.instance.SetBackImage(false);

        if (currentInteractable.item.isGrabbable)
        {
            StartCoroutine(MoveObject(currentInteractable, originPosition));
            currentInteractable.transform.rotation = originRotation;
        }
        OnStopViewing?.Invoke();
        currentInteractable = null;
    }

    private System.Collections.IEnumerator MoveObject(
    Interactable interactable, Vector3 targetPosition)
    {
        interactable.isMoving = true;
        const float duration = 1f;
        float elapsedTime = 0f;
        Vector3 startPosition = interactable.transform.position;

        while (elapsedTime < duration)
        {
            interactable.transform.position = Vector3.Lerp(
                startPosition, targetPosition, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        interactable.transform.position = targetPosition;
        interactable.isMoving = false;
    }

    private void RotateObject()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        currentInteractable.transform.Rotate(playerCamera.transform.up, -mouseX * rotationSpeed, Space.World);
        currentInteractable.transform.Rotate(playerCamera.transform.right, -mouseY * rotationSpeed, Space.World);
    }
}
