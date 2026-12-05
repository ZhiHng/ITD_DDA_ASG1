/*
* Author: Zhi hng
* Date: 3 December 2026
* Description: Script for editing the prefab spawned when a card is scanned in information scene.
*/

using TMPro;
using UnityEngine;

public class CardInformationScript : MonoBehaviour
{
    [SerializeField] GameObject cardInfoParent;
    TextMeshProUGUI[] cardInfoTexts;
    void Awake()
    {
        cardInfoTexts = cardInfoParent.GetComponentsInChildren<TextMeshProUGUI>();
    }
    public void UpdateCardInfo(string cardId)
    {
        string cardName = CardDatabase.cards[cardId].name;

        string health = CardDatabase.cards[cardId].health.ToString();
        string damage = CardDatabase.cards[cardId].damage.ToString();
        string range = CardDatabase.cards[cardId].range.ToString();
        string attackCooldown = CardDatabase.cards[cardId].attackCooldown.ToString();
        string moveSpeed = CardDatabase.cards[cardId].moveSpeed.ToString();
        string attackType = "";
        if (CardDatabase.cards[cardId].areaDamage)
            attackType += "Area";
        else
            attackType += "Single";

        string cardStats = health + "\n" + damage + "\n" + range + "\n" + attackCooldown + "\n" + moveSpeed + "\n" + attackType;

        string mergeable;
        if (CardDatabase.cards[cardId].mergeable.Count == 0)
            mergeable = "Main Ingredients";
        else
            mergeable = "";

        foreach (string mergeCardId in CardDatabase.cards[cardId].mergeable)
        {
            if (mergeCardId == "U")
            {
                mergeable += "All";
                break;
            }
            mergeable += CardDatabase.cards[mergeCardId].name + "\n";
        }

        EffectType effect = CardDatabase.cards[cardId].effect;
        string effectText = "";
        switch(effect)
        {
            case EffectType.GiveMoney:
                effectText = "Gain $";
                break;

            case EffectType.Heal:
                effectText = "Increases health by ";
                break;

            case EffectType.AttackSpeedBoost:
                effectText = "Reduces attack cooldown by ";
                break;

            case EffectType.None:
                effectText = "None";
                break;
        }

        string effectValue = CardDatabase.cards[cardId].effectValue.ToString();
        string mergeEffect = effectText + effectValue;
        if (effectText == "None")
            mergeEffect = "None";

        string cardCost = "$" + CardDatabase.cards[cardId].cost.ToString();
        

        cardInfoTexts[0].text = cardName;
        cardInfoTexts[1].text = cardStats;
        cardInfoTexts[2].text = mergeable;
        cardInfoTexts[3].text = mergeEffect;
        cardInfoTexts[4].text = cardCost;
    }
}
