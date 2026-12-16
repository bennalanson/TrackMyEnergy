using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Kalkulator_Energi.Models
{
    public class ElectricalApplianceModel
    {
        [Required(ErrorMessage = "Please enter Appliance")]
        [Display(Name = "Appliance Name")]
        public string SelectedApplianceName { get; set; }

        // Populates the dropdown options
        public IEnumerable<SelectListItem> ApplianceNameList { get; set; }

        [Required(ErrorMessage = "Number Of Appliance")]
        [Display(Name = "Number Of Appliance")]
        //[EmailAddress(ErrorMessage = "Invalid email format")]
        public int NumberOfAppliance { get; set; }

        public string UnitType { get; set; }

        [Required]
        public Int32 Power { get; set; }

        [Required]
        public Int32 UsagePerDay { get; set; }
    }
}
