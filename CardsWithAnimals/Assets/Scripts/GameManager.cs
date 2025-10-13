using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Deck _deck;
    public Transform _playerHand;
    public GameObject _cardPrefab;

    private void Start()
    {
        for (int i = 0; i < 6; i++)
        {
            Card _newCard = _deck.Draw();
            GameObject _cardObj = Instantiate(_cardPrefab, _playerHand);
            _cardObj.GetComponent<CardDisplay>().SetCard(_newCard);
        }
    }
}
