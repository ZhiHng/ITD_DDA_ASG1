/*
* Author: Zhi hng
* Date: 5 December 2026
* Description: Script for image tracking
*/

using TMPro;
using UnityEngine;

public class InformationModelScript : MonoBehaviour
{
    public string cardId;
    [SerializeField] GameObject canvas;
    void Start()
    {
        transform.localScale = new Vector3(5f, 5f, 5f);
        transform.localPosition = new Vector3(0f, 0.05f, 0f);
    }
    public void EditDescription()
    {
        print("information for card: " + cardId);
        GetComponentInChildren<TextMeshProUGUI>().text = CardDatabase.cards[cardId].description;
        canvas.SetActive(false);
    }
    public void ToggleDescriptionVisibility()
    {
        canvas.SetActive(!canvas.activeSelf);
        UIManager.instance.PlayAudioClip(0, 0.3f);
    }

    void Update()
    {
        if (canvas.activeSelf)
        {
            canvas.transform.LookAt(Camera.main.transform);
            canvas.transform.Rotate(0, 180, 0);
        }
    }
}
