using UnityEngine;
using UnityEngine.UI;

public class TimeSkip : MonoBehaviour
{

    [SerializeField] private Button Skiper;
    void Awake()
    {
        if (Skiper != null) Skiper.onClick.AddListener(Skipper);
    }
    //—кип 1 часа игры
    private void Skipper()
    {
        TimeManager.Instance.Advance(1);
    }
}
