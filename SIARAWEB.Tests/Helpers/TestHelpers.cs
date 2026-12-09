using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Moq;
using SIARAWEB.Data;
using SIARAWEB.Models;

namespace SIARAWEB.Tests.Helpers
{
    public static class TestHelpers
    {
        public static ApplicationDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "SIARAWEB_TestDb_" + Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        public static Mock<UserManager<ApplicationUser>> CreateMockUserManager(
            List<ApplicationUser>? initialUsers = null,
            Dictionary<string, List<string>>? userRoles = null)
        {
            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            var userManagerMock = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            var users = initialUsers ?? new List<ApplicationUser>();
            var roles = userRoles ?? new Dictionary<string, List<string>>();

            userManagerMock.Setup(m => m.FindByIdAsync(It.IsAny<string>()))
                .ReturnsAsync((string id) => users.FirstOrDefault(u => u.Id == id));

            userManagerMock.Setup(m => m.FindByNameAsync(It.IsAny<string>()))
                .ReturnsAsync((string name) => users.FirstOrDefault(u => u.UserName == name || u.Email == name));

            userManagerMock.Setup(m => m.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                .ReturnsAsync((ClaimsPrincipal principal) =>
                {
                    var id = principal.FindFirstValue(ClaimTypes.NameIdentifier);
                    return users.FirstOrDefault(u => u.Id == id);
                });

            userManagerMock.Setup(m => m.GetUserId(It.IsAny<ClaimsPrincipal>()))
                .Returns((ClaimsPrincipal principal) => principal.FindFirstValue(ClaimTypes.NameIdentifier));

            userManagerMock.Setup(m => m.IsInRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
                .ReturnsAsync((ApplicationUser user, string role) =>
                {
                    if (roles.TryGetValue(user.Id, out var userRoleList))
                    {
                        return userRoleList.Contains(role);
                    }
                    return false;
                });

            userManagerMock.Setup(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
                .ReturnsAsync((ApplicationUser user, string role) =>
                {
                    if (!roles.TryGetValue(user.Id, out var userRoleList))
                    {
                        userRoleList = new List<string>();
                        roles[user.Id] = userRoleList;
                    }
                    if (!userRoleList.Contains(role))
                    {
                        userRoleList.Add(role);
                    }
                    return IdentityResult.Success;
                });

            userManagerMock.Setup(m => m.RemoveFromRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
                .ReturnsAsync((ApplicationUser user, string role) =>
                {
                    if (roles.TryGetValue(user.Id, out var userRoleList))
                    {
                        userRoleList.Remove(role);
                    }
                    return IdentityResult.Success;
                });

            userManagerMock.Setup(m => m.UpdateSecurityStampAsync(It.IsAny<ApplicationUser>()))
                .ReturnsAsync((ApplicationUser user) =>
                {
                    user.SecurityStamp = Guid.NewGuid().ToString();
                    return IdentityResult.Success;
                });

            return userManagerMock;
        }

        public static ClaimsPrincipal CreateClaimsPrincipal(string userId, string userName, string[] roles, int? departamentoId = null)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Name, userName)
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            if (departamentoId.HasValue)
            {
                claims.Add(new Claim("DepartamentoId", departamentoId.Value.ToString()));
            }

            var identity = new ClaimsIdentity(claims, "TestAuth");
            return new ClaimsPrincipal(identity);
        }

        public static ControllerContext CreateControllerContext(ClaimsPrincipal user)
        {
            var httpContext = new DefaultHttpContext { User = user };
            return new ControllerContext
            {
                HttpContext = httpContext
            };
        }

        public static ITempDataDictionary CreateTempData()
        {
            var tempDataProvider = new Mock<ITempDataProvider>();
            return new TempDataDictionary(new DefaultHttpContext(), tempDataProvider.Object);
        }

        public static IFormFile CreateMockFormFile(string fileName, byte[] content, string contentType = "application/pdf")
        {
            var fileMock = new Mock<IFormFile>();
            var ms = new MemoryStream(content);

            fileMock.Setup(f => f.FileName).Returns(fileName);
            fileMock.Setup(f => f.Length).Returns(content.Length);
            fileMock.Setup(f => f.ContentType).Returns(contentType);
            fileMock.Setup(f => f.OpenReadStream()).Returns(() => new MemoryStream(content));
            fileMock.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
                .Returns((Stream target, CancellationToken token) => target.WriteAsync(content, 0, content.Length, token));

            return fileMock.Object;
        }
    }
}
