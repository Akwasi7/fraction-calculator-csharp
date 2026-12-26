using static System.Console;

class FractionDemo
{
    static void Main()
    {
        Fraction f1 = new Fraction(1, 4);
        Fraction f2 = new Fraction(1, 8);
        Fraction f3 = new Fraction(2, 1, 2);
        Fraction f4 = new Fraction();
        Fraction answer = new Fraction();

        answer = f1 + f2;
        WriteLine("{0} + {1} = {2}",
            f1.FracString(), f2.FracString(), answer.FracString());

        answer = f1 + f3;
        WriteLine("{0} + {1} = {2}",
            f1.FracString(), f3.FracString(), answer.FracString());

        answer = f2 + f3;
        WriteLine("{0} + {1} = {2}",
            f2.FracString(), f3.FracString(), answer.FracString());

        answer = f2 + f4;
        WriteLine("{0} + {1} = {2}",
            f2.FracString(), f4.FracString(), answer.FracString());

        ReadKey();
    }
}

class Fraction
{
    // Fields
    private int wholeNum;
    private int numerator;
    private int denominator = 1;

    // Properties
    public int WholeNum
    {
        get { return wholeNum; }
        set { wholeNum = value; }
    }

    public int Numerator
    {
        get { return numerator; }
        set { numerator = value; }
    }

    public int Denominator
    {
        get { return denominator; }
        set
        {
            if (value == 0)
                denominator = 1;
            else
                denominator = value;
        }
    }

    // Constructor with three parameters
    public Fraction(int whole, int num, int denom)
    {
        WholeNum = whole;
        Numerator = num;
        Denominator = denom;
    }

    // Constructor with two parameters
    public Fraction(int num, int denom)
        : this(0, num, denom)
    {
    }

    // Parameterless constructor
    public Fraction()
        : this(0, 0, 1)
    {
    }

    // Addition operator
    public static Fraction operator +(Fraction f1, Fraction f2)
    {
        int num1 = (f1.WholeNum * f1.Denominator +
            f1.Numerator) * f2.Denominator;

        int num2 = (f2.WholeNum * f2.Denominator +
            f2.Numerator) * f1.Denominator;

        int num = num1 + num2;
        int denom = f1.Denominator * f2.Denominator;

        Fraction newFrac = new Fraction(num, denom);
        newFrac.Reduce();

        return newFrac;
    }

    // Reduce method
    public void Reduce()
    {
        int gcd;
        int y;

        if (numerator >= denominator)
        {
            wholeNum += numerator / denominator;
            numerator = numerator % denominator;
        }

        gcd = 1;

        for (y = numerator; y > 0; --y)
        {
            if (numerator % y == 0 && denominator % y == 0)
            {
                gcd = y;
                y = 0;
            }
        }

        numerator /= gcd;
        denominator /= gcd;
    }

    // Fraction display method
    public string FracString()
    {
        if (numerator == 0)
        {
            return wholeNum.ToString();
        }
        else if (wholeNum == 0)
        {
            return numerator + "/" + denominator;
        }
        else
        {
            return wholeNum + " " + numerator + "/" + denominator;
        }
    }
}
