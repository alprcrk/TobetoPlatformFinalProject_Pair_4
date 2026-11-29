using AutoMapper;
using Business.Abstracts;
using Business.BusinessAspects.Autofac;
using Business.Dtos.User.Requests;
using Business.Dtos.User.Responses;
using Business.Rules;
using Core.DataAccess.Paging;
using Core.Entities.Abstract;
using Core.Utilities.Security.Hashing;
using DataAccess.Abstracts;
using Entities.Concretes;

namespace Business.Concretes
{
    public class UserManager : IUserService
    {
        private IUserDal _userDal;
        private IMapper _mapper;
        private UserBusinessRules _userBusinessRules;

        public UserManager(IUserDal userDal, IMapper mapper, UserBusinessRules userBusinessRules)
        {
            _userDal = userDal;
            _mapper = mapper;
            _userBusinessRules = userBusinessRules;
        }

        public async Task<CreatedUserResponse> AddAsync(CreateUserRequest createUserRequest)
        {
            User user = _mapper.Map<User>(createUserRequest);
            user.Id = Guid.NewGuid();

            User createdUser = await _userDal.AddAsync(user);

            return _mapper.Map<CreatedUserResponse>(createdUser);
        }

        [SecuredOperation("admin")]
        public async Task<Paginate<GetListUserResponse>> GetListAsync()
        {
            var data = await _userDal.GetListAsync();
            return _mapper.Map<Paginate<GetListUserResponse>>(data);
        }
        public async Task<DeletedUserResponse> DeleteAsync(Guid userId)
        {
            User user = await _userBusinessRules.CheckIfExistsById(userId);

            await _userDal.DeleteAsync(user);
            return _mapper.Map<DeletedUserResponse>(user);
        }

        public async Task<UpdatedUserResponse> UpdateAsync(UpdateUserRequest updateUserRequest)
        {
            await _userBusinessRules.CheckIfExistsById(updateUserRequest.Id);

            User user = await _userDal.GetAsync(p => p.Id == updateUserRequest.Id);
            _mapper.Map(updateUserRequest, user);
            // Şifre burada değiştirilmez; mevcut şifre doğrulaması için ChangePasswordAsync kullanılır
            await _userDal.UpdateAsync(user);
            return _mapper.Map<UpdatedUserResponse>(user);
        }

        public List<IOperationClaim> GetClaims(IUser user)
        {
            return _userDal.GetClaims(user);
        }

        public async Task<User> GetByMailAsync(string mail)
        {
            return await _userDal.GetAsync(u => u.Email == mail);
        }
        public async Task<GetUserResponse> GetUserByMailAsync(string mail)
        {
            User user = await _userBusinessRules.CheckIfExistsByMail(mail);

            return _mapper.Map<GetUserResponse>(user);
        }
        public async Task<GetByIdUserResponse> GetByIdAsync(Guid userId)
        {
            User user = await _userBusinessRules.CheckIfExistsById(userId);
            return _mapper.Map<GetByIdUserResponse>(user);
        }

    

        public async Task ChangePasswordAsync(ChangePasswordRequest changePasswordRequest)
        {
            User user = await _userBusinessRules.CheckIfExistsById(changePasswordRequest.UserId);

            if (!HashingHelper.VerifyPasswordHash(changePasswordRequest.OldPassword ?? "", user.PasswordHash, user.PasswordSalt))
                throw new Core.CrossCuttingConcerns.Exceptions.Types.BusinessException("Mevcut şifreniz hatalı.");

            if (string.IsNullOrWhiteSpace(changePasswordRequest.NewPassword) || changePasswordRequest.NewPassword.Length < 6)
                throw new Core.CrossCuttingConcerns.Exceptions.Types.BusinessException("Yeni şifre en az 6 karakter olmalıdır.");

            HashingHelper.CreatePasswordHash(changePasswordRequest.NewPassword, out byte[] passwordHash, out byte[] passwordSalt);
            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;
            await _userDal.UpdateAsync(user);
        }

    }

}