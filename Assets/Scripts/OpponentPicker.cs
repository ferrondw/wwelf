using System;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OpponentPicker : MonoBehaviour
{
    public Opponent[] Opponents;
    public Image prematchCover;
    public Image healthIcon;
    public TMP_Text prematchText;
    public Player player;

    private Opponent _currentOpponent;

    public void Pick(int id)
    {
        _currentOpponent = Opponents[id];
        prematchCover.sprite = _currentOpponent.headshot;
        healthIcon.sprite = _currentOpponent.headshot;
        prematchText.text = _currentOpponent.Name;
        player.SetTarget(_currentOpponent.SceneObject);

        foreach (var op in Opponents)
        {
            op.SceneObject.SetActive(op == _currentOpponent);
        }
    }

    public Opponent Get()
    {
        return _currentOpponent;
    }
}

[Serializable, CanBeNull]
public class Opponent
{
    public string Name;
    public Sprite headshot;
    public GameObject SceneObject;
}