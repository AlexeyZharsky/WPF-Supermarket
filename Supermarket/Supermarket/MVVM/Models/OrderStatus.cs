using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Supermarket.MVVM.Models;

[Index("StatusName", Name = "UQ__OrderSta__05E7698A20CE5EFE", IsUnique = true)]
public partial class OrderStatus
{
    [Key]
    public byte OrderStatusId { get; set; }

    [StringLength(50)]
    public string StatusName { get; set; } = null!;

    [InverseProperty("CurrentStatus")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
