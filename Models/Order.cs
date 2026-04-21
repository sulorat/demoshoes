using System;
using System.Collections.Generic;

namespace demoShoes.Models;

public partial class Order
{
    public int Id { get; set; }

    public int? ArticulId { get; set; }

    public int? Count { get; set; }

    public DateOnly? OrderDate { get; set; }

    public DateOnly? DeliveryDate { get; set; }

    public int? PlaceId { get; set; }

    public int? Customer { get; set; }

    public int? Code { get; set; }

    public string? Status { get; set; }

    public virtual Tovar? Articul { get; set; }

    public virtual User? CustomerNavigation { get; set; }

    public virtual Place? Place { get; set; }
}
