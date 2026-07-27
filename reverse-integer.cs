/*
7. Reverse Integer
Solved
Medium
Topics
premium lock icon
Companies
Given a signed 32-bit integer x, return x with its digits reversed. If reversing x causes the value to go outside the signed 32-bit integer range [-231, 231 - 1], then return 0.

Assume the environment does not allow you to store 64-bit integers (signed or unsigned).

 

Example 1:

Input: x = 123
Output: 321
Example 2:

Input: x = -123
Output: -321
Example 3:

Input: x = 120
Output: 21
 

Constraints:

-231 <= x <= 231 - 1
*/
    public class Solution {
        public int Reverse(int x) {
            int reverse = 0;
            const int maxBound = int.MaxValue / 10;
            const int minBound = int.MinValue / 10;
            while (x != 0) {
                int pop = x % 10;
                x = x/10;

               // checking if we multiply by 10 and add 7 if we will overflow
                if (reverse > maxBound || (reverse == maxBound && pop > 7)) {
                    return 0;
                }

            
                if (reverse < minBound || (reverse == minBound && pop < -8)) {
                    return 0;
                }

                reverse = reverse * 10 + pop;
            }

            return reverse;
        }
    }
