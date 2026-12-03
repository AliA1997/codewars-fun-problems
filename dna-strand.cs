using System.Text; 
using System.Collections.Generic;

public class DnaStrand 
{
    public static string MakeComplement(string dna)
    {
        //Your code
        // A Complement T
        // C Complement G
        // ATTGC -> TAACG
        // GTAT -> CATA
        var result = new StringBuilder();
        var dict = new Dictionary<char, char>()
        {
            { 'A', 'T' },
            { 'T', 'A' },
            { 'C', 'G' },
            { 'G', 'C' }
        };
        foreach(char ch in dna.ToCharArray())
        {
            result.Append(dict[ch]);
        }
        
        return result.ToString();
    }
}