using System.Collections;
using TMPro;
using UnityEngine;

public class DamageNumber : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] float LifeTime = 0.3f;
    [SerializeField] float FadeSpeed = 1f;
    public Vector2 TextSpeed = new(0, 2);
    [HideInInspector] public string DamageNumberText = "-67";

    Rigidbody2D refRB;
    public Color TextColor { get; set; } = new(0,0,0,0);

    private void Start()
    {
        refRB = GetComponent<Rigidbody2D>();
        if (refRB == null)
        {
            Debug.LogError("no rigidbody found on damage numbers!");
            return;
        }
        refRB.linearVelocity = TextSpeed;
        if (TextColor != new Color(0,0,0,0)) 
            text.color = TextColor;
        text.text = DamageNumberText;
        StartCoroutine(WaitStartFadeOut());
    }

    IEnumerator WaitStartFadeOut()
    {
        yield return new WaitForSeconds(LifeTime);
        StartCoroutine(Fadeout());
    }

    IEnumerator Fadeout()
    {
        float timeElapsed = 0;
        while (timeElapsed < FadeSpeed)
        {
            timeElapsed += Time.deltaTime;
            text.color = new(text.color.r,text.color.g,text.color.b, Mathf.Lerp(1, 0, timeElapsed/FadeSpeed));
            yield return null;
        }
        Destroy(gameObject);
    }
}
