using DAL.Implementations;
using DAL.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Services.Interfaces;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.AuthenticationDtos.InDto;
using Shared.Dtos.AuthenticationDtos.OutDto;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;

namespace Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly RoleDao _roleDAO;
        private readonly UserDAO _userDao;
        private readonly SellerDAO _sellerDAO;
        private readonly ITokenService _tokenService;
        private readonly VerificationTokenDAO _verificationTokenDao;
        private readonly IMailService _mailService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        [Required]
        private readonly string _tokenHashSecret;
        private readonly string? _baseUrl;

        private const int Iterations = 1000000;
        private const int HashSize = 64;

        public AuthService(
            UserDAO userDao,
            ITokenService tokenService,
            VerificationTokenDAO verificationTokenDao,
            IMailService mailService,
            IConfiguration configuration,
            ILogger<AuthService> logger,
            RoleDao roleDao,
            SellerDAO sellerDAO)
        {
            _roleDAO = roleDao;
            _userDao = userDao;
            _tokenService = tokenService;
            _verificationTokenDao = verificationTokenDao;
            _mailService = mailService;
            _configuration = configuration;
            _logger = logger;

            var config = _configuration.GetSection("SystemSettings");
            _tokenHashSecret = config["SecretKey"] ?? "";
            _baseUrl = config["BaseUrl"];
            _sellerDAO = sellerDAO;
        }

        public async Task<BaseResponseDto> LoginAsync(LoginDto loginDto)
        {
            var baseResponse = new BaseResponseDto();
            var user = await _userDao.GetUserByEmail(loginDto.Email, true,true);
            if (user == null || !VerifyHashedPassword(loginDto.Password, user.PasswordHash, user.PasswordSalt))
            {
                baseResponse.Result = ResultValue.Failed;
                baseResponse.Message = "Invalid email or password.";
                return baseResponse;
            }
            user.LastLogin = DateTime.UtcNow;
            await _userDao.UpdateUser(user);
            var token = _tokenService.CreateToken(user);
            var sellerDetail = await _sellerDAO.GetByUserId(user.Id,true);
            baseResponse.Result = ResultValue.Success;
            baseResponse.Data = new LoginResponseDto()
            {
                Role = user.Roles.First().Name,
                Token = token,
                UserId = user.Id,
                IsSellerVerified = sellerDetail != null ? sellerDetail.Sellerdetail!=null ? sellerDetail.Sellerdetail.IsVerified : null : null
            }; return baseResponse;
        }

        public async Task<BaseResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            var baseResponse = new BaseResponseDto();

            // 1. Validation: Check if the email is already registered
            if (await _userDao.GetUserByEmail(registerDto.Email) != null)
            {
                baseResponse.Result = ResultValue.Failed;
                baseResponse.Message = "Email is already registered.";
                return baseResponse;
            }

            // 2. Core Logic: Call the new dedicated method to add the user
            // Assuming _userDao is your service/layer containing the new AddUserAsync
            var newUser = await AddUserAsync(
                registerDto.UserName,
                registerDto.Email,
                registerDto.Password
            );

            if (newUser == null)
            {
                baseResponse.Result = ResultValue.Failed;
                baseResponse.Message = ErrorMessage.ServerError;

            }

            // 3. Response: Handle post-creation steps (like sending email) and return success
            // Optional: Trigger a verification email process here using the newUser.Id or newUser.Email

            baseResponse.Result = ResultValue.Success;
            baseResponse.Message = "Registration successful.";
            return baseResponse;
        }


        public async Task<BaseResponseDto> SendEmailVerificationTokenAsync(string email)
        {
            var baseResponse = new BaseResponseDto();
            var user = await _userDao.GetUserByEmail(email);

            if (user == null)
            {
                baseResponse.Result = ResultValue.Failed;
                baseResponse.Message = "User not found.";
                return baseResponse;
            }

            var (plainToken, hashedToken) = await _tokenService.GenerateEmailVerificationToken(user.Id);
            string verificationLink = $"{_baseUrl}/verify-email?token={plainToken}&userId={user.Id}";

            string subject = "Verify Your Email Address";
            string body = $"Please verify your email by clicking the following link: <br/><a href='{verificationLink}'>Click here to verify</a>";
            await _mailService.SendEmailAsync(user.Email, subject, body);

            _logger.LogInformation("Verification link for {Email}: {Link}", user.Email, verificationLink);

            baseResponse.Result = ResultValue.Success;
            baseResponse.Message = "A verification link has been sent to your email.";
            return baseResponse;
        }

        public async Task<BaseResponseDto> VerifyEmailAsync(string token, Guid userId)
        {
            var baseResponse = new BaseResponseDto();

            var checkedHashed = CreateTokenHash(token);
            var verificationToken = await _verificationTokenDao.GetVerificationTokenByTokenAndUserId(checkedHashed, userId);

            if (verificationToken == null || verificationToken.ExpiresAt < DateTime.UtcNow || verificationToken.IsUsed)
            {
                baseResponse.Result = ResultValue.Failed;
                baseResponse.Message = "Invalid or expired token.";
                return baseResponse;
            }

            var user = await _userDao.GetUserById(verificationToken.UserId);
            if (user == null)
            {
                baseResponse.Result = ResultValue.Failed;
                baseResponse.Message = "User not found.";
                return baseResponse;
            }

            user.IsActive = true;
            await _userDao.UpdateUser(user);
            verificationToken.IsUsed = true;
            await _verificationTokenDao.UpdateVerificationToken(verificationToken);

            baseResponse.Result = ResultValue.Success;
            baseResponse.Message = "Email verified successfully. You can now log in.";
            return baseResponse;
        }

        public async Task<BaseResponseDto> ForgotPasswordAsync(string email)
        {
            var baseResponse = new BaseResponseDto();
            var user = await _userDao.GetUserByEmail(email);
            if (user == null)
            {
                baseResponse.Result = ResultValue.Success;
                baseResponse.Message = "If an account with that email exists, a password reset link has been sent.";
                return baseResponse;
            }

            var (plainToken, hashedToken) = await _tokenService.GeneratePasswordResetToken(user.Id);
            string resetLink = $"{_baseUrl}/reset-password?token={plainToken}&userId={user.Id}";
            string subject = "Password Reset Request";
            string body = $"You requested to reset your password. Click the link: <br/><a href='{resetLink}'>Reset password</a>";

            await _mailService.SendEmailAsync(user.Email, subject, body);
            _logger.LogInformation("Password reset link for {Email}: {Link}", user.Email, resetLink);

            baseResponse.Result = ResultValue.Success;
            baseResponse.Message = "Password reset link has been sent to your email.";
            return baseResponse;
        }

        public async Task<BaseResponseDto> ResetPasswordAsync(Guid userId, string token, string newPassword)
        {
            var baseResponse = new BaseResponseDto();
            var checkedHashed = CreateTokenHash(token);
            var verificationToken = await _verificationTokenDao.GetVerificationTokenByTokenAndUserId(checkedHashed, userId);

            if (verificationToken == null || verificationToken.ExpiresAt < DateTime.UtcNow || verificationToken.IsUsed || verificationToken.TokenType != "PasswordReset")
            {
                baseResponse.Result = ResultValue.Failed;
                baseResponse.Message = "Invalid or expired token.";
                return baseResponse;
            }

            var user = await _userDao.GetUserById(verificationToken.UserId);
            if (user == null)
            {
                baseResponse.Result = ResultValue.Failed;
                baseResponse.Message = "User not found.";
                return baseResponse;
            }

            CreatePasswordHash(newPassword, out var passwordHash, out var passwordSalt);
            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;
            await _userDao.UpdateUser(user);
            verificationToken.IsUsed = true;
            await _verificationTokenDao.UpdateVerificationToken(verificationToken);

            baseResponse.Result = ResultValue.Success;
            baseResponse.Message = "Password has been reset successfully.";
            return baseResponse;
        }

        private static void CreatePasswordHash(string password, out string passwordHash, out string passwordSalt)
        {
            byte[] saltBytes = RandomNumberGenerator.GetBytes(16);
            passwordSalt = Convert.ToBase64String(saltBytes);

            using var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                saltBytes,
                Iterations,
                HashAlgorithmName.SHA512
            );
            byte[] hashBytes = pbkdf2.GetBytes(HashSize);
            passwordHash = Convert.ToBase64String(hashBytes);
        }

        public static bool VerifyHashedPassword(string password, string passwordHash, string passwordSalt)
        {
            byte[] saltBytes = Convert.FromBase64String(passwordSalt);
            byte[] hashBytes = Convert.FromBase64String(passwordHash);

            using var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                saltBytes,
                Iterations,
                HashAlgorithmName.SHA512
            );
            byte[] testHash = pbkdf2.GetBytes(HashSize);
            return CryptographicOperations.FixedTimeEquals(testHash, hashBytes);
        }

        private string CreateTokenHash(string token)
        {
            using var hmac = new HMACSHA512(Convert.FromBase64String(_tokenHashSecret));
            var hashedTokenBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(token));
            return Convert.ToBase64String(hashedTokenBytes);
        }

        #region outerMethod
        public async Task<User> AddUserAsync(string userName, string email, string password, bool isStaff = false)
        {
            // 1. Hash the password
            // NOTE: CreatePasswordHash is assumed to be accessible within this service/utility
            CreatePasswordHash(password, out var passwordHash, out var passwordSalt);

            Role? sRole = await _roleDAO.GetRoleByName(RoleConstant.Staff); 
            Role? uRole = await _roleDAO.GetRoleByName(RoleConstant.User);
            if (uRole == null|| sRole == null)
            {
                return null;
            }
            // 2. Create the User object
            var user = new User
            {
                Id = Guid.NewGuid(),
                UserName = userName,
                Email = email,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                IsActive = false,
                CreatedAt = DateTime.UtcNow,
                Roles = isStaff ?
                [
                    sRole
                ]:
                [
                    uRole
                ]
            };

            // 3. Add the user to the database
            // Assuming _userDao is now a repository/context or you're implementing the save here
            await _userDao.AddUser(user); // If AddUser just saves the entity

            // Or: await _context.Users.AddAsync(user); await _context.SaveChangesAsync();

            return user;
        }
        #endregion
    }
}
