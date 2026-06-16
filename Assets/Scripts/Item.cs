using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    [Header("회전 속도 설정")]
    [SerializeField] private Vector3 rotationSpeed = new Vector3(0f, 180f, 0f);        // 평상시 회전 속도
    [SerializeField] private Vector3 triggerRotationSpeed = new Vector3(0f, 1380f, 0f); // 획득 시 회전 속도 (더 빠르게)
    [SerializeField] private float floatSpeed = 1.5f;                                  // 획득 시 위로 떠오르는 속도
    [SerializeField] private float destroyDelay = 1.0f;                                // 몇 초 뒤에 파괴할 것인가 (1초)

    private bool isTriggering = false;
    private Collider itemCollider;

    void Start()
    {
        // 중복 획득 방지를 위해 내 콜라이더 컴포넌트를 미리 가져옴
        itemCollider = GetComponent<Collider>();
    }

    void Update()
    {
        // 평상시에는 지정된 속도로 계속 회전
        if (!isTriggering)
        {
            transform.Rotate(rotationSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // 이미 누군가 먹었다면 통과 (중복 처리 방지)
        if (isTriggering) return;

        // 플레이어 태그 검사 (필요시 활성화)
        // if (!other.CompareTag("Player")) return;

        isTriggering = true;

        // 1. 먹는 순간 즉시 콜라이더를 꺼서 두 번 먹히는 버그를 원천 차단
        if (itemCollider != null) itemCollider.enabled = false;

        // 2. 점수 추가
        if (GameController.instance != null)
        {
            GameController.instance.AddScore(5); 
        }

        // 3. 연출 시작 (빠르게 돌며 위로 뜨기)
        StartCoroutine(ItemCollectedRoutine());
    }

    private IEnumerator ItemCollectedRoutine()
    {
        float elapsed = 0f;

        while (elapsed < destroyDelay)
        {
            elapsed += Time.deltaTime;

            // 매 프레임마다 획득 시 회전 속도로 돌리기
            transform.Rotate(triggerRotationSpeed * Time.deltaTime);

            // 매 프레임마다 살짝 위로 띄우기
            transform.Translate(Vector3.up * floatSpeed * Time.deltaTime, Space.World);

            yield return null; // 다음 프레임까지 대기
        }

        // 연출 시간이 다 끝나면 오브젝트 파괴
        Destroy(gameObject);
    }
}