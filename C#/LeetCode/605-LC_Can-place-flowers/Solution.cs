namespace Leetcode.CanPlaceFlowers;

// Link: https://leetcode.com/problems/can-place-flowers/description/?envType=study-plan-v2&envId=leetcode-75

public class Solution {
    
    public bool CanPlaceFlowers(int[] flowerbed, int n) {

        int remaining = n;
        var flowerbed2 = flowerbed; // not sure if the arg is inmutable like in Swift

        if (flowerbed2.Length == 1)
        {
            if (remaining == 1)
            {
                return flowerbed2[0] == 0;
            }
            else if (remaining == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        
        for (int i = 0; i < flowerbed2.Length; i++)
        {
            if (remaining == 0)
            {
                return true;
            }

            if (flowerbed2[i] == 1)
            {
                continue;
            }
            else if (i != 0 && i != (flowerbed2.Length - 1))
            {
                if (flowerbed2[i - 1] == 0 && flowerbed2[i + 1] == 0)
                {
                    flowerbed2[i] = 1;
                    remaining = remaining - 1;
                }
            }
            else if (i == 0)
            {
                if (flowerbed2[i + 1] == 0)
                {
                    flowerbed2[i] = 1;
                    remaining = remaining - 1;
                }
            }
            else if (i == (flowerbed2.Length - 1))
            {
                if (flowerbed2[i - 1] == 0)
                {
                    flowerbed2[i] = 1;
                    remaining = remaining - 1;
                }
            }

            if (remaining == 0)
            {
                return true;
            }
        }

        return false;
    }
}