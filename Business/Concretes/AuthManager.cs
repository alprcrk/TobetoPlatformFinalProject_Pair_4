using System.Security.Cryptography;
using DataAccess.Abstracts;
using AutoMapper;
using Business.Abstracts;
using Business.Constants;
using Business.Dtos.Auth.Requests;
using Business.Dtos.Auth.Responses;
using Business.Dtos.Course.Requests;
using Business.Dtos.Course.Responses;
using Business.Dtos.User.Requests;
using Business.Dtos.User.Responses;
using Business.Rules;
using Business.ValidationRules.FluentValidation;
using Core.Aspects.Autofac.Validation;
using Core.CrossCuttingConcerns.Exceptions.Types;
using Core.Entities.Abstract;
using Core.Utilities.Security.Hashing;
using Core.Utilities.Security.JWT;
using Entities.Concretes;

namespace Business.Concretes
{
    public class AuthManager : IAuthService
    {
        IUserService _userService;
        IMapper _mapper;
        ITokenHelper _tokenHelper;
        AuthBusinessRules _authBusinessRules;
        IPasswordResetDal _passwordResetDal;
        IUserDal _userDal;
        IMailService _mailService;

        private static readonly TimeSpan PasswordResetLifetime = TimeSpan.FromHours(1);

        public AuthManager(IUserService userService, IMapper mapper, ITokenHelper tokenHelper, AuthBusinessRules authBusinessRules,
            IPasswordResetDal passwordResetDal, IUserDal userDal, IMailService mailService)
        {
            _userService = userService;
            _mapper = mapper;
            _tokenHelper = tokenHelper;
            _authBusinessRules = authBusinessRules;
            _passwordResetDal = passwordResetDal;
            _userDal = userDal;
            _mailService = mailService;
        }

        public AccessToken CreateAccesToken(IUser user)
        {
            var claims = _userService.GetClaims(user);
            var accesToken = _tokenHelper.CreateToken(user, claims);
            return accesToken;
        }

        [ValidationAspect(typeof(LoginValidator))]
        public async Task<IUser> Login(UserLoginRequest userLoginRequest)
        {
            return await _authBusinessRules.UserToCheck(userLoginRequest);

        }

        [ValidationAspect(typeof(RegisterValidator))]
        public async Task<IUser> Register(UserRegisterRequest userRegisterRequest)
        {
            userRegisterRequest.Email = PasswordPolicy.NormalizeEmail(userRegisterRequest.Email);
            userRegisterRequest.FirstName = userRegisterRequest.FirstName.Trim();
            userRegisterRequest.LastName = userRegisterRequest.LastName.Trim();
            await _authBusinessRules.UserExists(userRegisterRequest.Email);

            HashingHelper.CreatePasswordHash(userRegisterRequest.Password, out userRegisterRequest.passwordHash, out userRegisterRequest.passwordSalt);
            User user = _mapper.Map<User>(userRegisterRequest);
            CreateUserRequest createUserRequest = _mapper.Map<CreateUserRequest>(user);
            CreatedUserResponse createdUser = await _userService.AddAsync(createUserRequest);
            // Token, veritabanına kaydedilen kullanıcının Id'siyle üretilmeli
            // (eskiden kaydedilmemiş nesnenin boş Guid'i kullanılıyordu)
            user.Id = createdUser.Id;
            return user;
        }
    

        /// <summary>
        /// Şifre sıfırlama bağlantısı gönderir. E-posta kayıtlı olsun olmasın aynı şekilde döner,
        /// böylece kayıtlı adresler dışarıdan tespit edilemez.
        /// </summary>
        public async Task ForgotPasswordAsync(ForgotPasswordRequest forgotPasswordRequest)
        {
            User? user = await _userService.GetByMailAsync(forgotPasswordRequest.Email ?? "");
            if (user == null)
                return;

            string code = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            await _passwordResetDal.AddAsync(new PasswordReset
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Code = code
            });
            await _mailService.SendPasswordResetMailAsync(user.Email, user.FirstName, code);
        }

        public async Task ResetPasswordAsync(ResetPasswordRequest resetPasswordRequest)
        {
            PasswordReset? passwordReset = await _passwordResetDal.GetAsync(
                p => p.Code == resetPasswordRequest.Code && p.DeletedDate == null);

            if (passwordReset == null || passwordReset.CreatedDate < DateTime.UtcNow - PasswordResetLifetime)
                throw new BusinessException("Şifre sıfırlama bağlantısı geçersiz veya süresi dolmuş.");

            PasswordPolicy.Ensure(resetPasswordRequest.NewPassword);

            User? user = await _userDal.GetAsync(u => u.Id == passwordReset.UserId);
            if (user == null)
                throw new BusinessException("Şifre sıfırlama bağlantısı geçersiz veya süresi dolmuş.");

            HashingHelper.CreatePasswordHash(resetPasswordRequest.NewPassword, out byte[] passwordHash, out byte[] passwordSalt);
            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;
            await _userDal.UpdateAsync(user);

            // Kod tek kullanımlıktır
            await _passwordResetDal.DeleteAsync(passwordReset);
        }

    }


 }
