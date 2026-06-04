using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;

namespace DemkaVeliki.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string? Article { get; set; }

    public string? Title { get; set; }

    public string? Unit { get; set; }

    public decimal? Cost { get; set; }

    public int? SupplierId { get; set; }

    public int? ManufacturerId { get; set; }

    public int? CategoryId { get; set; }

    public int? Discount { get; set; }

    public int? Countinstock { get; set; }

    public string? Description { get; set; }

    public string? Photo { get; set; }

    public Bitmap ParseImage
    {
        get
        {
            try
            {
                if (string.IsNullOrEmpty(Photo))
                {
                    return new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/Images/picture.png");
                }
                return new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/Images/" + Photo);
            }
            catch
            {
                return new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/Images/picture.png");
            }
        }
    }

    public string BackgroundDisc
    {
        get
        {
            if (Discount > 15)
            {
                return "#483D8B";
            }

            return "Transparent";
        }
    }

    public decimal Total
    {
        get
        {
            var a = Cost / 100;
            var b = Discount * a;
            var c = Cost - b;
            return (decimal)c;
        }
    }

    public string CountNull
    {
        get
        {
            if(Countinstock == 0)
            {
                return "Grey";
            }

            return "Transparent";
        }
    }

    public virtual Category? Category { get; set; }

    public virtual Manufacturer? Manufacturer { get; set; }

    public virtual ICollection<Ordersproduct> Ordersproducts { get; set; } = new List<Ordersproduct>();

    public virtual Supplier? Supplier { get; set; }
}
