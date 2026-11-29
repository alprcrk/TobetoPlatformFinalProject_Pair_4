using Business.Dtos.Skill.Responses;
using AutoMapper;
using Business.Dtos.UserSkill.Requests;
using Business.Dtos.UserSkill.Responses;
using Core.DataAccess.Paging;
using Entities.Concretes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Profiles
{
    public class UserSkillMappingProfile : Profile
    {
        public UserSkillMappingProfile()
        {
            CreateMap<UserSkill, CreateUserSkillRequest>().ReverseMap();
            CreateMap<UserSkill, DeleteUserSkillRequest>().ReverseMap();
            CreateMap<UserSkill, CreatedUserSkillResponse>().ReverseMap();
            CreateMap<UserSkill, DeletedUserSkillResponse>().ReverseMap();
            CreateMap<UserSkill, GetListUserSkillResponse>().ReverseMap();


            CreateMap<Paginate<UserSkill>, Paginate<GetListUserSkillResponse>>().ReverseMap();

            // Kullanıcının yetkinlik listesi: Id = yetkinliğin Id'si, Name = yetkinliğin adı
            // (eskiden bu eşleme tanımlı değildi ve GetListByUserId çalışma anında hata veriyordu)
            CreateMap<UserSkill, GetListSkillResponse>()
                .ForMember(d => d.Id, o => o.MapFrom(s => s.SkillId))
                .ForMember(d => d.Name, o => o.MapFrom(s => s.Skill.Name));
            CreateMap<Paginate<UserSkill>, Paginate<GetListSkillResponse>>();

        }
    }
}
