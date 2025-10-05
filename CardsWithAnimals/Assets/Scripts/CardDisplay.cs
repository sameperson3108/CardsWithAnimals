using UnityEngine;
using UnityEngine.UI;

public class CardDisplay : MonoBehaviour
{
    public Image _img;
    private Card _cardData;

    public void SetCard(Card _card)
    {
        _cardData = _card;
        _img.sprite = _card._sprite;
    }

    public void OnClick()
    {
        Debug.Log("Выбрана карта" + _cardData.name);
    }
}
