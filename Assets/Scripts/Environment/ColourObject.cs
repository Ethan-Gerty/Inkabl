using UnityEngine;

public class ColourObject : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Collider2D thisCollider;

    public ColourEnum colour = ColourEnum.Neutral;



    private void Awake()
    {
        if (gameManager == null) gameManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();

        if (spriteRenderer == null) spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        if (thisCollider == null) thisCollider = gameObject.GetComponent<Collider2D>();
    }

    private void Start()
    {
        gameManager.onColourChanged += CheckColourState;
    }



    private void CheckColourState(ColourEnum prevColour, ColourEnum newColour)
    {
        if (newColour == colour)
        {
            SetActive();
        } else
        {
            SetInactive();
        }
    }

    private void SetActive()
    {
        thisCollider.excludeLayers = LayerMask.GetMask("Nothing");

        switch (colour)
        {
            case ColourEnum.Neutral:
                spriteRenderer.color = gameManager.activeColours.neutral;
                break;
            case ColourEnum.Red:
                spriteRenderer.color = gameManager.activeColours.red;
                break;
            case ColourEnum.Blue:
                spriteRenderer.color = gameManager.activeColours.blue;
                break;
        }
    }

    private void SetInactive()
    {
        thisCollider.excludeLayers = LayerMask.GetMask("Player");

        switch (colour)
        {
            case ColourEnum.Neutral:
                spriteRenderer.color = gameManager.inactiveColours.neutral;
                break;
            case ColourEnum.Red:
                spriteRenderer.color = gameManager.inactiveColours.red;
                break;
            case ColourEnum.Blue:
                spriteRenderer.color = gameManager.inactiveColours.blue;
                break;
        }
    }
}
