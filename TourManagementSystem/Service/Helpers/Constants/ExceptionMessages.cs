namespace Service.Helpers.Constants

{
    public static class ExceptionMessages
    {

        public const string InvalidId = "ID müsbət olmalıdır.";
        public const string InvalidDateRange = "Başlanğıc tarix son tarixdən böyük ola bilməz.";
        public const string InvalidPriceRange = "Minimum qiymət maksimum qiymətdən böyük ola bilməz.";


        public const string TourNotFound = "Tur tapılmadı.";
        public const string TourNameRequired = "Turun adı boş ola bilməz.";
        public const string DestinationRequired = "İstiqamət boş ola bilməz.";
        public const string PastTourStartDate = "Turun başlama tarixi bugündən əvvəl ola bilməz.";
        public const string InvalidPrice =
       "Qiymət 0.01 ilə 99999999.99 AZN arasında olmalı və ən çox 2 onluq rəqəm saxlamalıdır.";
        public const string InvalidFilterPrice =
            "Filtr qiyməti 0 ilə 99999999.99 AZN arasında olmalı və ən çox 2 onluq rəqəm saxlamalıdır.";
        public const string InvalidCapacity = "Tutum müsbət olmalıdır.";
        public const string TourHasBookings = "Rezervasiyası olan tur silinə bilməz.";
        public const string InvalidTopCount = "Nəticə sayı müsbət olmalıdır.";
        public const string CapacityExceeded = "Tutum rezervasiya edilmiş yer sayından az ola bilməz.";
        public const string KeywordRequired = "Axtarış sözü boş ola bilməz.";


        public const string BookingNotFound = "Rezervasiya tapılmadı.";
        public const string CustomerNameRequired = "Müştərinin adı boş ola bilməz.";
        public const string InvalidSeatCount = "Yer sayı müsbət olmalıdır.";
        public const string NotEnoughSeats = "Kifayət qədər boş yer yoxdur.";
        public const string InvalidBookingStatus = "Rezervasiya statusu yanlışdır.";


        public const string FullNameRequired = "Ad və soyad boş ola bilməz.";
        public const string InvalidFullName = "Ad və soyad düzgün daxil edilməyib.";
        public const string EmailRequired = "E-poçt boş ola bilməz.";
        public const string InvalidEmail = "E-poçt formatı yanlışdır.";
        public const string EmailAlreadyExists = "Bu e-poçt artıq istifadə olunur.";
        public const string PasswordRequired = "Şifrə boş ola bilməz.";
        public const string WeakPassword = "Şifrə ən azı 8 simvoldan ibarət olmalı, böyük hərf, kiçik hərf, rəqəm və xüsusi simvol saxlamalıdır.";
        public const string ConfirmPasswordRequired = "Şifrə təsdiqi boş ola bilməz.";
        public const string PasswordMismatch = "Şifrələr uyğun gəlmir.";
        public const string InvalidCredentials = "E-poçt və ya şifrə yanlışdır";


        public const string DatabaseConnectionError =
    "Verilənlər bazasına qoşulmaq mümkün olmadı. Bağlantını yoxlayın.";

        public const string DatabaseUpdateError =
            "Məlumatların bazada saxlanılması zamanı xəta baş verdi.";

        public const string DatabaseOperationError =
            "Verilənlər bazasında əməliyyat zamanı xəta baş verdi.";
    }
}