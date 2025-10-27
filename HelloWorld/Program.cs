namespace C_;

class Program
{
    static string Column(string[] ss, int i) {
        string r = "";

        foreach (string row in ss) {
            r += row[i];
        }

        return r;
    }

    static string Rot90Clock(string strng) {
        string[] ss = strng.Split('\n');
        List<string> square = [];
        for (int column = 0; column < ss[0].Length; column++) {
            char[] c = Column(ss, column).ToCharArray();
            Array.Reverse(c);
            square.Add(new string(c));
        }
        return String.Join('\n', square);
    }

    public static string Diag1Sym(string strng) {
        string[] ss = strng.Split('\n');
        List<string> square = [];
        for (int column = 0; column < ss[0].Length; column++) {
            square.Add(Column(ss, column));
        }
        return String.Join('\n', square);
    }

    public static string SelfieAndDiag1(string strng) {
        string[] ss = strng.Split('\n');
        List<string> square = [];
        for (int column = 0; column < ss[0].Length; column++) {
            square.Add(ss[column] + "|" + Column(ss, column));
        }
        return String.Join('\n', square);
    }

    public static int Find(int[] integers)
    {
        var first3Even = from i in integers[0..3]
                where i % 2 == 0
                select i;
        if (first3Even.Count() > 1) { //The outlier is odd
            foreach (int i in integers) {
                if (i % 2 != 0) {
                    return i;
                }
            }
        } else { //The outlier is even
            foreach (int i in integers) {
                if (i % 2 == 0) {
                    return i;
                }
            }
        }
        throw new Exception("Something went wrong");
    }

    public static int FindShort(string s)
    {
        var words = s.Split(' ');
        string shortest = words[0];
        foreach (string word in words[1..]) {
            if (word.Length < shortest.Length) {
                shortest = word;
            }
        }
        return shortest.Length;
    }

    public static int DigitalRoot(long n) {
        if (n <= 9) {
            return (int) n;
        }

        return DigitalRoot(n.ToString().ToCharArray().Select(c => c - '0').Sum());
    }

    public static int MaxSequence(int[] arr) {
        int start = 0;
        int end = arr.Length;

        for (int i = 0; i < arr.Length - 1; i++) {
            for (int j = i + 1; j < arr.Length; j++) {
                if(arr[i..j].Sum() > arr[start..end].Sum()) {
                    start = i;
                    end = j;
                }
            }
        }

        return arr[start..end].Sum();
    }

    public static int CountDigit(int n, int d) {
        return n.ToString().Where(c => c - '0' == d).Count();
    }

    public static int NbDig(int n, int d) {
        return Enumerable.Range(0, n + 1)
            .Select(n => n * n)
            .Select(n => CountDigit(n, d))
            .Sum();
    }

    public static int SquareSum(int[] numbers) {
        return numbers.Select(n => n * n).Sum();
    }

    public static bool IsIncreasingSubsequence(int[] numbers, int i, int j) {
        for (int k = i+1; k < j; k++) {
            if (numbers[k-1] >= numbers[k]) {
                return false;
            }
        }
        return true;
    }

    public static int LongestIncreasingSubsequence(int[] numbers) {
        int r = 0;
        for (int i = 0; i < numbers.Length - 1; i++) {
            for (int j = i + 1; j < numbers.Length; j++) {
                if (IsIncreasingSubsequence(numbers, i, j) && j - i > r) {
                    r = j - i;
                }
            }
        }

        return r;
    }

    static void Main(string[] args)
    {
        //                      0  1  2  3  4  5  6
        var numbers = new int[]{0, 1, 2, 3, 0, 4, 5};
        Console.WriteLine($"{IsIncreasingSubsequence(numbers, 0, 4)}");
        Console.WriteLine($"{IsIncreasingSubsequence(numbers, 0, 5)}");
        Console.WriteLine($"{LongestIncreasingSubsequence(numbers)}");
    }
}
