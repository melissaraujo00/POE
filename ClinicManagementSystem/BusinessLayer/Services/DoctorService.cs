using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonLayer.Entiites;
using DataAccessLayer.Repositores;

namespace BusinessLayer.Services
{
    public class DoctorService
    {
        private DoctorRepository _doctorRepository;

        public DoctorService()
        {
            _doctorRepository = new DoctorRepository();
        }

        public DataTable GetAllDoctors()
        {
            return _doctorRepository.GetDoctors();
        }
        public void AddDoctor(Doctor doctor)
        {
            _doctorRepository.AddDoctor(doctor);
        }

        public void UpdateDoctor(Doctor doctor)
        {
            _doctorRepository.EditDoctor(doctor);
        }
        public void DeleteDoctor(int id)
        {

            _doctorRepository.DeleteDoctor(id);
        }
    }
}

