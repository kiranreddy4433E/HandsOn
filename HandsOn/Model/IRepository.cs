using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAcess.Model
{
    public interface IRepository
    {
        public bool RegisterForMembership(PatientInfoDetail pObj);
        public bool CancelMembership(int registrationId);
        public bool UpdateEmail(int registerId, string email);
    }
}
