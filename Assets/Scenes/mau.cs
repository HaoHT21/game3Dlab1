using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ColorChanger : MonoBehaviour
{
    [Header("Cài đặt")]
    public Renderer targetRenderer;  // Vật thể cần đổi màu
    public Button changeColorButton; // Nút bấm trong UI
    public float changeInterval = 0.5f; // Thời gian giữa mỗi lần đổi màu

    private bool isChanging = false;
    private Coroutine colorCoroutine;

    void Start()
    {
        // Gắn sự kiện vào nút
        if (changeColorButton != null)
            changeColorButton.onClick.AddListener(OnButtonClick);

        // Nếu chưa chỉ định, tự tìm Renderer của vật thể
        if (targetRenderer == null)
            targetRenderer = GetComponent<Renderer>();
    }

    void OnButtonClick()
    {
        // Khi bấm nút, bật/tắt chế độ đổi màu
        if (!isChanging)
        {
            colorCoroutine = StartCoroutine(ChangeColors());
            isChanging = true;
        }
        else
        {
            StopCoroutine(colorCoroutine);
            isChanging = false;
        }
    }

    IEnumerator ChangeColors()
    {
        while (true)
        {
            Color newColor = new Color(
                Random.value, // đỏ
                Random.value, // xanh lá
                Random.value  // xanh dương
            );

            targetRenderer.material.color = newColor;
            yield return new WaitForSeconds(changeInterval);
        }
    }
}
