using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider2D))]
public class EscapeTrigger : MonoBehaviour
{
    [Header("Íàñòğîéêè")]
    [SerializeField] private string wallId = "tunnel_wall";
    [SerializeField] private int requiredStage = 4;         
    [SerializeField] private string mainMenuScene = "MainMenu";

    [Header("Îïöèîíàëüíî")]
    [SerializeField] private float delayBeforeEnd = 2f;

    private bool _escaped = false;


    public void TryEscape()
    {
        if (_escaped) return;

        int currentStage = WallProgression.GetWallStage(wallId);

        if (currentStage >= requiredStage)
        {
            TriggerWin();
        }
        else
        {
            
        }
    }

    private void TriggerWin()
    {
        _escaped = true;
        Debug.Log("ÏÎÁÅÃ ÓÄÀËÑß!");

        GameState.Instance.SetFlag("game_won");

        Invoke(nameof(LoadMainMenu), delayBeforeEnd);
    }

    private void LoadMainMenu()
    {
        SceneManager.LoadScene(mainMenuScene);
    }
}