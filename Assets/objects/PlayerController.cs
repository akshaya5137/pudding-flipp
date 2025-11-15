using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{   private Rigidbody rb;
    private InputSystem inputActions;
    private bool gravityFlipped;

    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private GameObject gameFinishScreen;


    [Header("Movement Settings")]
    public float forwardSpeed = 12f;
    public float gravityStrength = 80f;

    void Awake()
    {
        inputActions = new InputSystem();
    }


    void Start()
    {
        
        rb = GetComponent<Rigidbody>();

        // Make sure Rigidbody won't tip over on X or Y (only allow rotation about Z for flipping)
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY;

        // center of mass sensible (assumes model pivot is at center)
        rb.centerOfMass = Vector3.zero;

        Physics.gravity = new Vector3(0, -gravityStrength, 0);

        // Link input events
        inputActions.Player.Flip.performed += ctx => FlipGravity();
        inputActions.UI.Pause.performed += ctx => TogglePause();
    }

    void Update()
    {  
        // STOP PLAYER WHEN GAME IS PAUSED / GAME OVER / GAME FINISH
        if (PauseMenu.pauseState)
        {
            rb.linearVelocity = Vector3.zero;  // freeze movement
            return;
        }

        // Auto-run along X-axis
        rb.linearVelocity = new Vector3(
            forwardSpeed,
            rb.linearVelocity.y,
            0f
        );
}

    void FixedUpdate()
    {
       rb.angularVelocity = Vector3.zero;
    }

     private void OnTriggerEnter(Collider other)
    {
        HandleHit(other.gameObject, other.gameObject.layer);
    }

    // Handle physics collisions (if spikes are not triggers)
    private void OnCollisionEnter(Collision collision)
    {
        HandleHit(collision.gameObject, collision.gameObject.layer);
    }

    // single handler used by both trigger and normal collisions
    private void HandleHit(GameObject otherObj, int otherLayer)
    {
        if (otherLayer == LayerMask.NameToLayer("Kill"))
        {
            PauseMenu.pauseState = true;

            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;   // freeze completely

            gameOverScreen.SetActive(true);
        }
        else if (otherLayer == LayerMask.NameToLayer("Win"))
        {
            PauseMenu.pauseState = true;

            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;

            gameFinishScreen.SetActive(true);
        }
    }


    private void FlipGravity()
    {
        gravityFlipped = !gravityFlipped;

        // Invert gravity direction
        Physics.gravity = new Vector3(0, gravityFlipped ? gravityStrength : -gravityStrength, 0);

        // Remove any spin and keep rotation frozen so the player doesn't visually turn.
        rb.angularVelocity = Vector3.zero;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        // Rotate player visually 180 degrees
        //transform.Rotate(180f, 0f, 0f);

        Debug.Log("Gravity Flipped!");
    }

    private void TogglePause()
    {
        bool isPaused = Time.timeScale == 0;
        Time.timeScale = isPaused ? 1 : 0;

        Debug.Log(isPaused ? "Game Resumed" : "Game Paused");
    }



    private void OnDestroy()
    {
        inputActions.Player.Disable();
    }
    private void OnEnable() => inputActions.Enable();
    private void OnDisable() => inputActions.Disable();
}
