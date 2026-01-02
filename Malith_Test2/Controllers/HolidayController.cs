using Malith_Test2.DAL.Implementation.Holiday;
using Malith_Test2.DAL.Models.Holiday;
using Malith_Test2.Models.Holiday;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;


namespace Malith_Test2.Controllers
{
    public class HolidayController : Controller
    {
        private readonly HolidayRepository _holidayRepository = new HolidayRepository();
        [HttpGet]
        public async Task<ActionResult> DefineHolidays()
        {
            // 1. Fetch data from Repository
            var dbTypes = await _holidayRepository.GetAllHolidayTypesAsync();

            // 2. Create the Model
            var model = new HolidayViewModel();

            // 3. Populate the Dropdown List in the Model
            model.HolidayTypeOptions = dbTypes.Select(t => new SelectListItem
            {
                Text = t.TypeName,
                Value = t.TypeName
            }).ToList();

            // 4. Return the Model
            return View(model);
        }

        [HttpPost]
        public async Task<JsonResult> SaveHolidayType(int id, string typeName, string colorCode)
        {
            try
            {
                // Ensure repository is initialized
                // var _holidayRepository = ...

                int result = await _holidayRepository.AddHolidayTypeAsync(id, typeName, colorCode);

                if (result == -1)
                {
                    return Json(new { success = false, message = "This Holiday Type name already exists." });
                }

                return Json(new { success = true, message = "Saved successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetHolidayTypesList()
        {
            try
            {
                var types = await _holidayRepository.GetAllHolidayTypesAsync();

                return Json(new { success = true, data = types }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> DeleteHolidayType(int id)
        {
            try
            {
                await _holidayRepository.DeleteHolidayTypeAsync(id);
                return Json(new { success = true, message = "Deleted successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveHoliday(HolidayViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new { success = false, message = "Please fill in all required fields." });
                }

                // --- MAPPING: ViewModel -> DataModel ---
                var dataModel = new HolidayDataModel
                {
                    HolidayId = viewModel.HolidayId,
                    HolidayDate = viewModel.HolidayDate,
                    HolidayName = viewModel.HolidayName,
                    HolidayType = viewModel.HolidayType,
                    DayType = viewModel.DayType,
                    Description = viewModel.Description
                };

                // Pass the 'dataModel' to the repository instead of the viewModel
                int resultId = await _holidayRepository.SaveHolidayAsync(dataModel);

                if (resultId > 0)
                {
                    return Json(new { success = true, message = "Holiday saved successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to save holiday database record." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "System Error: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetHolidays()
        {
            try
            {
                var holidays = await _holidayRepository.GetAllHolidaysAsync();

                // Map to FullCalendar Event Object Structure
                var events = holidays.Select(h => new
                {
                    id = h.HolidayId,
                    title = h.HolidayName,
                    start = h.HolidayDate.ToString("yyyy-MM-dd"), // FullCalendar needs ISO Date
                    extendedProps = new
                    {
                        holidayType = h.HolidayType,
                        dayType = h.DayType,
                        description = h.Description,
                        colorCode = h.ColorCode // Pass the joined color
                    }
                });

                return Json(events, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> DeleteHoliday(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return Json(new { success = false, message = "Invalid Holiday ID." });
                }

                // Execute Delete
                await _holidayRepository.DeleteHolidayAsync(id);

                return Json(new { success = true, message = "Holiday deleted successfully." });
            }
            catch (Exception ex)
            {
                // Log the exception
                return Json(new { success = false, message = "System Error: " + ex.Message });
            }
        }
    }
}