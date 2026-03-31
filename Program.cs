//Call the methods of a .NET Class
Random dice = new Random();
int roll = dice.Next(1, 7); // stateful method
Console.WriteLine(roll); // stateless method

// Bu kod 1den 6ya kadar rastgele bir sayı üretir ve ekrana yazdırır. Random sınıfı, rastgele sayı üretmek için kullanılır ve Next() metodu, belirtilen aralıkta bir sayı döndürür.