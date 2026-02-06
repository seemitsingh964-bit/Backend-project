using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend_project.Model
{
    [Table("EmployeeMaster")]
    public class EmployeeMaster
    {
        [Key]
        [Column("Row_Id")]
        public int Row_Id { get; set; }

        [Required]
        [Column(TypeName = "varchar(8)")]
        [MaxLength(8)]
        public string EmployeeCode { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [MaxLength(50)]
        public string LastName { get; set; }

        // Foreign keys
        public int CountryId { get; set; }
        public int StateId { get; set; }
        public int CityId { get; set; }

        [Required]
        [Column(TypeName = "varchar(100)")]
        [MaxLength(100)]
        public string EmailAddress { get; set; }

        [Required]
        [Column(TypeName = "varchar(15)")]
        [MaxLength(15)]
        public string MobileNumber { get; set; }

        [Required]
        [Column(TypeName = "varchar(12)")]
        [MaxLength(12)]
        public string PanNumber { get; set; }

        [Required]
        [Column(TypeName = "varchar(20)")]
        [MaxLength(20)]
        public string PassportNumber { get; set; }

        [MaxLength(100)]
        public string ProfileImage { get; set; }

        // tinyint in SQL maps well to byte in .NET
        public byte? Gender { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime DateOfBirth { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DateOfJoinee { get; set; }

        [Required]
        [Column(TypeName = "datetime")]
        public DateTime CreatedDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? UpdatedDate { get; set; }

        [Required]
        public bool IsDeleted { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DeletedDate { get; set; }

        // Optional navigation properties — keep if you want EF relationships
        public Country Country { get; set; }
        public State State { get; set; }
        public City City { get; set; }
    }
}
