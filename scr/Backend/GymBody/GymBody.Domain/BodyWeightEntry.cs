using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace GymBody.Domain
{
    public class BodyWeightEntry
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public decimal WeightKg {  get; set; }
        public string? Note {  get; set; }
        public User User { get; set; } = null!;
    }
}
