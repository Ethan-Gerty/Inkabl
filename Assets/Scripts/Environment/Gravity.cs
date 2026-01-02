using UnityEngine;

public class Gravity : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private float apexVel = 1.5f;
    [SerializeField] private float defaultGravity = 1f;
    [SerializeField] private float downGravity = 2.25f;



    private void Awake()
    {
        if (rb == null) rb = gameObject.GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (rb == null || rb.bodyType != RigidbodyType2D.Dynamic)
            return;

        if (rb.linearVelocityY > apexVel) { rb.gravityScale = defaultGravity; }
        else if (rb.linearVelocityY <= apexVel) { rb.gravityScale = downGravity; }
    }
}
