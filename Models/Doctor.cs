using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace MedicalAppointmentSystem.API.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}