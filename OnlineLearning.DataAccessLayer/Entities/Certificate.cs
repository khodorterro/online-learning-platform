using System;
using System.Collections.Generic;

namespace OnlineLearning.DataAccessLayer.Entities;

public partial class Certificate
{
    public int Id { get; set; }

    public int CourseId { get; set; }

    public int UserId { get; set; }

    public required string CertificateId { get; set; }
    public DateTime GeneratedAt { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
