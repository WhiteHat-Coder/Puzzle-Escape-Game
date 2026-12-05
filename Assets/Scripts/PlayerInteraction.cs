using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{

    private Camera playerCamera;
    private Interactable currentInteractable;
    private Vector3 originPosition;
    private Quaternion originRotation;
    private bool isViewing;

    public float rayDistance = 2f;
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
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance))
        {
            currentInteractable = hit.collider.GetComponent<Interactable>();
            if (currentInteractable != null
                && Input.GetMouseButtonDown(0)
                && currentInteractable.item != null
                && currentInteractable.item.isGrabbable)
            {
                originPosition = currentInteractable.transform.position;
                originRotation = currentInteractable.transform.rotation;
                isViewing = true;
                StartCoroutine(MoveObject(currentInteractable, objectViewer.position));
            }
        }
    }
    // private System.Collections.IEnumerator MoveObject(Interactable interactable, Vector3 targetPosition)
    // {
    //     float elapsedTime = 0f;
    //     float duration = 0.5f;
    //     Vector3 startingPosition = interactable.transform.position;
    //     Quaternion startingRotation = interactable.transform.rotation;

    //     while (elapsedTime < duration)
    //     {
    //         interactable.transform.position = Vector3.Lerp(startingPosition, targetPosition, elapsedTime / duration);
    //         interactable.transform.rotation = Quaternion.Lerp(startingRotation, Quaternion.identity, elapsedTime / duration);
    //         elapsedTime += Time.deltaTime;
    //         yield return null;
    //     }

    //     interactable.transform.position = targetPosition;
    //     interactable.transform.rotation = Quaternion.identity;
    // }

    private System.Collections.IEnumerator MoveObject(
    Interactable interactable, Vector3 targetPosition)
    {
        float timer = 0f;
        Vector3 startPosition = interactable.transform.position;

        while (timer < 1f)
        {
            timer += Time.deltaTime;
            interactable.transform.position = Vector3.Lerp(
                startPosition, targetPosition, timer);
            yield return null;
        }

        interactable.transform.position = targetPosition;
    }
}
