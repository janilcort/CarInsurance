using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CarInsurance.Models;

namespace CarInsurance.Controllers
{
    public class InsureeController : Controller
    {
        private InsuranceEntities1 db = new InsuranceEntities1();

        // ----------------- QUOTE CALCULATION -----------------
        private decimal CalculateQuote(Insuree insuree)
        {
            // a. Start with a base of $50 / month.
            decimal quote = 50m;

            // Calculate age
            var today = DateTime.Today;
            int age = today.Year - insuree.DateOfBirth.Year;
            if (insuree.DateOfBirth > today.AddYears(-age))
            {
                age--;
            }

            // b. 18 or under -> +100
            // c. 19 to 25 -> +50
            // d. 26 or older -> +25
            if (age <= 18)
            {
                quote += 100;
            }
            else if (age >= 19 && age <= 25)
            {
                quote += 50;
            }
            else // 26+
            {
                quote += 25;
            }

            // e. If car year < 2000 -> +25
            if (insuree.CarYear < 2000)
            {
                quote += 25;
            }

            // f. If car year > 2015 -> +25
            if (insuree.CarYear > 2015)
            {
                quote += 25;
            }

            // g. If Make is Porsche -> +25
            if (!string.IsNullOrEmpty(insuree.CarMake) &&
                insuree.CarMake.ToLower() == "porsche")
            {
                quote += 25;

                // h. Porsche 911 Carrera -> additional +25
                if (!string.IsNullOrEmpty(insuree.CarModel) &&
                    insuree.CarModel.ToLower().Contains("911 carrera"))
                {
                    quote += 25;
                }
            }

            // i. +$10 for every speeding ticket
            quote += insuree.SpeedingTickets * 10;

            // j. If DUI -> +25% (multiply by 1.25)
            if (insuree.DUI)
            {
                quote *= 1.25m;
            }

            // k. If full coverage -> +50% (multiply by 1.5)
            if (insuree.CoverageType)
            {
                quote *= 1.5m;
            }

            return decimal.Round(quote, 2);
        }


        // ----------------- CRUD ACTIONS -----------------

        // GET: Insuree
        public ActionResult Index()
        {
            return View(db.Insurees.ToList());
        }
        // GET: Insuree/Admin
        public ActionResult Admin()
        {
            // All insurees for admin to see
            var insurees = db.Insurees.ToList();
            return View(insurees);
        }

        // GET: Insuree/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Insuree insuree = db.Insurees.Find(id);
            if (insuree == null)
            {
                return HttpNotFound();
            }
            return View(insuree);
        }

        // GET: Insuree/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Insuree/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,FirstName,LastName,EmailAddress,DateOfBirth,CarYear,CarMake,CarModel,DUI,SpeedingTickets,CoverageType")] Insuree insuree)
        {
            if (ModelState.IsValid)
            {
                // calculate quote instead of letting user type it
                insuree.Quote = CalculateQuote(insuree);

                db.Insurees.Add(insuree);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(insuree);
        }

        // GET: Insuree/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Insuree insuree = db.Insurees.Find(id);
            if (insuree == null)
            {
                return HttpNotFound();
            }
            return View(insuree);
        }

        // POST: Insuree/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,FirstName,LastName,EmailAddress,DateOfBirth,CarYear,CarMake,CarModel,DUI,SpeedingTickets,CoverageType")] Insuree insuree)
        {
            if (ModelState.IsValid)
            {
                // recalculate quote when the user edits their info
                insuree.Quote = CalculateQuote(insuree);

                db.Entry(insuree).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(insuree);
        }

        // GET: Insuree/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Insuree insuree = db.Insurees.Find(id);
            if (insuree == null)
            {
                return HttpNotFound();
            }
            return View(insuree);
        }

        // POST: Insuree/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Insuree insuree = db.Insurees.Find(id);
            db.Insurees.Remove(insuree);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
