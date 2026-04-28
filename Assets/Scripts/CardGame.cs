using UnityEngine;
using System.Collections.Generic;

public class CardGame : MonoBehaviour
{
    [Header("Game Settings")]
    public int pairCount = 10;        // 10 입력 시 20개 생성
    public GameObject cardPrefab;
    public Transform gridParent;

    [Header("Resources")]
    public List<Sprite> sprites = new List<Sprite>();

    private List<Card> cards = new List<Card>();
    private Card firstCard = null;
    private Card secondCard = null;
    private bool isChecking = false;

    void Start()
    {
        startGame();
    }

    void startGame()
    {
        // 1. 기존 카드 제거
        foreach (Transform child in gridParent) Destroy(child.gameObject);
        cards.Clear();

        // 2. 총 카드 수 계산 및 번호 리스트 생성
        int totalCards = pairCount * 2;
        List<int> pairNumbers = GeneratePairNumbers(totalCards);

        // 3. 카드 생성 및 할당
        for (int i = 0; i < totalCards; i++)
        {
            GameObject go = Instantiate(cardPrefab, gridParent);
            Card cardScript = go.GetComponent<Card>();
            cardScript.cardGame = this;
            cards.Add(cardScript);

            // 데이터 할당
            int number = pairNumbers[i];
            cardScript.SetCardNumber(number);

            if (sprites.Count > 0)
            {
                cardScript.SetImage(sprites[number % sprites.Count]);
            }

            cardScript.isFront = false;
        }
    }

    void CheckCard()
    {
        isChecking = true;

        if (firstCard.number == secondCard.number)
        {
            firstCard.ChangeColor(Color.red);
            secondCard.ChangeColor(Color.red);
            firstCard.isMatched = true;
            secondCard.isMatched = true;
            ResetSelection();
        }
        else
        {
            Invoke("HideCard", 1.0f);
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

    void HideCard()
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

        // 전체 카드 수(pairCount * 2) 기준으로 셔플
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