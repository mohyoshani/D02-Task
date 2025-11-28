using System.Linq.Expressions;

Console.WriteLine("welcome to cleaning service , we have limited offer , taxes are 6% only for 30 days");
Console.WriteLine("Small carpet cleaning price is: 25$");
Console.WriteLine("Large carpet cleaning price is: 35$");

decimal largeCarpet = 35m;
decimal smallCarpet = 25m;
decimal taxes = 0.06m;
Console.Write("How many large carpets : ");
int large = Convert.ToInt32(Console.ReadLine());

Console.Write("How many small carpets : ");
int small = Convert.ToInt32(Console.ReadLine());

decimal totalLarge = largeCarpet * large;
decimal totalSmall = smallCarpet * small;

decimal total = totalSmall + totalLarge;
decimal totalWithTaxes = total * taxes;
decimal finalresult = total + totalWithTaxes;

Console.WriteLine($"The total price is : {finalresult:C}");