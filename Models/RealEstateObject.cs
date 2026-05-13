using System.ComponentModel.DataAnnotations.Schema;

namespace PracticeWork8.Models;

public class RealEstateObject
{
    public int RealEstateObjectId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public double Area { get; set; }

    public double Price { get; set; }

    public RentalStatus RentalStatus { get; set; }

    public int OwnerId { get; set; }

    public Owner? Owner { get; set; }

    [NotMapped]
    public string OwnerName => Owner?.FullName ?? "Не вказано";

    [NotMapped]
    public string PriceText => $"{Price:N0} грн";

    [NotMapped]
    public string AreaText => $"{Area:N1} м²";

    [NotMapped]
    public string RentalStatusText
    {
        get
        {
            return RentalStatus switch
            {
                RentalStatus.Available => "Вільний",
                RentalStatus.Rented => "В орендi",
                RentalStatus.Reserved => "Заброньований",
                RentalStatus.Maintenance => "Обслуговування",
                _ => "Невідомо"
            };
        }
    }
}