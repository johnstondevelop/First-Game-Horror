using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Note : MonoBehaviour
{
    [TextArea(3, 10)]
    public string noteContent;
    public GameObject promptText;
    public GameObject notePanel;
    public TMP_Text noteText;
    public float lookDistance = 3f;

    private InputAction InteractAction;
    private bool playerInRange = false;
    private bool isReading = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InteractAction = InputSystem.actions.FindAction("Interact");
        promptText.SetActive(false);
        notePanel.SetActive(false);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            promptText.SetActive(false);
            notePanel.SetActive(false);
            isReading = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        bool lookingAt = playerInRange && IsLookingAtNote();

        if (InteractAction.WasPressedThisFrame() && (lookingAt || isReading))
        {
            isReading = !isReading;
            notePanel.SetActive(isReading);

            if (isReading)
            {
                noteText.text = noteContent;
            }
        }
        if (playerInRange)
        {
            promptText.SetActive(lookingAt && !isReading);
        }
    }
    bool IsLookingAtNote()
    {
        Transform cam = Camera.main.transform;
        Ray ray = new Ray(cam.position, cam.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, lookDistance, ~0, QueryTriggerInteraction.Ignore))
        {
            return hit.collider.gameObject == gameObject;
        }
        return false;
    }
}
