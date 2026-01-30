using AutoMapper;
using Fiap.Api.Donation6;
using Microsoft.Extensions.Logging;

namespace Fiap.Api.Donation6Test
{
    public  class BaseTest
    {
        public IMapper _mapper;

        public BaseTest()
        {
            ILoggerFactory loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

            var mapperConfig = new MapperConfiguration(
                config => {
                    config.AddProfile<MappingProfile>();
                },
                loggerFactory
            );

            _mapper = mapperConfig.CreateMapper();

        }

    }
}
