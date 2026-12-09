using UnityEngine; 
using TMPro;

public class cookiescript : MonoBehaviour
{
    public TextMeshProUGUI cookiesAmountTexts;
    private int cookiesAmount = 0;
    private int multiplier = 2;
    private RectTransform rect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rect = GetComponent<RectTransform>();
    }

    // Update is called once per frame
    public void GainCookie ()
    {
        cookiesAmount++;
        cookiesAmountTexts.text = cookiesAmount.ToString();
        rect.sizeDelta += new Vector2 (1, 1);
    }

    public void Upgrade()
{
        multiplier *= 2;
     }
} 
