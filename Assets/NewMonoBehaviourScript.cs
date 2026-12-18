
using UnityEngine;
using TMPro;

public class Shop : MonoBehaviour
{
    public TMP_Text cartText;

    string[] names = { "Apple", "Bread", "Milk", "Cheese" };
    int[] prices = { 50, 80, 100, 150 };
    int[] cart = new int[4];

    int GetTotal()
    {
        int total = 0;

        for (int i = 0; i < cart.Length; i++)
            total += prices[i] * cart[i];

        return total;
    }

    void AddToCart(int index, ref int total)
    {
        cart[index]++;
        total = GetTotal();
    }

    public void Buy(int index)
    {
        int total = 0;
        AddToCart(index, ref total);
        UpdateCart();
    }

    public void NextDay()
    {
        for (int i = 0; i < prices.Length; i++)
            prices[i] *= 2;

        UpdateCart();
    }

    void UpdateCart()
    {
        string result = "Корзина:\n";

        for (int i = 0; i < cart.Length; i++)
        {
            if (cart[i] > 0)
                result += names[i] + " x" + cart[i] + " = " + prices[i] * cart[i] + "\n";
        }

        result += "Итого: " + GetTotal();
        cartText.text = result;
    }
}
