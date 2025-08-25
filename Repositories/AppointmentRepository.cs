using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MedicalAppointmentSystem.API.Dtos;
using MedicalAppointmentSystem.API.Models;

namespace MedicalAppointmentSystem.API.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        public Task AddAsync(Appointment appointment)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Appointment>> GetAppointmentsAsync(AppointmentArgDto argDto)
        {
            throw new NotImplementedException();
        }

        public Task<Appointment?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync(Appointment appointment)
        {
            throw new NotImplementedException();
        }
    }
}