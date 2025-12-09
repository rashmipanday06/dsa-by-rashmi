


class Program
{// using two nested loops to check if any two numbers in the array sum up to the target value
    static bool sumtwo(int[] arr, int target)
    {
        int n = arr.Length;
        for (int i = 0; i < n; i++)
        {

            for (int j = i + 1; j < n; j++)
            {
                if (arr[i] + arr[j] == target)
                {
                    return true;
                }
            }

        }
        return false;

    }
    //useing hasSet to check if any two numbers in the array sum up to the target value 

    static bool sumtwoHashSet(int[] arr, int target)
    {
        int n = arr.Length;
        HashSet<int> sum = new HashSet<int>();
        for (int i = 0; i < n; i++)
        {
            int comp = target - arr[i];
            if (sum.Contains(comp))
            {
                return true;
            }
            sum.Add(arr[i]);
        }
        return false;
    }

    static void Main()
    {
        int[] arr = { 10, 15, 3, 8 };
        int target = 17;

        bool sum = sumtwoHashSet(arr, target);
        bool res = sumtwo(arr, target);
        Console.WriteLine(res);
        Console.WriteLine(sum);
    }


}