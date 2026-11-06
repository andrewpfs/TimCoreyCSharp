namespace InheritanceMiniProject;

public class ExcavatorModel : InventoryItemModel, IRentable
{

    public void Rent()
    {
        QuantityInStock -= 1;
        Console.WriteLine("This excavator has been rented");
    }

    public void ReturnRental()
    {
        QuantityInStock += 1;
        Console.WriteLine("This excavator has been returned");
    }

    public void Dig()
    {
        Console.WriteLine("I am digging");
    }
}