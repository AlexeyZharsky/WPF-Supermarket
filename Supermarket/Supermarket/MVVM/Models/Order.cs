using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Supermarket.MVVM.Models;

[Index("CurrentStatusId", Name = "IX_Orders_CurrentStatusId")]
[Index("UserId", Name = "IX_Orders_UserId")]
public partial class Order
{
    [Key]
    public int OrderId { get; set; }

    public int UserId { get; set; }

    [StringLength(1000)]
    public string AddressLine { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public byte CurrentStatusId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TotalAmount { get; set; }

    [ForeignKey("CurrentStatusId")]
    [InverseProperty("Orders")]
    public virtual OrderStatus CurrentStatus { get; set; } = null!;

    [InverseProperty("Order")]
    public virtual ICollection<OrderStatusHistory> OrderStatusHistories { get; set; } = new List<OrderStatusHistory>();

    [ForeignKey("UserId")]
    [InverseProperty("Orders")]
    public virtual User User { get; set; } = null!;
}
