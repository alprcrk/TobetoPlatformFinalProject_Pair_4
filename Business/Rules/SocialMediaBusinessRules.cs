using Business.Constants;
using Core.Business.Rules;
using Core.CrossCuttingConcerns.Exceptions.Types;
using DataAccess.Abstracts;
using Entities.Concretes;

namespace Business.Rules
{

    public class SocialMediaBusinessRules : BaseBusinessRules<SocialMedia>
    {
        private readonly ISocialMediaDal _socialMediaDal;

        public SocialMediaBusinessRules(ISocialMediaDal socialMediaDal) : base(socialMediaDal)
        {
            _socialMediaDal = socialMediaDal;
        }

        // Eskiden sistemdeki TÜM hesaplar sayılıyordu ve 4. hesaptan sonra kimse ekleme yapamıyordu
        public async Task MaximumCountIsThree(Guid userId)
        {
            var result = await _socialMediaDal.GetListAsync(s => s.UserId == userId);

            if (result.Count >= 3)
            {
                throw new BusinessException(BusinessMessages.SocialMediaLimit);
            }
        }
    }
}
