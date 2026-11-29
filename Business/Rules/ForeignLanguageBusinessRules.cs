using Business.Abstracts;
using Business.Constants;
using Business.Dtos.ForeignLanguage.Requests;
using Business.Dtos.User.Responses;
using Core.Business.Rules;
using Core.CrossCuttingConcerns.Exceptions.Types;
using Core.Utilities.Messages;
using DataAccess.Abstracts;
using Entities.Concretes;

namespace Business.Rules
{
    public class ForeignLanguageBusinessRules : BaseBusinessRules<ForeignLanguage>
    {
        IForeignLanguageDal _foreignLanguageDal;
        IUserService _userService;

        // Not: Eskiden IForeignLanguageService de enjekte ediliyordu. ForeignLanguageManager da bu
        // kural sınıfına bağlı olduğundan döngüsel bağımlılık oluşuyor ve servis oluşturulamıyordu.
        public ForeignLanguageBusinessRules(IForeignLanguageDal foreignLanguageDal, IUserService userService) : base(foreignLanguageDal)
        {
            _foreignLanguageDal = foreignLanguageDal;
            _userService = userService;
        }

        /// <summary>Aynı dil aynı kullanıcıya ikinci kez eklenemez (diğer kullanıcıları etkilemez).</summary>
        public async Task LanguageExists(CreateForeignLanguageRequest createForeignLanguageRequest)
        {
            var existing = await _foreignLanguageDal.GetAsync(f =>
                f.UserId == createForeignLanguageRequest.UserId &&
                f.LanguageList == createForeignLanguageRequest.LanguageList);
            if (existing != null)
                throw new BusinessException(BusinessMessages.LanguageExists);
        }
        public async Task CheckIfUserExists(Guid userId)
        {
            GetByIdUserResponse user = await _userService.GetByIdAsync(userId);
            if (user == null)
            { throw new BusinessException(BusinessCoreMessages.EntityNotFound); }
        }
    }
}
