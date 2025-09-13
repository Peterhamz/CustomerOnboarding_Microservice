using Customer.Data.Entities;
using CustomerServices.Models.DTOs;
using CustomerServices.Service.Repository_Contract_;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using webApi.Data;

namespace CustomerServices.Service.Repository
{
    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _db;
        private readonly INotificationService _notifier;
        private readonly PasswordHasher<Customers> _passwordHasher;

        public CustomerService(AppDbContext db, INotificationService notifier)
        {
            _db = db;
            _notifier = notifier;
            _passwordHasher = new PasswordHasher<Customers>();
        }

        public async Task<CustomerResponseDto> OnboardCustomerAsync(CustomerRequestDto dto)
        {
            // check duplicates
            if (await _db.Customers.AnyAsync(c => c.PhoneNumber == dto.PhoneNumber))
                throw new InvalidOperationException("Phone already exists.");

            var lga = await _db.Lgas.AsNoTracking()
                .Include(l => l.State)
                .FirstOrDefaultAsync(l => l.Id == dto.LgaId);

            if (lga == null || lga.StateId != dto.StateId)
                throw new InvalidOperationException("LGA does not belong to provided state.");

            var customer = new Customers
            {
                Id = Guid.NewGuid(),
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                StateId = dto.StateId,
                LgaId = dto.LgaId,
                CreatedAt = DateTime.UtcNow
            };

            customer.PasswordHash = _passwordHasher.HashPassword(customer, dto.Password);

            await using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                _db.Customers.Add(customer);
                await _db.SaveChangesAsync();

                var code = GenerateOtp();
                var otp = new Otp
                {
                    Id = Guid.NewGuid(),
                    CustomerId = customer.Id,
                    CodeHash = HashString(code),
                    CreatedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(5)
                };
                _db.OtpCodes.Add(otp);
                await _db.SaveChangesAsync();

                // mock send
                await _notifier.SendSmsAsync(customer.PhoneNumber, $"Your OTP is {code}");

                await tx.CommitAsync();

                return new CustomerResponseDto
                {
                   
                    PhoneNumber = customer.PhoneNumber,
                    Email = customer.Email,
                    IsPhoneVerified = customer.IsPhoneVerified,
                    State = lga.State.Name,
                    Lga = lga.Name,
                    CreatedAt = customer.CreatedAt
                };
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> VerifyOtpAsync(VerifyOtpRequestDto dto)
        {
            var customer = await _db.Customers
                .FirstOrDefaultAsync(c => c.PhoneNumber == dto.PhoneNumber);

            if (customer == null) throw new InvalidOperationException("Customer not found.");

            var otp = await _db.OtpCodes
                .Where(o => o.CustomerId == customer.Id && !o.IsUsed)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();

            if (otp == null || otp.ExpiresAt < DateTime.UtcNow)
                throw new InvalidOperationException("OTP invalid or expired.");

            if (otp.Attempts >= 5)
                throw new InvalidOperationException("Too many attempts.");

            if (HashString(dto.Code) != otp.CodeHash)
            {
                otp.Attempts++;
                await _db.SaveChangesAsync();
                return false;
            }

            otp.IsUsed = true;
            customer.IsPhoneVerified = true;
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<CustomerResponseDto>> GetAllCustomersAsync()
        {
            return await _db.Customers
                .Include(c => c.State)
                .Include(c => c.Lga)
                .Select(c => new CustomerResponseDto
                {
                    
                    PhoneNumber = c.PhoneNumber,
                    Email = c.Email,
                    IsPhoneVerified = c.IsPhoneVerified,
                    State = c.State.Name,
                    Lga = c.Lga.Name,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();
        }

        // Helpers
        private string GenerateOtp()
        {
            int num = RandomNumberGenerator.GetInt32(0, 1_000_000);
            return num.ToString("D6");
        }

        private string HashString(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);
        }

        public async Task<bool> ResendOtpAsync(ResendOtpRequestDto dto)
        {
            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == dto.PhoneNumber);
            if (customer == null)
                throw new InvalidOperationException("Customer not found.");

            var code = GenerateOtp();
            var otp = new Otp
            {
                Id = Guid.NewGuid(),
                CustomerId = customer.Id,
                CodeHash = HashString(code),
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(5)
            };

            _db.OtpCodes.Add(otp);
            await _db.SaveChangesAsync();

            // mock send
            await _notifier.SendSmsAsync(customer.PhoneNumber, $"Your new OTP is {code}");

            return true;
        }
    }


}