using UnityEngine;

public class CardRotate : MonoBehaviour
{
    [SerializeField] GameObject RefUI = null;
    [SerializeField] GameObject CardBack = null;
    [Tooltip("Will play particle system if it exists. Does not error if it does not exist.")]
    [SerializeField] ParticleSystem CardParticle = null;
    [SerializeField] float CardRotateSpeed = 100;
    [SerializeField] float SizeWhenMouseOver = 1.35f;

    public enum RotateType
    {
        RotateOnMouseOver,
        RotateOnSpawn,
        RotateOnFunctionCall,
        DontRotate
    }

    bool isRotating = false;
    bool afterRotate = false;
    bool isMouseOver = false;
    public RotateType WhenRotate = RotateType.DontRotate;
    // Start is called before the first frame update
    void Start()
    {
        if (RefUI == null)
        {
            Debug.LogError("NO REFUI IDIOT");
        }
        if (!(WhenRotate == RotateType.DontRotate))
        {
            RefUI.SetActive(false);
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        if (WhenRotate == RotateType.RotateOnSpawn)
        {
            isRotating = true;
        }
    }
    void Update()
    {
        if (isRotating)
        {
            Rotate();
        }
        if (isMouseOver && afterRotate)
        {
            transform.localScale = new Vector3(SizeWhenMouseOver, SizeWhenMouseOver);
        }
        else if (transform.localScale.x != 1 && transform.localScale.y != 1 && afterRotate)
        {
            transform.localScale = new Vector3(1, 1);
        }
    }

    public void StartRotate()
    {
        if (WhenRotate == RotateType.RotateOnFunctionCall)
        {
            isRotating = true;
        }
    }

    private void Rotate()
    {
        transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y + (CardRotateSpeed * Time.deltaTime), 0);
        if (transform.rotation.eulerAngles.y >= 270 && !RefUI.activeSelf)
        {
            RefUI.SetActive(true);
            if (!(CardParticle == null))
            {
                CardParticle.Play();
            }
            Destroy(CardBack);
            afterRotate = true;
        }
        // Less than 0 in unity vvvvvvvvvvvvvvvvvvv
        if (transform.rotation.eulerAngles.y <= 181)
        {
            transform.rotation = Quaternion.identity;
            isRotating = false;
            
        }
    }

    // Update is called once per frame
    private void OnMouseEnter()
    {
        if (!afterRotate && WhenRotate == RotateType.RotateOnMouseOver)
        {
            isRotating = true;
            isMouseOver = true;
        }
    }

    private void OnMouseExit()
    {
        isMouseOver = false;
    }
}
