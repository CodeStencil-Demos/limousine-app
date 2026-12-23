using System;
using System.Collections.Generic;

namespace LimousineApp;

public partial class CustomerReview
{
    public int CustomerReviewId { get; set; }

    public int CustomerId { get; set; }

    public int BookingId { get; set; }

    public int? Rating { get; set; }

    public string? Comments { get; set; }

    public DateOnly? ReviewDate { get; set; }

    public virtual Booking Booking { get; set; } = null!;

    public virtual Customer Customer { get; set; } = null!;
}
