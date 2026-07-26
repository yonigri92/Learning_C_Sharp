 /*

Code
Testcase
Test Result
Test Result
5. Longest Palindromic Substring
Medium
Topics
premium lock icon
Companies
Hint
Given a string s, return the longest palindromic substring in s.

 

Example 1:

Input: s = "babad"
Output: "bab"
Explanation: "aba" is also a valid answer.
Example 2:

Input: s = "cbbd"
Output: "bb"
 

Constraints:

1 <= s.length <= 1000
s consist of only digits a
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
                public string LongestPalindrome(string s) {
                    //notice that each char apears once exacly in the solution
                    /*solution:
                        algorithem: Manacher's ALGORITHEM
                        1.go from left to right: look for palindropms for each palindrom look for:
                             P[i] look up table will  remmember for each i the radius of the palindrom that i is its center
                            center of Palindrop that that reaches furthest right,R = radios of the  Palindrom that reaches furthest right = C+P[C]

                        2. Initialize: 
                             P[] = lookup table 
                             C = 0 
                             R = 0
                        3.Loop i Frop 1 to N-1:
                            a. if i (i<R) i is within R// get R
                                take the shotcut useing the mirror o_mirror=2*C-i
                                P[i] = min(R-i,P[i_mirror])
                                else:
                                P[i] = 0
                            b. //expands radius
                                while T[i - 1 - P[i]] == T[i + 1 + P[i]] : P[i]++
                            c.If (i + P[i] > R):
                                C = i          // New center
                                R = i + P[i]   // New rightmost boundary
                        4. find maximum value in P[] and the relevent index
                    */  
                        if (string.IsNullOrEmpty(s)) return "";
                        char[] paddedS= new char[s.Length*2+3];
                        //initielise paddedS
                        paddedS[0] = '^';
                        paddedS[1] = '#';
                        for(int i=0 ;i< s.Length; i++)// create bucket list
                            {   
                                int j = 2 + (i * 2);
                                paddedS[j]=s[i];
                                paddedS[j+1]='#';
                            }
                        paddedS[paddedS.Length - 1]='$';
                            
                        //part 2:
                        int c=0,r=0;
                        int[] p = new int[(s.Length*2+3)];
                        for(int i = 1; i < paddedS.Length-1; i++)//manakar algorithem
                            {
                             if (i < r)
                                    {
                                        int i_mirror=2*c-i;
                                        p[i] = Math.Min(r-i,p[i_mirror]);

                                    }else p[i] = 0;
                            while(paddedS[i - 1 - p[i]] == paddedS[i + 1 + p[i]])
                                {
                                    p[i]++;
                                    
                                }
                                if (i + p[i] > r)
                                    {
                                            c = i ;         // New center
                                            r = i + p[i] ;  // New rightmost boundary
                                     }
                            }
                            int maxR=0,maxC=0;
                            
                        for(int i = 0; i < paddedS.Length; i++)
                            {
                                if (p[i] > maxR)
                                {
                                    maxR = p[i];
                                    maxC = i;
                                } 
                            }



                        int start = (maxC - maxR) / 2;
                        return s.Substring(start, maxR);
                        
            }
        }
    }
}