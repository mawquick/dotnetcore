using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeApp.Models
{
    [Table("a00_empmst")]
    public class EmployeeMaster
    {
        [Key]
        [Column("emp_id")]
        public int EmpId { get; set; }

        [Required]
        [Column("emp_no")]
        [StringLength(10)]
        [Display(Name = "Employee No")]
        public string EmpNo { get; set; } = string.Empty;

        [Column("initial")]
        [StringLength(50)]
        [Display(Name = "Initial")]
        public string? Initial { get; set; }

        [Column("emp_name")]
        [StringLength(150)]
        [Display(Name = "Name")]
        public string? EmpName { get; set; }

        [Column("emp_nric")]
        [StringLength(12)]
        [Display(Name = "NRIC/ID No")]
        public string? EmpNric { get; set; }

        [Column("emp_blk")]
        [StringLength(5)]
        [Display(Name = "Block")]
        public string? EmpBlk { get; set; }

        [Column("emp_unit")]
        [StringLength(15)]
        [Display(Name = "Unit No")]
        public string? EmpUnit { get; set; }

        [Column("emp_addr1")]
        [StringLength(150)]
        [Display(Name = "Address Line 1")]
        public string? EmpAddr1 { get; set; }

        [Column("emp_addr2")]
        [StringLength(150)]
        [Display(Name = "Address Line 2")]
        public string? EmpAddr2 { get; set; }

        [Column("cit_id")]
        [StringLength(30)]
        [Display(Name = "City ID")]
        public string? CitId { get; set; }

        [Column("emp_postcd")]
        [StringLength(10)]
        [Display(Name = "Postal Code")]
        public string? EmpPostcd { get; set; }

        [Column("emp_state")]
        [StringLength(30)]
        [Display(Name = "State")]
        public string? EmpState { get; set; }

        [Column("emp_country")]
        [StringLength(30)]
        [Display(Name = "Country")]
        public string? EmpCountry { get; set; }

        [Column("emp_hp")]
        [StringLength(50)]
        [Display(Name = "Mobile No")]
        public string? EmpHp { get; set; }

        [Column("emp_email")]
        [StringLength(50)]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string? EmpEmail { get; set; }

        [Column("emp_gender")]
        [Display(Name = "Gender")]
        public byte? EmpGender { get; set; } // 1 = Male, 2 = Female, etc.

        [Column("emp_race")]
        [StringLength(20)]
        [Display(Name = "Race")]
        public string? EmpRace { get; set; }

        [Column("emp_marital")]
        [Display(Name = "Marital Status")]
        public byte? EmpMarital { get; set; } // 1 = Single, 2 = Married, etc.

        [Column("emp_DOB", TypeName = "date")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime? EmpDob { get; set; }

        [Column("dept_id")]
        [Display(Name = "Department")]
        public int? DeptId { get; set; }

        [Column("emp_grade")]
        [StringLength(10)]
        [Display(Name = "Grade")]
        public string? EmpGrade { get; set; }

        [Column("emp_designation")]
        [StringLength(100)]
        [Display(Name = "Designation")]
        public string? EmpDesignation { get; set; }

        [Column("emerg_contact1")]
        [StringLength(150)]
        [Display(Name = "Emergency Contact 1")]
        public string? EmergContact1 { get; set; }

        [Column("emerg_contact1_ph")]
        [StringLength(50)]
        [Display(Name = "Emergency Phone 1")]
        public string? EmergContact1Ph { get; set; }

        [Column("emerg_contact2")]
        [StringLength(150)]
        [Display(Name = "Emergency Contact 2")]
        public string? EmergContact2 { get; set; }

        [Column("emerg_contact2_ph")]
        [StringLength(50)]
        [Display(Name = "Emergency Phone 2")]
        public string? EmergContact2Ph { get; set; }

        [Column("emp_type")]
        [Display(Name = "Employment Type")]
        public byte? EmpType { get; set; } // Full-time, Part-time, Contract

        [Column("access_level")]
        [Display(Name = "Access Level")]
        public byte? AccessLevel { get; set; }

        [Column("report_to")]
        [Display(Name = "Reports To Manager")]
        public int? ReportTo { get; set; }

        [Column("hire_date", TypeName = "date")]
        [DataType(DataType.Date)]
        [Display(Name = "Hire Date")]
        public DateTime? HireDate { get; set; }

        [Column("last_work_date", TypeName = "date")]
        [DataType(DataType.Date)]
        [Display(Name = "Last Work Date")]
        public DateTime? LastWorkDate { get; set; }

        [Column("emp_rmk")]
        [Display(Name = "Remarks")]
        public string? EmpRmk { get; set; }

        [Column("sales_limit")]
        [Display(Name = "Sales Limit")]
        public double? SalesLimit { get; set; }

        [Column("emp_photo")]
        [Display(Name = "Photo")]
        public byte[]? EmpPhoto { get; set; }

        [Column("coy_name")]
        [StringLength(150)]
        [Display(Name = "Company Name")]
        public string? CoyName { get; set; }

        [Required]
        [Column("isactive")]
        [Display(Name = "Is Active")]
        public byte IsActive { get; set; } = 1; // 1 = Active, 0 = Inactive

        [Column("emp_sign")]
        [Display(Name = "Signature")]
        public byte[]? EmpSign { get; set; }

        [Required]
        [Column("createddate")]
        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Required]
        [Column("modifieddate")]
        [Display(Name = "Modified Date")]
        public DateTime ModifiedDate { get; set; } = DateTime.Now;

        [Required]
        [Column("createduser")]
        public int CreatedUser { get; set; } = 1;

        [Required]
        [Column("modifieduser")]
        public int ModifiedUser { get; set; } = 1;

        [Column("nationality")]
        [StringLength(50)]
        [Display(Name = "Nationality")]
        public string? Nationality { get; set; }

        [Column("pass_type_id")]
        [Display(Name = "Pass Type ID")]
        public byte? PassTypeId { get; set; }

        [Required]
        [Column("isSystemUser")]
        [Display(Name = "Is System User")]
        public bool IsSystemUser { get; set; } = false;

        [Column("second_report_to")]
        [Display(Name = "Second Reports To")]
        public int? SecondReportTo { get; set; }

        [Column("probation_end_date")]
        [Display(Name = "Probation End Date")]
        public DateTime? ProbationEndDate { get; set; }

        [Column("app_threshold_from")]
        [Display(Name = "Approval Threshold From")]
        public decimal? AppThresholdFrom { get; set; }

        [Column("app_threshold_to")]
        [Display(Name = "Approval Threshold To")]
        public decimal? AppThresholdTo { get; set; }

        [Column("labour_categ_id")]
        [Display(Name = "Labour Category ID")]
        public int? LabourCategId { get; set; }
    }
}
