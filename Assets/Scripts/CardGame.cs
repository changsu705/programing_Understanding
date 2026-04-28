using UnityEngine;
using System.Collections.Generic;

public class CardGame : MonoBehaviour
{
    [Header("Game Settings")]
    public int pairCount = 10;        // [조건 1] 인스펙터에서 설정할 페어 개수
    public GameObject cardPrefab;    // 카드 프리팹
    public Transform gridParent;     // 카드가 생성될 부모 (Grid Layout Group 권장)

    [Header("Resources")]
    public List<Sprite> sprites = new List<Sprite>();

    private List<Card> cards = new List<Card>();
    private Card firstCard = null;
    private Card secondCard = null;
    private bool isChecking = false;

    void Start()
    {
        SetupGame();
    }

    void SetupGame()
    {
        // 1. [조건 1] 입력한 페어 개수만큼 카드 생성 (pairCount * 2)
        for (int i = 0; i < pairCount * 2; i++)
        {
            GameObject go = Instantiate(cardPrefab, gridParent);
            Card cardScript = go.GetComponent<Card>();
            cardScript.cardGame = this;
            cards.Add(cardScript);
        }

        // 2. 카드 번호 및 이미지 할당 (셔플 포함)
        List<int> pairNumbers = GeneratePairNumbers(cards.Count);
        for (int i = 0; i < cards.Count; i++)
        {
            int spriteIndex = pairNumbers[i] % sprites.Count; // 스프라이트 부족 방지
            cards[i].SetCard(pairNumbers[i], sprites[spriteIndex]);

            // 초기 상태는 모두 뒷면으로 설정
            cards[i].isFront = false;
        }
    }

    public void OnClickCard(Card card)
    {
        if (isChecking || card == firstCard) return;

        card.Flip(true);

        if (firstCard == null)
        {
            firstCard = card;
        }
        else
        {
            secondCard = card;
            CheckCard();
        }
    }

    void CheckCard()
    {
        isChecking = true;

        if (firstCard.number == secondCard.number)
        {
            // 정답 처리
            firstCard.ChangeColor(Color.gray); // 맞춘 카드는 약간 어둡게 표현 가능
            secondCard.ChangeColor(Color.gray);
            firstCard.isMatched = true;
            secondCard.isMatched = true;

            ResetSelection();
        }
        else
        {
            // 오답 시 1초 후 다시 뒤집기
            Invoke("HideCards", 1.0f);
        }
    }

    void HideCards()
    {
        firstCard.Flip(false);
        secondCard.Flip(false);
        ResetSelection();
    }

    void ResetSelection()
    {
        firstCard = null;
        secondCard = null;
        isChecking = false;
    }

    List<int> GeneratePairNumbers(int cardCount)
    {
        List<int> newCardNumbers = new List<int>();
        int pairs = cardCount / 2;

        for (int i = 0; i < pairs; i++)
        {
            newCardNumbers.Add(i);
            newCardNumbers.Add(i);
        }

        // 피셔-예이츠 셔플
        for (int i = newCardNumbers.Count - 1; i > 0; i--)
        {
            int rnd = Random.Range(0, i + 1);
            int temp = newCardNumbers[i];
            newCardNumbers[i] = newCardNumbers[rnd];
            newCardNumbers[rnd] = temp;
        }

        return newCardNumbers;
    }
}