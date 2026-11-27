using DataAcess.Model;
using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers
{
    public class MVCController1 : Controller
    {
        private readonly IRepository _repo;
        public MVCController1(IRepository repo)
        {
            _repo = repo;
        }

        //--------------------------------Register For Membership-------------
        [HttpGet]
        public ActionResult RegisterForMembership()
        {
            return View();
        }
        [HttpPost]
        public ActionResult RegisterForMembership(PatientInfoDetail pObj)
        {
            if(!ModelState.IsValid)
            {
                return View(pObj);
            }
            PatientInfoDetail patientDetails = new PatientInfoDetail();
            patientDetails.RegistrationId = pObj.RegistrationId;
            patientDetails.PatientName = pObj.PatientName;
            patientDetails.Age = pObj.Age;
            patientDetails.BloodGroup = pObj.BloodGroup;
            patientDetails.Gender = pObj.Gender;
            patientDetails.ContactNumber = pObj.ContactNumber;
            patientDetails.EmailId = pObj.EmailId;
            bool result = _repo.RegisterForMembership(patientDetails);
            if(result)
            {
                ViewBag.Message = "Registration Successful";
                ModelState.Clear();
            }
            else
            {
                ViewBag.Message = "Registration Failed";
            }
            return View();
        }
        //--------------------------------Cancel Email-------------
        [HttpGet]
        public ActionResult CancelMemberShip()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CancelMemberShip(int registrationId)
        {
            bool result = _repo.CancelMembership(registrationId);
            if(result)
            {
                ViewBag.Message = "Membership Cancelled Successfully";
            }
            else
            {
                ViewBag.Message = "Membership Cancellation Failed";
            }
            return View();
        }
        //--------------------------------Update Email-------------
        [HttpGet]
        public ActionResult UpdateEmail()
        {
            return View();
        }
        [HttpPost]
        public ActionResult UpdateEmail(int registrationId, string emailId)
        {
            bool result = _repo.UpdateEmail(registrationId, emailId);
            if(result)
            {
                ViewBag.Message = "Email Updated Successfully";
            }
            else
            {
                ViewBag.Message = "Email Update Failed";
            }
            return View();
        }
    }
}
