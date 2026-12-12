using System;
using System.Collections.Generic;
using System.Text;

namespace GymBody.Domain
{
    public class BodyMeasurement
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; } 
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public decimal? Neck {  get; set; } //Шея
        public decimal? Shoulders { get; set; } //Плечи
        public decimal? Chest { get; set; } //Грудь
        public decimal? Waist { get; set; } //Талия
        public decimal? Hips { get; set; } //Бедра
        public decimal? BicepsLeft { get; set; } //Левый бицебс
        public decimal? BicepsRight { get; set; } //Правый бицепс
        public decimal? ThighLeft { get; set; } //Бедро левое
        public decimal? ThighRight {  get; set; } //Бедро правое
        public decimal? CalfLeft { get; set; } // Голень левая
        public decimal? CalfRight { get; set; } // Голень правая
        public string? Note {  get; set; }
        public User User { get; set; } = null!;
    }
}
