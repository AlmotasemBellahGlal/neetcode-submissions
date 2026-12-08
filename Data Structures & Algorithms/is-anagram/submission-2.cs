public class Solution {
    public bool IsAnagram(string s, string t) {
    if(s.Length==t.Length){
   var charCount = new Dictionary<char, int>();
   foreach (var c in s)
   {
       if (charCount.ContainsKey(c))
       {
           charCount[c]++;
       }
       else
       {
           charCount[c] = 1;
       }
   }
   foreach (var c in t)
   {
       if (!charCount.ContainsKey(c))
       {
           return false;
       }
       charCount[c]--;
       if (charCount[c] < 0)
       {
           return false;
       }
   }
   return true;
   }else
       return false;
    }
}
