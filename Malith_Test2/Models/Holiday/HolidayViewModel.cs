using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Malith_Test2.Models.Holiday
{
    public class HolidayViewModel
    {
        // Primary Key (Hidden in the form)
        public int HolidayId { get; set; }

        // Requirement 4.2: Mandatory Date
        [Required(ErrorMessage = "Holiday Date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Holiday Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime HolidayDate { get; set; }

        // Requirement 4.2: Mandatory Name
        [Required(ErrorMessage = "Holiday Name is required.")]
        [StringLength(100, ErrorMessage = "Holiday Name cannot exceed 100 characters.")]
        [Display(Name = "Holiday Name")]
        public string HolidayName { get; set; }

        // Requirement 4.2: Mandatory Holiday Type (Public, Company, Special, Optional)
        // This stores the selected value from the dropdown
        [Required(ErrorMessage = "Please select a Holiday Type.")]
        [Display(Name = "Holiday Type")]
        public string HolidayType { get; set; }

        // Requirement 4.2: Mandatory Day Type (Full Day, Half Day - Morning, etc.)
        [Required(ErrorMessage = "Please select a Day Type.")]
        [Display(Name = "Day Type")]
        public string DayType { get; set; }

        // Requirement 4.2: Optional Description
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Description")]
        public string Description { get; set; }

        public IEnumerable<SelectListItem> HolidayTypeOptions { get; set; }
    }
}