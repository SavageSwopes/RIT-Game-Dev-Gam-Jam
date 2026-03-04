using UnityEngine;

public class ChangeColor : MonoBehaviour
{
    [Header("Colors")]
    private SpriteRenderer sprite;
    [SerializeField] private Color idleColor;
    [SerializeField] private Color activeColor;

    [Header("Settings")]
    [SerializeField] private float fadeInSpeed = 7f;
    [SerializeField] private float fadeOutSpeed = 2f;

    public bool isSeen = false;

    private Color targetColor; //Color trying to be reached
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        sprite.color = idleColor;
        targetColor = idleColor;
    }

    private void FixedUpdate()
    {
        isSeen = false;
    }

    void Update()
    {
        float currentSpeed = (targetColor == activeColor) ? fadeInSpeed : fadeOutSpeed;
        //Color.Lerp calculates the color between A and B
        //Everyframe is a step closer to targetColor
        sprite.color = Color.Lerp(sprite.color, targetColor, Time.deltaTime * currentSpeed);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Contact");
            isSeen = true;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            targetColor = activeColor;
            isSeen = true;
        }
        else if (collision.gameObject.TryGetComponent(out ChangeColor other))
        {
            if (other.isSeen)
            {
                isSeen = true;
            }
        }
    }


    private void OnCollisionExit2D(Collision2D collision)
    {
        targetColor = idleColor;
    }
}
