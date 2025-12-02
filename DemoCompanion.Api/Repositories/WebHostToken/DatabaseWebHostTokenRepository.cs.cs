using DemoCompanion.Api.Data;
using DemoCompanion.Api.Entities;
using DemoCompanion.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.Ocsp;

namespace DemoCompanion.Api.Repositories.WebHostToken
{
    public class DatabaseWebHostTokenRepository(DemoCompanionDbContext context): DatabaseRepository<Entities.IntergrationToken>(context), IDatabaseWebHostTokenRepository
    {
        protected override DbSet<Entities.IntergrationToken> GetTable()
        {
            return context.IntergrationToken;
        }

        public async Task<string?> GetUserNameAsync(int organisationId)
        {
            var userName = await context.IntergrationToken
                .Where(o => o.OrganisationId == organisationId)
                .Select(o => o.UserName)
                .FirstOrDefaultAsync();

            return userName;

        }

        public async Task<ResponseDto<string>> SaveTokenAsync(IntergrationToken tokenDetails)
        {
            var existingToken = await context.IntergrationToken
               .FirstOrDefaultAsync(o => o.OrganisationId == tokenDetails.OrganisationId);


                if (existingToken is not null)
            {
                existingToken.AccessToken = tokenDetails.AccessToken;
                existingToken.RefreshToken = tokenDetails.RefreshToken;
                existingToken.ExpiresIn = tokenDetails.ExpiresIn;
                existingToken.UpdatedAt = tokenDetails.UpdatedAt;
                existingToken.Scope = tokenDetails.Scope;
                existingToken.Status = tokenDetails.Status;
                existingToken.ExpiresAt = tokenDetails.ExpiresAt;

            }
            else {

                await context.IntergrationToken.AddAsync(tokenDetails);

            }

            await context.SaveChangesAsync();
            return new ResponseDto<string>
            {
                Success = true,
                Message = "Token opgeslagen",
            };


        }
    }
}