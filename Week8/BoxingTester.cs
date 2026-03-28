namespace Week8;

public static class BoxingTester
{
    public static void Test()
    {
        int a = 10;
// TODO:
// 1. box a into object
        object obj = a; // переводимо int a з value type in reference type і перекидуємо його копію зі stack у heap
// 2. unbox back into int
        int b = (int)obj; // переводимо reference type in value type і перекидуємо з heap копією у stack
// 3. print all values
Console.WriteLine(a);
Console.WriteLine(obj);
Console.WriteLine(b);
// 4. add comments explaining what happens
    }
}