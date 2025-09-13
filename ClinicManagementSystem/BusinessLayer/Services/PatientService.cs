using CommonLayer.Entiites;
using DataAccessLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services
{
    public class PatientService
    {
        private PatientRepository _patientRepository;

        public PatientService()
        {
            _patientRepository = new PatientRepository();
        }

        public DataTable GetAllPatients()
        {
            return _patientRepository.GetPatients();
        }

        public DataTable GetDoctors()
        {
            return _patientRepository.GetDoctors();
        }

        public void AddPatient(Patient patient)
        {
            _patientRepository.AddPatient(patient);
        }

        public void EditPatient(Patient patient) 
        {
            _patientRepository.UpdatePatient(patient);        
        }

        public void DeletePatient(int id)
        {
            _patientRepository.DeletePatient(id);
        }
    }
}