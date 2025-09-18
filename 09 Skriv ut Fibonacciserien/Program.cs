//9.Skriv ett program som skriver ut de första 100 talen i Fibonacciserien:
//  0, 1, 1, 2, 3, 5, 8, 13, 21, 34, 55, 89,...

//read code examples online to help solve this, https://www.bytehide.com/blog/fibonacci-csharp

Console.WriteLine("De första 100 talen i Fibonacciserien");

ulong a = 0;
ulong b = 1;
ulong temp;       

Console.WriteLine($"1: {a} \n2: {b}"); //a cheat to include the first two numbers, 0 and 1

// start on 3 to follow on from 1 and 2 above
// we need the loop to figure out 98 numbers, so, i < 101 (3 + 98 = 101) 
for (int i = 3; i < 101; i++) 
{                                                             //First time in loop  Second time     Third time
    temp = a;       //store value of a in temp                  temp = 0            temp = 1        temp = 1
    a = b;          //store value of b in a                     a = 1               a = 1           a = 2
    b = temp + b;   //store value of temp + b (or a + b) in b   b = 0 + 1           b = 1 + 1       b = 1 + 2

    Console.WriteLine("{0}: {1}", i, b);                     // 1                   2               3
   
}