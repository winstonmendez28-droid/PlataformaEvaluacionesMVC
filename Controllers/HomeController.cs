using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PlataformaEvaluacionesMVC.Models;

namespace PlataformaEvaluacionesMVC.Controllers
{
    public class HomeController : Controller
    {
        [AllowAnonymous]
        public ActionResult Index()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Session["Usuario"] = model.Usuario;
            Session["Correo"] = model.Correo;
            Session["Rol"] = model.Rol;

            return RedirectToAction("Dashboard");
        }

        public ActionResult Dashboard()
        {
            if (Session["Usuario"] == null)
            {
                TempData["LoginMessage"] = "Debe iniciar sesión para acceder a esta página.";
                return RedirectToAction("Login");
            }

            ViewBag.Usuario = Session["Usuario"];
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index");
        }

        public ActionResult Perfil()
        {
            if (Session["Usuario"] == null)
            {
                TempData["LoginMessage"] = "Debe iniciar sesión para acceder a esta página.";
                return RedirectToAction("Login");
            }

            ViewBag.Usuario = Session["Usuario"];
            ViewBag.Correo = Session["Correo"];
            ViewBag.Rol = Session["Rol"];

            return View();
        }
    }
}