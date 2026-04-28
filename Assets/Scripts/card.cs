using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    public float rotateY = 10f;
    public TextMeshProUGUI text; // 인스펙터에서 미리 연결해두면 가장 좋습니다.
    public bool isFront = true;
    public int number;
    public CardGame cardGame;
    public bool isMatched = false;

    private Quaternion flipRotation = Quaternion.Euler(0, 180f, 0);
    private Quaternion originRotation = Quaternion.Euler(0, 0, 0);

    void Update()
    {
        if (isFront)
            transform.rotation = Quaternion.Slerp(transform.rotation, originRotation, rotateY * Time.deltaTime);
        else
            transform.rotation = Quaternion.Slerp(transform.rotation, flipRotation, rotateY * Time.deltaTime);

        // 뒷면일 때 숫자 숨기기
        float angle = transform.eulerAngles.y;
        if (text != null)
        {
            // 90도~270도 사이일 때 비활성화
            text.gameObject.SetActive(!(angle > 90f && angle < 270f));
        }
    }

    public void ClickCard()
    {
        if (!isMatched) cardGame.OnClickCard(this);
    }

    public void Flip(bool isFront)
    {
        this.isFront = isFront;
    }

    public void SetCardNumber(int newNumber)
    {
        // 핵심: text가 null이면 여기서 즉시 찾습니다.
        if (text == null)
        {
            text = GetComponentInChildren<TextMeshProUGUI>();
        }

        number = newNumber;

        if (text != null)
        {
            text.text = number.ToString();
        }
        else
        {
            Debug.LogError($"{gameObject.name}의 자식에서 TextMeshProUGUI를 찾을 수 없습니다!");
        }
    }

    public void SetImage(Sprite sprite)
    {
        GetComponent<Image>().sprite = sprite;
    }

    public void ChangeColor(Color newColor)
    {
        GetComponent<Image>().color = newColor;
    }
}