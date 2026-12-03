
Console.WriteLine("===== SHOPPING CART CALCULATOR =====");

Console.WriteLine("How many products do you want to buy?");
int productNumber = Convert.ToInt32(Console.ReadLine());

while (productNumber <= 0)
{
    Console.WriteLine("Invalid number. Enter a positive number of products:");
    productNumber = Convert.ToInt32(Console.ReadLine());
}

int[] price = new int[productNumber];

for (int i = 0; i < price.Length; i++)
{
    Console.WriteLine($"Enter the price of product {i + 1}:");
    price[i] = Convert.ToInt32(Console.ReadLine());

    while (price[i] <= 0)
    {
        Console.WriteLine("Invalid price. Enter a positive price:");
        price[i] = Convert.ToInt32(Console.ReadLine());
    }
}

int totalCost = 0;
int mostExpensive = price[0];
int cheapest = price[0];
int productsAbove100 = 0;

for (int i = 0; i < price.Length; i++)
{
    totalCost += price[i];

    if (price[i] > mostExpensive)
    {
        mostExpensive = price[i];
    }

    if (price[i] < cheapest)
    {
        cheapest = price[i];
    }

    if (price[i] > 100)
    {
        productsAbove100++;
    }
}

double averagePrice = (double)totalCost / price.Length;

Console.WriteLine("\n===== SHOPPING CART RESULTS =====");
Console.WriteLine($"Total cost: {totalCost}");
Console.WriteLine($"Most expensive product: {mostExpensive}");
Console.WriteLine($"Cheapest product: {cheapest}");
Console.WriteLine($"Products above 100: {productsAbove100}");
Console.WriteLine($"Average product price: {averagePrice}");
