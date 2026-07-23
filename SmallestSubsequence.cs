 /*
 Given a string s, return the lexicographically smallest subsequence of s that contains all the distinct characters of s exactly once.
Example 1:
Input: s = "bcabc"
Output: "abc"
Example 2:
Input: s = "cbacdcbc"
Output: "acdb"
Constraints:
1 <= s.length <= 1000
s consists of lowercase English letters.
 */
using System;
using System.Collections.Generic;
using Microsoft.VisualBasic;
namespace Learning_C_Sharp
{
    internal class Program
    {
        private static void Main(string[] args)
                {
                    
                }
        public class Solution {
                public string SmallestSubsequence(string s) {
                    //notice that each char apears once exacly in the solution
                    /*solution:
                        algorithem: 
                        1.create a bucket list that will remmember how many time each char is in the solution
                        2.For each new char: if its the previus char [i-1] is the last show of that char it has to enter the string - so we change nothing 
                        else:(theres another apearence of the previus char we check if the current letter [i] is smaller if so we delete the prev char[i-1]
                        hereby choosing the smnaller lex string)
                    */
                        int[] bucketArrshortestSub = new int[26];
                        int[] bucketArr = new int[26];
                        for(int i=0 ;i< s.Length; i++)// create bucket list
                            {
                                bucketArr[s[i] - 'a']++;
                            }
                            // initilise + enter first letter 
                        char []shortestSub = new char[s.Length]; 
                        // for(int i=0 ;i< s.Length; i++) // cant initiate numbers to char
                        //     {
                        //         shortestSub[i]=-1;
                        //     }
                        shortestSub[0]=s[0];
                        
                        int j = 0;
                        for(int i=0 ;i< s.Length; i++)// go over the string
                            {
                                bucketArr[s[i] - 'a']--;
                                if (bucketArrshortestSub[s[i] - 'a'] > 0) 
                                {
                                    continue;
                                }
                               
                                
                                while(j>0&&(bucketArr[shortestSub[j-1]-'a']>0) && shortestSub[j - 1] > s[i])
                                    {
                                        j--;
                                        bucketArrshortestSub[shortestSub[j] - 'a']--;
                                    }
                                    shortestSub[j++] = s[i];
                                    bucketArrshortestSub[s[i] - 'a']++;
                                    
                            }
                        return new string(shortestSub, 0, j);// create String from arr
                        
            }
        }
    }
}