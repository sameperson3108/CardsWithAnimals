using UnityEngine;

public class Card : MonoBehaviour
{
    public string _name;
    public string _suit;
    public int _value;
    public Sprite _sprite;

    public Card(string _name, string _suit, int _value, Sprite _sprite)
    {
        this._name = _name;
        this._suit = _suit;
        this._value = _value;
        this._sprite = _sprite;
    }
}
