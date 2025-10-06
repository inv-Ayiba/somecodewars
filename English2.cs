namespace Solution
{
  using System;
    static class Kata
    {
         public static bool SpeakEnglish(string sentence)
        {
            if (string.IsNullOrEmpty(sentence))
                return false;

            // Convert to uppercase so we can ignore case manually
            sentence = sentence.ToUpper();

            for (int counter = 0; counter <= sentence.Length - 7; counter++)
            {
                if (sentence[counter] == 'E' &&
                    sentence[counter + 1] == 'N' &&
                    sentence[counter + 2] == 'G' &&
                    sentence[counter + 3] == 'L' &&w
                    sentence[counter + 4] == 'I' &&
                    sentence[counter + 5] == 'S' &&
                    sentence[counter + 6] == 'H')
                {
                    return true;
                }
            }

            return false;
        }
    }
}