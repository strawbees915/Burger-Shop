using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq;

public class StackOrderManager : MonoBehaviour
{
    [Header("Must-Have Items")]
    public Pickable bottomBun;
    public Pickable topBun;
    public Pickable[] mustHaveItems; // e.g., Patty

    [Header("Optional Items")]
    public Pickable[] optionalItems;
    public int randomOptionalCount = 1;

    [Header("UI")]
    public TMP_Text orderTextUI;
    public Button completeOrderButton;

    private List<Pickable> currentOrder = new List<Pickable>();

    void Start()
    {
        if (completeOrderButton != null)
        {
            completeOrderButton.gameObject.SetActive(false);
            completeOrderButton.onClick.AddListener(CompleteOrder);
        }

        GenerateOrder();
    }

    void Update()
    {
        CheckStackedOrder();
    }

    void GenerateOrder()
    {
        currentOrder.Clear();

        // Add buns
        currentOrder.Add(bottomBun);
        currentOrder.Add(topBun);

        // Add must-have items
        foreach (Pickable item in mustHaveItems)
            currentOrder.Add(item);

        // Add random optional items
        List<Pickable> temp = new List<Pickable>(optionalItems);
        for (int i = 0; i < randomOptionalCount && temp.Count > 0; i++)
        {
            int index = Random.Range(0, temp.Count);
            currentOrder.Add(temp[index]);
            temp.RemoveAt(index);
        }

        UpdateOrderText();
    }

    void UpdateOrderText()
    {
        if (orderTextUI == null) return;

        string text = "ORDER:\n";
        foreach (Pickable item in currentOrder)
        {
            if (item != null)
                text += "- " + item.gameObject.name + "\n";
        }

        orderTextUI.text = text;
    }

    void CheckStackedOrder()
    {
        if (completeOrderButton == null) return;

        // Only check items that still exist in the scene
        List<Pickable> itemsInScene = currentOrder.Where(p => p != null).ToList();

        // Button appears only if order is correct
        completeOrderButton.gameObject.SetActive(IsOrderCorrect(itemsInScene));
    }

    bool IsOrderCorrect(List<Pickable> itemsInScene)
    {
        // Must match total count
        if (itemsInScene.Count != currentOrder.Count)
            return false;

        // Check all required items exist
        foreach (Pickable req in currentOrder)
        {
            if (!itemsInScene.Contains(req))
                return false;
        }

        // Check buns stacked correctly
        var sorted = itemsInScene.OrderBy(p => p.transform.position.y).ToList();
        if (sorted[0] != bottomBun) return false;
        if (sorted[sorted.Count - 1] != topBun) return false;

        return true;
    }

    void CompleteOrder()
    {
        foreach (Pickable item in currentOrder)
        {
            if (item != null)
                Destroy(item.gameObject);
        }

        completeOrderButton.gameObject.SetActive(false);
        GenerateOrder();
    }
}


