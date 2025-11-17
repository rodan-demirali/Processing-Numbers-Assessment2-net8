namespace ProcessingNumbersAssessment2;

public static class ProcessingNumbers
{
    public static bool IsNumberPalindrome(uint number)
    {
        string numStr = number.ToString();

        int left = 0;
        int right = numStr.Length - 1;

        while (left < right)
        {
            if (numStr[left] != numStr[right])
            {
                return false;
            }
            left++;
            right--;
        }

        return true;

        //throw new NotImplementedException();
    }

    public static int CountOccurrenceOf22InDecimalNumberRepresentaion(uint number)
    {
        string numStr = number.ToString();
        int count = 0;

        for (int i = 0; i < numStr.Length - 1; i++)
        {
            if (numStr[i] == '2' && numStr[i + 1] == '2')
            {
                count++;
            }
        }

        return count;

        //throw new NotImplementedException();
    }
}