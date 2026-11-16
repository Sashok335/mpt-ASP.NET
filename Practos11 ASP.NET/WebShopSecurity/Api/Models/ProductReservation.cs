namespace WebShopApi.Models;

public sealed class ProductReservation
{
    public int ReservationID { get; set; }
    public int UserID { get; set; }
    public int ProductID { get; set; }
    public int Quantity { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public AdminUser User { get; set; } = null!;
    public AdminProduct Product { get; set; } = null!;
}
