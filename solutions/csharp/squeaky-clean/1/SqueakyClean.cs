using System.Text;

public static class Identifier
{
    public static string Clean(string identifier)
    {
        StringBuilder stringBuilder = new();
        for (int i = 0; i < identifier.Length; i++)
        {
            char c = identifier[i];
            if ('α' <= c && c <= 'ω')
                continue;
            if (char.IsLetter(c))
               stringBuilder.Append(c);
            if (char.IsControl(c))
                stringBuilder.Append("CTRL");
            if (char.IsWhiteSpace(c))
                stringBuilder.Append('_');
            if (Equals(c, '-'))
            {
                char nextChar = identifier[i + 1];
                identifier = identifier.Remove(i, 1);
                stringBuilder.Append(char.ToUpper(nextChar));
            }
            
        }

        return stringBuilder.ToString();
    }
}
