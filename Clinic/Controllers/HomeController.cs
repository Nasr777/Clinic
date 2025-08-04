using System.Diagnostics;
using Clinic.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private ApplicationDbContext _context = new(); 

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Book()
        {
            var doctors = _context.Doctors.Take(5).ToList(); // fetch 5 doctors
            return View(doctors);
        }
        //public IActionResult CompleteBook()
        //{
        //    return View();
        //}
        //public IActionResult ReservationsManagement()
        //{
        //    return View();
        //}



        public IActionResult CompleteBook(int doctorId)
        {
            var doctor = _context.Doctors.FirstOrDefault(d => d.Id == doctorId);
            ViewBag.Doctor = doctor;
            return View(); // View 2
        }

        [HttpPost]
        public IActionResult CompletetBook(Appointment appointment)
        {
           
            if (appointment.AppointmentDate.Date < DateTime.Today)
            {
                ModelState.AddModelError("AppointmentDate", "Date must be today or later.");
            }

        
            var dayOfWeek = appointment.AppointmentDate.DayOfWeek;
            if (dayOfWeek == DayOfWeek.Friday || dayOfWeek == DayOfWeek.Saturday)
            {
                ModelState.AddModelError("AppointmentDate", "Appointments are not available on Fridays or Saturdays.");
            }

         
            if (appointment.AppointmentTime < TimeSpan.FromHours(8) || appointment.AppointmentTime > TimeSpan.FromHours(17))
            {
                ModelState.AddModelError("AppointmentTime", "Time must be between 08:00 and 17:00.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Doctor = _context.Doctors.FirstOrDefault(d => d.Id == appointment.DoctorId);
                return View(appointment);
            }

            _context.Appointments.Add(appointment);
            _context.SaveChanges();
            return RedirectToAction("Reservations");
        }

        public IActionResult ReservationsManagement()
        {
            var appointments = _context.Appointments
        .Include(a => a.Doctor)
        .ToList();

            return View(appointments);
        }
        













        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
