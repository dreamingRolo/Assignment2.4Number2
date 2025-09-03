/*Write a C# Sharp program to find the largest of n numbers.

Test Data :

Input the 1st number :25

Input the 2nd number :63

Input the 3rd number :10

Expected Output :

The 2nd Number is the greatest among n
*/


Console.WriteLine("Input the number of elements to be stored in the array: ");
int numElements = Convert.ToInt32(Console.ReadLine());

int position = 1;

Console.Write($"Input the {AddOrdinal(1)} number: ");
int largestNumber = Convert.ToInt32(Console.ReadLine());

for (int i = 2; i <= numElements; i++)
{
    Console.Write($"Input the {AddOrdinal(i)} number: ");
    int num = Convert.ToInt32(Console.ReadLine());

    if (num > largestNumber)
    {
        largestNumber = num;
        position = i;
    }

}


Console.WriteLine($"The {AddOrdinal(position)} number is the greatest among the {numElements}");
Console.WriteLine($"Value: {largestNumber}");

static string AddOrdinal(int num)
{
    if (num <= 0) return num.ToString();

    switch(num % 100)
    {
        case 11:
        case 12:
        case 13:
            return num + "th";
    }

    switch (num % 10)
    {
        case 1:
            return num + "st";
        case 2:
            return num + "nd";
        case 3:
            return num + "rd";
        default:
            return num + "th";
    }
}