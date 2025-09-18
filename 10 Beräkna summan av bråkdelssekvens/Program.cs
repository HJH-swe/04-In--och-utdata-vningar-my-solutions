//10.Skriv ett program som beräknar summan
// (med en noggrannhet av 0.001) av:
// 1 + 1⁄2 - 1 / 3 + 1⁄4 - 1 / 5 + ...

// Can look at this as a sequence 1/n, 1/n+1, 1/n+2
// So n starts as 1, (1/1 = 1) and increases by 1 for each number in the suequence 
// if n is an even number you plus the fraction, and if n i uneven you subtract the fraction

double sum = 1.0;                             // Easiest to just start on 1, and then start the loop on 2
                                              // It's good to write 1.0 seeing as it's a double

for (int i = 2; i < 1000; i++)              //Go up to 1 < 1000 to get correct accuracy, 1/1000 = 0.001
                                            //any changes smaller than that won't make a difference when we round it off
{ 
    if (i % 2 == 0)
    {
        sum = sum + (1.0 / i);
    }
    else
    {
        sum = sum - (1.0 / i);
    }
}
Console.WriteLine("{0:0.000}", sum);