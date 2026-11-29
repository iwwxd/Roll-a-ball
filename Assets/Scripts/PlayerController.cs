
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public float speed = 0;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;

    private Rigidbody rb;
    private AudioSource audioSource;
    private int count;
    private float movementX;
    private float movementY;
    private Vector3 targetPos;
    [SerializeField] private bool isMoving = false;
    public ParticleSystem winCelebration;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();
        winTextObject.SetActive(false);
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();

        if (count >= 10)
        {
            winTextObject.SetActive(true);
            winCelebration.Play();

            Debug.Log("WIN PARTICLE ACTIVATED!");

            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
        }
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
        
        /* 
        /  other keyboard movement code
        */

        if (isMoving)
        {
            // Move the player towards the target position
            Vector3 direction = targetPos - rb.position;
            direction.Normalize();
            rb.AddForce(direction * speed);
        }
        // Stop moving the player if it is close to the target position
        if (Vector3.Distance(rb.position, targetPos) < 0.5f)
        {
            isMoving = false;
        }
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<AudioSource>().Play();

            Destroy(gameObject);

            winTextObject.gameObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Pickup"))
        {
            other.gameObject.SetActive(false);
            audioSource.Play();
            count = count + 1;

            SetCountText();
        }
    }
    private void Update()
    {
        if (Pointer.current.press.isPressed)
        {
            Debug.Log("Mouse Clicked");

        }
        else
        {
            isMoving = false; // Stop player movement
        }
        RaycastHit hit; // Define variable to hold ray cast hit information

        // Check if ray cast hits an object
        if (Physics.Raycast(ray, out hit))
        {
            targetPos = hit.point; // Set target position
            isMoving = true; // Start player movement
        }
    }
}
