class Computer
{
    public string Brand;
    public string Model;
    public string CPU;
    public int RAM;
    public int Storage;
    public double Price;
    public bool HasGPU;
    public bool HasSSD;

    public double GetPricePerGB()
    {
        return Price / Storage;
    }
}
class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введіть бренд: ");
        string sBrand = Console.ReadLine();

        Console.Write("Введіть модель: ");
        string sModel = Console.ReadLine();

        Console.Write("Введіть процесор: ");
        string sCPU = Console.ReadLine();

        Console.Write("Введіть обсяг RAM (GB): ");
        string sRAM = Console.ReadLine();

        Console.Write("Введіть обсяг пам’яті (GB): ");
        string sStorage = Console.ReadLine();

        Console.Write("Введіть ціну за комп'ютер: ");
        string sPrice = Console.ReadLine();

        Console.Write("Чи є відеокарта? (y/n): ");
        ConsoleKeyInfo keyGPU = Console.ReadKey();
        Console.WriteLine();

        Console.Write("Чи є SSD? (y/n): ");
        ConsoleKeyInfo keySSD = Console.ReadKey();
        Console.WriteLine();

        Computer pc = new Computer();

        pc.Brand = sBrand;
        pc.Model = sModel;
        pc.CPU = sCPU;
        pc.RAM = int.Parse(sRAM);
        pc.Storage = int.Parse(sStorage);
        pc.Price = double.Parse(sPrice);
        pc.HasGPU = keyGPU.Key == ConsoleKey.Y;
        pc.HasSSD = keySSD.Key == ConsoleKey.Y;

        double pricePerGB = pc.GetPricePerGB();

        Console.WriteLine();
        Console.WriteLine("Дані про комп'ютер:");
        Console.WriteLine("Бренд: " + pc.Brand);
        Console.WriteLine("Модель: " + pc.Model);
        Console.WriteLine("Процесор: " + pc.CPU);
        Console.WriteLine("RAM: " + pc.RAM + " GB");
        Console.WriteLine("Пам’ять: " + pc.Storage + " GB");
        Console.WriteLine("Ціна: " + pc.Price.ToString("0.00"));

        Console.WriteLine(pc.HasGPU ? "Є відеокарта" : "Немає відеокарти");
        Console.WriteLine(pc.HasSSD ? "Є SSD" : "Немає SSD");

        Console.WriteLine();
        Console.WriteLine("Ціна за 1 GB пам’яті: " + pricePerGB.ToString("0.00"));
    }
}
