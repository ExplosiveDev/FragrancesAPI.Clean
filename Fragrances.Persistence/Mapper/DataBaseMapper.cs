using AutoMapper;
using Fragrances.Core.DTOs;
using Fragrances.Persistence.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fragrances.Persistence.Mapper
{
    public class DataBaseMapper : Profile
    {
        public DataBaseMapper()
        {
            CreateMap<UserEntity, UserDTO>()
                .ReverseMap();
        }
    }
}
