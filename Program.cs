Console.WriteLine("---Estimate for carpet cleaning service---");
Console.Write("Number of small carpets: ");
int small = Convert.ToInt32(Console.ReadLine());
Console.Write("Number of large carpets: ");
int large = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Price per small room: $25");
Console.WriteLine("Price per large room: $35");

double cost = (small * 25) + (large * 35);
double tax = cost * 0.06;
double total = cost + tax;

Console.WriteLine("Cost: " + cost + "$");
Console.WriteLine("tax: " + tax + "$");
Console.WriteLine("=================");
Console.WriteLine("Total estimate:" + total + "$");
Console.WriteLine("This estimate is valid for 30 days");



//------------SEARCH---------------
//int value = 50000;
//Console.WriteLine($"Number format: {value:N}");

Console.ReadKey();