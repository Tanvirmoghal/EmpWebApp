using AspNetCore.Reporting;
using EmpWebApp.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace EmpWebApp.Controllers
{
    public class ReportController : Controller
    {
        public readonly IWebHostEnvironment _webHostEnvironment;
        private readonly EmployeeDbContext _context;
        // private static string conString = Configuration.GetConnectionString();
        public ReportController(IWebHostEnvironment webHostEnvironment, EmployeeDbContext context)
        {
            _webHostEnvironment = webHostEnvironment;
            _context = context;
        }
        // GET: ReportController
        public ActionResult Index()
        {
            return View();
        }

        public IActionResult PrintReport()
        {
            var dt = new DataTable();
           // string mintype = "";
            int extention = 1;
            var path="";
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            
                //  dt = _context.Employees.ToList();
                 path = $"{_webHostEnvironment.WebRootPath}\\reports\\EmployeeList.rdlc";
                // parameters.Add("parm1", "RDLC Report");
                // localReport.DataSources("GetBookList", dt);
           
            LocalReport localReport = new LocalReport(path);
            var res = localReport.Execute(RenderType.Pdf, extention, parameters);
            return File(res.MainStream, "application/pdf");
        }
    }
}
