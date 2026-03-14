using System.Collections;
using UnityEngine;

public class BirdController : MonoBehaviour
{
    [SerializeField] private float jumpForce = 7.0f;
    [SerializeField] private Animator animator;
    
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Jump on Space key or Left Mouse Click
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            Jump();
        }
    }

    private void Jump()
    {
        rb.linearVelocity = Vector2.up * jumpForce;
        StartCoroutine(TriggerJumpAnimation(0.15f));
    }

    private IEnumerator TriggerJumpAnimation(float duration)
    {
        if (animator != null)
        {
            animator.SetBool("jumping", true);
            yield return new WaitForSeconds(duration);
            animator.SetBool("jumping", false);
        }
    }
}
