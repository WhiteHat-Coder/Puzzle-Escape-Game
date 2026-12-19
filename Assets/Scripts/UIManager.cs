using Unity.VisualScripting;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    public GameObject handCursorTexture;
    public GameObject backImage;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetHandCursor(bool isHand)
    {
        handCursorTexture.gameObject.SetActive(isHand);
    }

    public void SetBackImage(bool isHand)
    {
        backImage.gameObject.SetActive(isHand);
    }


    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
}
