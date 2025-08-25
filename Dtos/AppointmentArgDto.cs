using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MedicalAppointmentSystem.API.Dtos
{
    public class AppointmentArgDto
    {
        public string? searchText { get; set; }
        public int? doctorId { get; set; }
        public string? visitType { get; set; }
        public int? page { get; set; }
        public int? pageSize { get; set; }
    
    }
}