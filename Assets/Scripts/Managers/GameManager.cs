using System;
using UnityEngine;

public enum ColourEnum
{
    Neutral,
    Red,
    Blue
}

public class GameManager : MonoBehaviour
{
    [field: SerializeField] public ColourEnum playerColour { get; private set; }
    public ActiveColours activeColours;
    public InactiveColours inactiveColours;

    public event Action<ColourEnum, ColourEnum> onColourChanged;



    private void Start()
    {
        SetPlayerColour(ColourEnum.Neutral);
    }



    public void SetPlayerColour(ColourEnum newColour)
    {
        onColourChanged?.Invoke(playerColour, newColour);
        playerColour = newColour;
    }
}


[Serializable] public class ActiveColours
{
    [SerializeField] public Color neutral;
    [SerializeField] public Color red;
    [SerializeField] public Color blue;
}
[Serializable] public class InactiveColours
{
    [SerializeField] public Color neutral;
    [SerializeField] public Color red;
    [SerializeField] public Color blue;
}