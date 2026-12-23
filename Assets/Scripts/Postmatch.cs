using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Postmatch : MonoBehaviour
{
    public UnityEvent onMatchEnd;
    public UnityEvent onReturnMenu;
    public Image wonImage;
    public TMP_Text wonText;
    public Opponent player;
    public OpponentPicker picker;
    
    private float _startEnter;
    private bool _locked = true;

    public void OnGameEnd(bool playerWon)
    {
        onMatchEnd?.Invoke();
        var opponent = playerWon ? player : picker.Get();
        _startEnter = Time.time;
        _locked = false;

        wonImage.sprite = opponent.headshot;
        wonText.text = opponent.Name;
    }
    
    private void Update()
    {
        if (!(Time.time - _startEnter > 4) || _locked) return;
        
        _locked = true;
        onReturnMenu?.Invoke();
    }
}