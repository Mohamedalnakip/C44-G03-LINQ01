namespace LINQAssignment.Data
{
    public class Product 
    {
        public long ProductID { get; set; }
        public string? ProductName { get; set; }
        public string? Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }


        public override string ToString()
            => $"ProductID:{ProductID},ProductName:{ProductName},Category{Category},UnitPrice:{UnitPrice},UnitsInStock:{UnitsInStock} ";
	
    }
    class Product02: Product
    {
        public int SerialNumber { get; set; }
    }
}