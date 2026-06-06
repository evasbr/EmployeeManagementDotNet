using System.ComponentModel.DataAnnotations;

namespace EmployeeDataManagement.ViewModels
{
    public enum GenderType
    {
        male,
        female
    }

    public class EmployeeCreateViewModel
    {
        [Required(ErrorMessage = "Nomor Induk Kependudukan (NIK) wajib diisi")]
        [RegularExpression(@"^[0-9]{16}$", ErrorMessage = "NIK harus berupa 16 digit angka")]
        [Display(Name = "Nomor Induk Kependudukan (NIK)")]
        public string RawNik { get; set; } = default!;

        [Required(ErrorMessage = "Nama Lengkap wajib diisi")]
        [StringLength(255, ErrorMessage = "Nama terlalu panjang (maksimal 255 karakter")]
        [Display(Name = "Nama Lengkap")]
        public string FullName { get; set; } = default!;

        [Required(ErrorMessage = "Silakan pilih jenis kelamin")]
        [Display(Name = "Jenis Kelamin")]
        [EnumDataType(typeof(GenderType), ErrorMessage = "Pilihan jenis kelamin tidak valid")]
        public string Gender { get; set; } = default!;

        [Required(ErrorMessage = "Tanggal Lahir wajib diisi")]
        [DataType(DataType.Date)]
        [Display(Name = "Tanggal Lahir")]
        public DateOnly BirthDate { get; set; }

        [Required(ErrorMessage = "Alamat tidak boleh kosong")]
        [StringLength(500, ErrorMessage = "Alamat terlalu panjang (maksimal 500 karakter)")]
        [Display(Name = "Alamat Lengkap")]
        public string Address { get; set; } = default!;

        [Required(ErrorMessage = "Silakan pilih negara asal")]
        [Display(Name = "Negara")]
        public string Nationality { get; set; } = default!;
    }

}