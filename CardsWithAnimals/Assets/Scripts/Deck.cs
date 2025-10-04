using UnityEngine;
using System.Collections.Generic;

public class Deck : MonoBehaviour
{
    public List<Card> _cards = new List<Card>();
    public Sprite[] _cardSprites;

    private string[] _suits = { "Черви", "Бубны", "Пики", "Крести" };
    private string[] _ranks = { "6", "7", "8", "9", "10", "Валет", "Дама", "Король", "Туз" };

    private void Awake()
    {
        CreateDeck();
        Shuffle();
    }

    void CreateDeck()
    {
        _cards.Clear();
        int _spriteIndex = 0;

        foreach (string _suit in _suits)
        {
            for (int i = 0; i < _ranks.Length; i++)
            {
                string _name = _ranks[i] + "_" + _suit;
                Sprite _sprite = _cardSprites[_spriteIndex++];
                _cards.Add(new Card(_name, _suit, i + 6, _sprite));
            }
        }
    }

    public void Shuffle()
    {
        for (int i = 0; i < _cards.Count; i++)
        {
            Card temp = _cards[i];
            int _randomIndex = Random.Range(i, _cards.Count);
            _cards[i] = _cards[_randomIndex];
            _cards[_randomIndex] = temp;
        }
    }

    public Card Draw()
    {
        if (_cards.Count == 0) return null;
        Card _card = _cards[0];
        _cards.RemoveAt(0);
        return _card;
    }
}
