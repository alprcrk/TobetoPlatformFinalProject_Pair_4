using Business.Dtos.Certificate.Requests;
using Business.Dtos.Certificate.Responses;
using Core.DataAccess.Paging;

namespace Business.Abstracts
{
    public interface ICertificateService
    {
        Task<Paginate<GetListCertificateResponse>> GetListAsync();
        Task<Paginate<GetListCertificateResponse>> GetListByUserIdAsync(Guid userId);
        Task<CreatedCertificateResponse> AddAsync(CreateCertificateRequest createCertificateRequest);
        Task<UpdatedCertificateResponse> UpdateAsync(UpdateCertificateRequest updateCertificateRequest);
        Task<DeletedCertificateResponse> DeleteAsync(Guid certificateId);

    }
}
