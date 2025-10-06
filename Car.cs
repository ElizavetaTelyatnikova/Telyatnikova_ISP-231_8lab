class Car
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public int Mileage { get; set; }
    public void PrintInfo()
    {
        Console.WriteLine($"Бренд: {Brand}\nМодель: {Model}\nГод выпуска: {Year}\nПробег: {Mileage}");
    }
}