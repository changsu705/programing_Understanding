using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    public float rotateY = 5f;
    public TextMeshProUGUI text;
    public bool isFront = true;
    private Quaternion flipRotation = Quaternion.Euler(0, 180f, 0);
    private Quaternion originRotation = Quaternion.Euler(0, 0, 0);
    public int number;
    public CardGame cardGame;
    public bool isMatched = false;

    void Update()
    {
        // 1. 회전 로직
        if (isFront)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, originRotation, rotateY * Time.deltaTime);
        }
        else
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, flipRotation, rotateY * Time.deltaTime);
        }

        // 2. [조건 2] 뒷면일 때 숫자 숨기기
        // y축 회전값이 90도 이상일 때는 카드의 뒷면이 보이는 상태이므로 텍스트를 비활성화합니다.
        float currentY = transform.eulerAngles.y;
        if (currentY > 90f && currentY < 270f)
        {
            if (text != null) text.gameObject.SetActive(false);
        }
        else
        {
            if (text != null) text.gameObject.SetActive(true);
        }
    }

    public void ClickCard()
    {
        if (isMatched || isFront) return; // 이미 맞췄거나 이미 앞면이면 무시
        cardGame.OnClickCard(this);
    }

    public void Flip(bool isFront)
    {
        this.isFront = isFront;
    }

    public void SetCard(int newNumber, Sprite sprite)
    {
        text = GetComponentInChildren<TextMeshProUGUI>();
        number = newNumber;
        text.text = number.ToString();
        GetComponent<Image>().sprite = sprite;
    }

    public void ChangeColor(Color newColor)
    {
        GetComponent<Image>().color = newColor;
    }
}