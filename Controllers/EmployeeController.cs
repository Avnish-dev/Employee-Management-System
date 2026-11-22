using EmpCRUD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace EmpCRUD.Controllers
{
    public class EmployeeController : Controller
    {
        Logic _log = new Logic();
        public ActionResult Index()
        {
            
            return View(_log.ListofEmployee());
        }

        // GET: Employee/Details/5
        public ActionResult Details(int id)
        {
            var details = _log.ListofEmployee().Find(x => x.EmpID == id);
            return View(details); 
        }


        // GET: Employee/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Employee/Create
        [HttpPost]
        public ActionResult Create(InsertEmp insertEmpobj)
        {
            try
            {
                // TODO: Add insert logic here
                _log.InsertEmployee(insertEmpobj);
                return RedirectToAction("Create");
            }
            catch
            {
                return View();
            }
        }

        // GET: Employee/Edit/5
        public ActionResult Update(int id)
        {
            var Update = _log.ListofEmployee().Find(x => x.EmpID == id);

            return View(Update);
        }

        // POST: Employee/Edit/5
        [HttpPost]
        public ActionResult Update(int id, UpdateEmp updateEmpobj)
        {
            try
            {
                // TODO: Add update logic here
                _log.UpdateEmployee(updateEmpobj);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Employee/Delete/5
        public ActionResult Delete(int id)
        {
            var Delete = _log.ListofEmployee().Find(x => x.EmpID == id);

            return View(Delete);
        }

        // POST: Employee/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here
                _log.DeleteEmployee(id);
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
