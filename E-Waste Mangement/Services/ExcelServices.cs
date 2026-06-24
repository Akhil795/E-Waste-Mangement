using ClosedXML.Excel;
using System.Net;
using System.Reflection.Metadata;
using E_Waste_Management.Models;
//using DocumentFormat.OpenXml.Spreadsheet;

namespace E_Waste_Management.Services
{
    public class ExcelServices
    {
        public byte[] ExportUsersToExcel(List<E_Waste_Management.Models.CreateUser> users)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Users");

                // Header
                worksheet.Cell(1, 1).Value = "Name";
                worksheet.Cell(1, 2).Value = "Mobile";
                worksheet.Cell(1, 3).Value = "Email";
                worksheet.Cell(1, 4).Value = "Username";
                worksheet.Cell(1, 5).Value = "Password";
                worksheet.Cell(1, 6).Value = "Role";

                // Data
                int row = 2;
                foreach (var u in users)
                {
                    worksheet.Cell(row, 1).Value = u.Name;
                    worksheet.Cell(row, 2).Value = u.Mobile;
                    worksheet.Cell(row, 3).Value = u.Email;
                    worksheet.Cell(row, 4).Value = u.Username;
                    worksheet.Cell(row, 5).Value = u.Password;
                    worksheet.Cell(row, 6).Value = u.Role;
                    row++;
                }

                // Styling
                worksheet.Columns().AdjustToContents();
                worksheet.Row(1).Style.Font.Bold = true;

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray(); // ✅ ONLY RETURN BYTE[]
                }
            }
        }

        //to download Emplyoee
        public byte[] ExportEmployeesToExcel(List<E_Waste_Management.Models.Employee> employees)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Employees");

                // Header (ONLY required fields)
                worksheet.Cell(1, 1).Value = "Name";
                worksheet.Cell(1, 2).Value = "Designation";
                worksheet.Cell(1, 3).Value = "Department";
                worksheet.Cell(1, 4).Value = "Email";
                worksheet.Cell(1, 5).Value = "Mobile";
                worksheet.Cell(1, 6).Value = "CPF";
                worksheet.Cell(1, 7).Value = "Grade";
                worksheet.Cell(1, 8).Value = "Date of Birth";
                worksheet.Cell(1, 9).Value = "Joining Date";
                worksheet.Cell(1, 10).Value = "Location";
                worksheet.Cell(1, 11).Value = "SubLocation";

                // Data
                int row = 2;
                foreach (var e in employees)
                {
                    worksheet.Cell(row, 1).Value = e.Name;
                    worksheet.Cell(row, 2).Value = e.Designation;
                    worksheet.Cell(row, 3).Value = e.Department;
                    worksheet.Cell(row, 4).Value = e.Email;
                    worksheet.Cell(row, 5).Value = e.Mobile;
                    worksheet.Cell(row, 6).Value = e.CPFNo;
                    worksheet.Cell(row, 7).Value = e.Grade;
                    worksheet.Cell(row, 8).Value = e.DateOfBirth;
                    worksheet.Cell(row, 9).Value = e.JoiningDate;
                    worksheet.Cell(row, 10).Value = e.Location?.LocationName;
                    worksheet.Cell(row, 11).Value = e.SubLocation?.SubLocationName;
                    row++;
                }

                // Styling
                worksheet.Columns().AdjustToContents();
                worksheet.Row(1).Style.Font.Bold = true;

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }
        //Download Location
        public byte[] ExportLocationsToExcel(List<Location> locations)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Locations");

                // Header
                worksheet.Cell(1, 1).Value = "Location Name";
                worksheet.Cell(1, 2).Value = "Address";
                worksheet.Cell(1, 3).Value = "State";
                worksheet.Cell(1, 4).Value = "Store";
                worksheet.Cell(1, 5).Value = "Plant Code";

                int row = 2;

                foreach (var l in locations)
                {
                    worksheet.Cell(row, 1).Value = l.LocationName;
                    worksheet.Cell(row, 2).Value = l.LocationAddress;
                    worksheet.Cell(row, 3).Value = l.State.StateName;   // ✅ navigation
                    worksheet.Cell(row, 4).Value = l.Store.StoreName;   // ✅ navigation
                    worksheet.Cell(row, 5).Value = l.PlantCode;
                    row++;
                }

                worksheet.Columns().AdjustToContents();
                worksheet.Row(1).Style.Font.Bold = true;

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }
    }
}