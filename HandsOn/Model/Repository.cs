using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAcess.Model
{
    public class Repository : IRepository
    {
        private readonly PatientInfoDbContext _context;
        public Repository()
        {
            _context = new PatientInfoDbContext();
        }
        public bool CancelMembership(int registrationId)
        {
            bool isCancelled = false;
            try
            {
                PatientInfoDetail patientDetails = _context.MyProperty.Where((p) => p.RegistrationId == registrationId).FirstOrDefault();
                if (patientDetails != null)
                {
                    _context.MyProperty.Remove(patientDetails);
                    _context.SaveChanges();
                    isCancelled = true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return isCancelled;

        }

        public bool RegisterForMembership(PatientInfoDetail pObj)
        {
            bool isRegistered = false;
            try
            {
                _context.MyProperty.Add(pObj);
                _context.SaveChanges();
                isRegistered = true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return isRegistered;
        }

        public bool UpdateEmail(int registerId, string email)
        {
            try
            {
                var patientDetails = _context.MyProperty
                    .FirstOrDefault(p => p.RegistrationId == registerId);

                if (patientDetails == null)
                {
                    return false;
                }

                patientDetails.EmailId = email;

                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"Error updating email: {ex.Message} Inner Exception: {ex.InnerException?.Message}",
                    ex);
            }
        }
    }
}
