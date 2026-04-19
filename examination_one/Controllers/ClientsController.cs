using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using examination_one.Models;
using examination_one.Models.ViewModels;

namespace work_01.Controllers
{
    public class ClientsController : Controller
    {
        private readonly TravelDbContext db = new TravelDbContext();
        // GET: Clients
        public ActionResult Index()
        {
            var clients = db.Clients.Include(x => x.BookingEntries.Select(b => b.Spot)).OrderByDescending(x => x.ClientId).ToList();
            return View(clients);
        }
        public ActionResult AddNewSpot(int? id)
        {
            ViewBag.spots = new SelectList(db.Spots.ToList(), "SpotId", "SpotName", (id != null) ? id.ToString() : "");
            return PartialView("_addNewSpot");
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(ClientVM clientVM, int[] spotId)
        {
            if (ModelState.IsValid)
            {
                Client client = new Client()
                {
                    ClientName= clientVM.ClientName,
                    BirthDate= clientVM.BirthDate,
                    Age= clientVM.Age,
                    MaritalStatus= clientVM.MaritalStatus
                };
                //Image Process
                HttpPostedFileBase file = clientVM.PictureFile;
                if (file != null)
                {

                    string fileName = Path.Combine("/Images/", DateTime.Now.Ticks.ToString() + Path.GetExtension(file.FileName));
                    //string fileName = Path.Combine("/Images/", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName));

                    file.SaveAs(Server.MapPath(fileName));
                    client.Picture = fileName;
                }

                //Save all Spot from SpotId
                foreach (var item in spotId)
                {
                    BookingEntry bookingEntry = new BookingEntry()
                    {
                        Client = client,
                        ClientId = client.ClientId,
                        SpotId = item
                    };
                    db.BookingEntries.Add(bookingEntry);
                }
                db.SaveChanges();
                return PartialView("_success");
            }
            return PartialView("_error");
        }
        public ActionResult Edit(int? id)
        {
            Client client = db.Clients.First(x => x.ClientId == id);
            var clientSpot = db.BookingEntries.Where(x => x.ClientId == id).ToList();
            ClientVM clientVM = new ClientVM()
            {
                ClientId = client.ClientId,
                ClientName = client.ClientName,
                BirthDate = client.BirthDate,
                Age= client.Age,
                Picture= client.Picture,
                MaritalStatus= client.MaritalStatus
            };
            if (clientSpot.Count() > 0)
            {
                foreach (var item in clientSpot) 
                {
                    clientVM.SpotList.Add(item.SpotId);
                }
            }
            return View(clientVM);
        }
        [HttpPost]
        public ActionResult Edit(ClientVM clientVM, int[] spotId)
        {
            if (ModelState.IsValid)
            {
                Client client = new Client()
                {
                    ClientId = clientVM.ClientId,
                    ClientName = clientVM.ClientName,
                    BirthDate = clientVM.BirthDate,
                    Age = clientVM.Age,
                    MaritalStatus = clientVM.MaritalStatus
                };
                //image
                HttpPostedFileBase file = clientVM.PictureFile;
                if (file != null)
                {
                    string fileName = Path.Combine("/Images/", DateTime.Now.Ticks.ToString() + Path.GetExtension(file.FileName));
                    file.SaveAs(Server.MapPath(fileName));
                    client.Picture = fileName;
                }
                else
                {
                    client.Picture = clientVM.Picture;
                }
                //Spot 
                var spotEntry = db.BookingEntries.Where(x => x.ClientId == client.ClientId).ToList();
                //db.BookingEntries.RemoveRange(spotEntry);
                foreach (var bo in spotEntry)
                {
                    db.BookingEntries.Remove(bo);
                }
                foreach (var item in spotId)
                {
                    BookingEntry bookingEntry = new BookingEntry()
                    {
                        ClientId = client.ClientId,
                        SpotId = item
                    };
                    db.BookingEntries.Add(bookingEntry);
                }
                db.Entry(client).State = EntityState.Modified;
                db.SaveChanges();
                return PartialView("_success");
            }
            return PartialView("_error");
        }
        public ActionResult Delete(int? id)
        {
            Client client = db.Clients.First(x => x.ClientId == id);
            var clientSpot = db.BookingEntries.Where(x => x.ClientId == id).ToList();
            ClientVM clientVM = new ClientVM()
            {
                ClientId = client.ClientId,
                ClientName = client.ClientName,
                BirthDate = client.BirthDate,
                Age = client.Age,
                Picture = client.Picture,
                MaritalStatus = client.MaritalStatus
            };
            if (clientSpot.Count() > 0)
            {
                foreach (var item in clientSpot)
                {
                    clientVM.SpotList.Add(item.SpotId);
                }
            }
            return View(clientVM);
        }
        [HttpPost]
        public ActionResult Delete(int id)
        {
            Client client = db.Clients.Find(id);

            if (client == null)
            {
                return HttpNotFound();
            }
            var spotEntry = db.BookingEntries.Where(x => x.ClientId == client.ClientId).ToList();
            db.BookingEntries.RemoveRange(spotEntry);
            db.Entry(client).State = EntityState.Deleted;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}