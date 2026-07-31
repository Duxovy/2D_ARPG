using UnityEngine;
using System;
using UnityEngine.InputSystem;
public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] InputActionReference interactRef;
    [SerializeField] float interactRadius = 2;
    public LayerMask interactableLayer;
    IInteractable currentInteractable;
    public event Action<IInteractable> OnInteractableChanged; // For UI Scripts
    void Update()
    {
        FindBestInteractable();
        if(interactRef.action.WasPressedThisFrame())
        {
            OnInteractInput();
        }
    }
    void FindBestInteractable()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, interactRadius, interactableLayer);
        IInteractable bestInteractable = null;
        float closestDistance = Mathf.Infinity;
        foreach (Collider2D collider in colliders)
        {
            IInteractable interactable = collider.GetComponent<IInteractable>();
            if (interactable != null)
            {
                float distance = Vector2.Distance(transform.position, collider.transform.position);
                if(distance < closestDistance)
                {
                    closestDistance = distance;
                    bestInteractable = interactable;
                }
            }
        }
        if(bestInteractable != currentInteractable)
        {
            currentInteractable = bestInteractable;
            OnInteractableChanged?.Invoke(currentInteractable);
        }
        Debug.Log(currentInteractable);
    }
    public void OnInteractInput()
    {
        if (currentInteractable != null)
        {
            currentInteractable.Interact(this.gameObject);
        }
    }
}