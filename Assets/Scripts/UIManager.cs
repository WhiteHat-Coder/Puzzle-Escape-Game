using Unity.VisualScripting;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    public GameObject handCursorTexture;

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


    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
}
