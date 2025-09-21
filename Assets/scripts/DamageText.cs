using UnityEngine;
using TMPro;

public class DamageText : MonoBehaviour
{
    public float floatSpeed = 1f;
    public float lifetime = 1f;
    private TMP_Text text;

    void Start()
    {
        text = GetComponent<TMP_Text>();
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += Vector3.up * floatSpeed * Time.deltaTime;
    }

    public void SetDamage(int damage)
    {
        if (text != null)
            text.text = damage.ToString();
    }
}
