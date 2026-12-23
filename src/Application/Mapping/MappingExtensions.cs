using Microsoft.AspNetCore.Identity;

namespace Application.Mapping
{
    public static class MappingExtensions
    {

        // State <-> StateDto
        public static StateDto ToDto(this State state) => new()
        {
            StateId = state.StateId,
            StateCode = state.StateCode,
            StateName = state.StateName
        };

        public static State ToEntity(this StateDto dto) => new()
        {
            StateId = dto.StateId,
            StateCode = dto.StateCode,
            StateName = dto.StateName
        };

        public static void MapTo(this StateDto dto, State entity)
        {
            entity.StateId = dto.StateId;
            entity.StateCode = dto.StateCode;
            entity.StateName = dto.StateName;
        }

        // MaintenanceType <-> MaintenanceTypeDto
        public static MaintenanceTypeDto ToDto(this MaintenanceType maintenancetype) => new()
        {
            MaintenanceTypeId = maintenancetype.MaintenanceTypeId,
            Name = maintenancetype.Name,
            Description = maintenancetype.Description
        };

        public static MaintenanceType ToEntity(this MaintenanceTypeDto dto) => new()
        {
            MaintenanceTypeId = dto.MaintenanceTypeId,
            Name = dto.Name,
            Description = dto.Description
        };

        public static void MapTo(this MaintenanceTypeDto dto, MaintenanceType entity)
        {
            entity.MaintenanceTypeId = dto.MaintenanceTypeId;
            entity.Name = dto.Name;
            entity.Description = dto.Description;
        }

        // PaymentMethod <-> PaymentMethodDto
        public static PaymentMethodDto ToDto(this PaymentMethod paymentmethod) => new()
        {
            PaymentMethodId = paymentmethod.PaymentMethodId,
            Name = paymentmethod.Name,
            Description = paymentmethod.Description
        };

        public static PaymentMethod ToEntity(this PaymentMethodDto dto) => new()
        {
            PaymentMethodId = dto.PaymentMethodId,
            Name = dto.Name,
            Description = dto.Description
        };

        public static void MapTo(this PaymentMethodDto dto, PaymentMethod entity)
        {
            entity.PaymentMethodId = dto.PaymentMethodId;
            entity.Name = dto.Name;
            entity.Description = dto.Description;
        }

        // ServiceRate <-> ServiceRateDto
        public static ServiceRateDto ToDto(this ServiceRate servicerate) => new()
        {
            ServiceRateId = servicerate.ServiceRateId,
            ServiceType = servicerate.ServiceType,
            HourlyRate = servicerate.HourlyRate
        };

        public static ServiceRate ToEntity(this ServiceRateDto dto) => new()
        {
            ServiceRateId = dto.ServiceRateId,
            ServiceType = dto.ServiceType,
            HourlyRate = dto.HourlyRate
        };

        public static void MapTo(this ServiceRateDto dto, ServiceRate entity)
        {
            entity.ServiceRateId = dto.ServiceRateId;
            entity.ServiceType = dto.ServiceType;
            entity.HourlyRate = dto.HourlyRate;
        }

        // Limousine <-> LimousineDto
        public static LimousineDto ToDto(this Limousine limousine) => new()
        {
            LimousineId = limousine.LimousineId,
            Make = limousine.Make,
            Model = limousine.Model,
            Year = limousine.Year,
            Color = limousine.Color,
            LicensePlate = limousine.LicensePlate,
            SeatingCapacity = limousine.SeatingCapacity,
            Amenities = limousine.Amenities,
            InsuranceDetails = limousine.InsuranceDetails,
            DriverName = limousine.DriverName,
            DriverContact = limousine.DriverContact,
            MaintenanceStatus = limousine.MaintenanceStatus,
            LastMaintenanceDate = limousine.LastMaintenanceDate,
            PurchaseDate = limousine.PurchaseDate,
            PurchasePrice = limousine.PurchasePrice,
            CurrentValue = limousine.CurrentValue,
            IsAvailable = limousine.IsAvailable
        };

        public static Limousine ToEntity(this LimousineDto dto) => new()
        {
            LimousineId = dto.LimousineId,
            Make = dto.Make,
            Model = dto.Model,
            Year = dto.Year,
            Color = dto.Color,
            LicensePlate = dto.LicensePlate,
            SeatingCapacity = dto.SeatingCapacity,
            Amenities = dto.Amenities,
            InsuranceDetails = dto.InsuranceDetails,
            DriverName = dto.DriverName,
            DriverContact = dto.DriverContact,
            MaintenanceStatus = dto.MaintenanceStatus,
            LastMaintenanceDate = dto.LastMaintenanceDate,
            PurchaseDate = dto.PurchaseDate,
            PurchasePrice = dto.PurchasePrice,
            CurrentValue = dto.CurrentValue,
            IsAvailable = dto.IsAvailable
        };

        public static void MapTo(this LimousineDto dto, Limousine entity)
        {
            entity.LimousineId = dto.LimousineId;
            entity.Make = dto.Make;
            entity.Model = dto.Model;
            entity.Year = dto.Year;
            entity.Color = dto.Color;
            entity.LicensePlate = dto.LicensePlate;
            entity.SeatingCapacity = dto.SeatingCapacity;
            entity.Amenities = dto.Amenities;
            entity.InsuranceDetails = dto.InsuranceDetails;
            entity.DriverName = dto.DriverName;
            entity.DriverContact = dto.DriverContact;
            entity.MaintenanceStatus = dto.MaintenanceStatus;
            entity.LastMaintenanceDate = dto.LastMaintenanceDate;
            entity.PurchaseDate = dto.PurchaseDate;
            entity.PurchasePrice = dto.PurchasePrice;
            entity.CurrentValue = dto.CurrentValue;
            entity.IsAvailable = dto.IsAvailable;
        }

        // Customer <-> CustomerDto
        public static CustomerDto ToDto(this Customer customer) => new()
        {
            CustomerId = customer.CustomerId,
            Name = customer.Name,
            AddressLine1 = customer.AddressLine1,
            AddressLine2 = customer.AddressLine2,
            City = customer.City,
            StateId = customer.StateId,
            ZipCode = customer.ZipCode,
            Phone = customer.Phone,
            Description = customer.Description,
            OtherDetails = customer.OtherDetails
        };

        public static Customer ToEntity(this CustomerDto dto) => new()
        {
            CustomerId = dto.CustomerId,
            Name = dto.Name,
            AddressLine1 = dto.AddressLine1,
            AddressLine2 = dto.AddressLine2,
            City = dto.City,
            StateId = dto.StateId,
            ZipCode = dto.ZipCode,
            Phone = dto.Phone,
            Description = dto.Description,
            OtherDetails = dto.OtherDetails
        };

        public static void MapTo(this CustomerDto dto, Customer entity)
        {
            entity.CustomerId = dto.CustomerId;
            entity.Name = dto.Name;
            entity.AddressLine1 = dto.AddressLine1;
            entity.AddressLine2 = dto.AddressLine2;
            entity.City = dto.City;
            entity.StateId = dto.StateId;
            entity.ZipCode = dto.ZipCode;
            entity.Phone = dto.Phone;
            entity.Description = dto.Description;
            entity.OtherDetails = dto.OtherDetails;
        }

        // Driver <-> DriverDto
        public static DriverDto ToDto(this Driver driver) => new()
        {
            DriverId = driver.DriverId,
            Name = driver.Name,
            AddressLine1 = driver.AddressLine1,
            AddressLine2 = driver.AddressLine2,
            City = driver.City,
            StateId = driver.StateId,
            ZipCode = driver.ZipCode,
            Phone = driver.Phone,
            OtherDetails = driver.OtherDetails
        };

        public static Driver ToEntity(this DriverDto dto) => new()
        {
            DriverId = dto.DriverId,
            Name = dto.Name,
            AddressLine1 = dto.AddressLine1,
            AddressLine2 = dto.AddressLine2,
            City = dto.City,
            StateId = dto.StateId,
            ZipCode = dto.ZipCode,
            Phone = dto.Phone,
            OtherDetails = dto.OtherDetails
        };

        public static void MapTo(this DriverDto dto, Driver entity)
        {
            entity.DriverId = dto.DriverId;
            entity.Name = dto.Name;
            entity.AddressLine1 = dto.AddressLine1;
            entity.AddressLine2 = dto.AddressLine2;
            entity.City = dto.City;
            entity.StateId = dto.StateId;
            entity.ZipCode = dto.ZipCode;
            entity.Phone = dto.Phone;
            entity.OtherDetails = dto.OtherDetails;
        }

        // Account <-> AccountDto
        public static AccountDto ToDto(this Account account) => new()
        {
            AccountId = account.AccountId,
            CustomerId = account.CustomerId,
            Name = account.Name,
            Description = account.Description
        };

        public static Account ToEntity(this AccountDto dto) => new()
        {
            AccountId = dto.AccountId,
            CustomerId = dto.CustomerId,
            Name = dto.Name,
            Description = dto.Description
        };

        public static void MapTo(this AccountDto dto, Account entity)
        {
            entity.AccountId = dto.AccountId;
            entity.CustomerId = dto.CustomerId;
            entity.Name = dto.Name;
            entity.Description = dto.Description;
        }

        // Contract <-> ContractDto
        public static ContractDto ToDto(this Contract contract) => new()
        {
            ContractId = contract.ContractId,
            CustomerId = contract.CustomerId,
            Name = contract.Name,
            Description = contract.Description
        };

        public static Contract ToEntity(this ContractDto dto) => new()
        {
            ContractId = dto.ContractId,
            CustomerId = dto.CustomerId,
            Name = dto.Name,
            Description = dto.Description
        };

        public static void MapTo(this ContractDto dto, Contract entity)
        {
            entity.ContractId = dto.ContractId;
            entity.CustomerId = dto.CustomerId;
            entity.Name = dto.Name;
            entity.Description = dto.Description;
        }

        // Booking <-> BookingDto
        public static BookingDto ToDto(this Booking booking) => new()
        {
            BookingId = booking.BookingId,
            LimousineId = booking.LimousineId,
            CustomerId = booking.CustomerId,
            DriverId = booking.DriverId,
            ServiceRateId = booking.ServiceRateId,
            Name = booking.Name,
            Description = booking.Description
        };

        public static Booking ToEntity(this BookingDto dto) => new()
        {
            BookingId = dto.BookingId,
            LimousineId = dto.LimousineId,
            CustomerId = dto.CustomerId,
            DriverId = dto.DriverId,
            ServiceRateId = dto.ServiceRateId,
            Name = dto.Name,
            Description = dto.Description
        };

        public static void MapTo(this BookingDto dto, Booking entity)
        {
            entity.BookingId = dto.BookingId;
            entity.LimousineId = dto.LimousineId;
            entity.CustomerId = dto.CustomerId;
            entity.DriverId = dto.DriverId;
            entity.ServiceRateId = dto.ServiceRateId;
            entity.Name = dto.Name;
            entity.Description = dto.Description;
        }

        // Servicing <-> ServicingDto
        public static ServicingDto ToDto(this Servicing servicing) => new()
        {
            ServicingId = servicing.ServicingId,
            LimousineId = servicing.LimousineId,
            MaintenanceTypeId = servicing.MaintenanceTypeId,
            Date = servicing.Date
        };

        public static Servicing ToEntity(this ServicingDto dto) => new()
        {
            ServicingId = dto.ServicingId,
            LimousineId = dto.LimousineId,
            MaintenanceTypeId = dto.MaintenanceTypeId,
            Date = dto.Date
        };

        public static void MapTo(this ServicingDto dto, Servicing entity)
        {
            entity.ServicingId = dto.ServicingId;
            entity.LimousineId = dto.LimousineId;
            entity.MaintenanceTypeId = dto.MaintenanceTypeId;
            entity.Date = dto.Date;
        }

        // TransactionRecord <-> TransactionRecordDto
        public static TransactionRecordDto ToDto(this TransactionRecord transactionrecord) => new()
        {
            TransactionRecordId = transactionrecord.TransactionRecordId,
            AccountId = transactionrecord.AccountId,
            PaymentMethodId = transactionrecord.PaymentMethodId,
            Name = transactionrecord.Name,
            Amount = transactionrecord.Amount,
            Description = transactionrecord.Description,
            OtherDetails = transactionrecord.OtherDetails
        };

        public static TransactionRecord ToEntity(this TransactionRecordDto dto) => new()
        {
            TransactionRecordId = dto.TransactionRecordId,
            AccountId = dto.AccountId,
            PaymentMethodId = dto.PaymentMethodId,
            Name = dto.Name,
            Amount = dto.Amount,
            Description = dto.Description,
            OtherDetails = dto.OtherDetails
        };

        public static void MapTo(this TransactionRecordDto dto, TransactionRecord entity)
        {
            entity.TransactionRecordId = dto.TransactionRecordId;
            entity.AccountId = dto.AccountId;
            entity.PaymentMethodId = dto.PaymentMethodId;
            entity.Name = dto.Name;
            entity.Amount = dto.Amount;
            entity.Description = dto.Description;
            entity.OtherDetails = dto.OtherDetails;
        }

        // CustomerReview <-> CustomerReviewDto
        public static CustomerReviewDto ToDto(this CustomerReview customerreview) => new()
        {
            CustomerReviewId = customerreview.CustomerReviewId,
            CustomerId = customerreview.CustomerId,
            BookingId = customerreview.BookingId,
            Rating = customerreview.Rating,
            Comments = customerreview.Comments,
            ReviewDate = customerreview.ReviewDate
        };

        public static CustomerReview ToEntity(this CustomerReviewDto dto) => new()
        {
            CustomerReviewId = dto.CustomerReviewId,
            CustomerId = dto.CustomerId,
            BookingId = dto.BookingId,
            Rating = dto.Rating,
            Comments = dto.Comments,
            ReviewDate = dto.ReviewDate
        };

        public static void MapTo(this CustomerReviewDto dto, CustomerReview entity)
        {
            entity.CustomerReviewId = dto.CustomerReviewId;
            entity.CustomerId = dto.CustomerId;
            entity.BookingId = dto.BookingId;
            entity.Rating = dto.Rating;
            entity.Comments = dto.Comments;
            entity.ReviewDate = dto.ReviewDate;
        }

        // ViewVehicleAvailability <-> ViewVehicleAvailabilityDto
        public static ViewVehicleAvailabilityDto ToDto(this ViewVehicleAvailability viewvehicleavailability) => new()
        {
            ViewVehicleAvailabilityId = viewvehicleavailability.ViewVehicleAvailabilityId,
            BookingId = viewvehicleavailability.BookingId,
            AvailabilityDate = viewvehicleavailability.AvailabilityDate
        };

        public static ViewVehicleAvailability ToEntity(this ViewVehicleAvailabilityDto dto) => new()
        {
            ViewVehicleAvailabilityId = dto.ViewVehicleAvailabilityId,
            BookingId = dto.BookingId,
            AvailabilityDate = dto.AvailabilityDate
        };

        public static void MapTo(this ViewVehicleAvailabilityDto dto, ViewVehicleAvailability entity)
        {
            entity.ViewVehicleAvailabilityId = dto.ViewVehicleAvailabilityId;
            entity.BookingId = dto.BookingId;
            entity.AvailabilityDate = dto.AvailabilityDate;
        }

        // IdentityUser <-> UserDto
        public static UserDto ToDto(this IdentityUser user) => new()
        {
            Id = user.Id,
            Username = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            EmailConfirmed = user.EmailConfirmed,
            PhoneNumberConfirmed = user.PhoneNumberConfirmed,
            TwoFactorEnabled = user.TwoFactorEnabled
        };

        // Collection helpers
        public static IEnumerable<StateDto> ToDtos(this IEnumerable<State> states) =>
            states.Select(s => s.ToDto());

        public static IEnumerable<MaintenanceTypeDto> ToDtos(this IEnumerable<MaintenanceType> maintenancetypes) =>
            maintenancetypes.Select(m => m.ToDto());

        public static IEnumerable<PaymentMethodDto> ToDtos(this IEnumerable<PaymentMethod> paymentmethods) =>
            paymentmethods.Select(p => p.ToDto());

        public static IEnumerable<ServiceRateDto> ToDtos(this IEnumerable<ServiceRate> servicerates) =>
            servicerates.Select(s => s.ToDto());

        public static IEnumerable<LimousineDto> ToDtos(this IEnumerable<Limousine> limousines) =>
            limousines.Select(l => l.ToDto());

        public static IEnumerable<CustomerDto> ToDtos(this IEnumerable<Customer> customers) =>
            customers.Select(c => c.ToDto());

        public static IEnumerable<DriverDto> ToDtos(this IEnumerable<Driver> drivers) =>
            drivers.Select(d => d.ToDto());

        public static IEnumerable<AccountDto> ToDtos(this IEnumerable<Account> accounts) =>
            accounts.Select(a => a.ToDto());

        public static IEnumerable<ContractDto> ToDtos(this IEnumerable<Contract> contracts) =>
            contracts.Select(c => c.ToDto());

        public static IEnumerable<BookingDto> ToDtos(this IEnumerable<Booking> bookings) =>
            bookings.Select(b => b.ToDto());

        public static IEnumerable<ServicingDto> ToDtos(this IEnumerable<Servicing> servicings) =>
            servicings.Select(s => s.ToDto());

        public static IEnumerable<TransactionRecordDto> ToDtos(this IEnumerable<TransactionRecord> transactionrecords) =>
            transactionrecords.Select(t => t.ToDto());

        public static IEnumerable<CustomerReviewDto> ToDtos(this IEnumerable<CustomerReview> customerreviews) =>
            customerreviews.Select(c => c.ToDto());

        public static IEnumerable<ViewVehicleAvailabilityDto> ToDtos(this IEnumerable<ViewVehicleAvailability> viewvehicleavailabilitys) =>
            viewvehicleavailabilitys.Select(v => v.ToDto());

        public static IEnumerable<UserDto> ToDtos(this IEnumerable<IdentityUser> users) =>
            users.Select(u => u.ToDto());

        // AuthResult -> AuthResponseDto
        public static AuthResponseDto ToDto(this AuthResult authResult) => new()
        {
            IsAuthenticated = authResult.Success,
            Token = authResult.Token,
            Message = authResult.Message
        };

    }
}

