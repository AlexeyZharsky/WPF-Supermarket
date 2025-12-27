using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Supermarket.MVVM.Models;

[Table("OrderStatusHistory")]
[Index("OrderId", Name = "IX_OrderStatusHistory_OrderId")]
public partial class OrderStatusHistory
{
    [Key]
    public int HistoryId { get; set; }

    public int OrderId { get; set; }

    public int UserId { get; set; }

    public DateTime ChangedAt { get; set; }

    [ForeignKey("OrderId")]
    [InverseProperty("OrderStatusHistories")]
    public virtual Order Order { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("OrderStatusHistories")]
    public virtual User User { get; set; } = null!;
}
