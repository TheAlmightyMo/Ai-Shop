using Ai_Shop.APIs.Dtos;
using Ai_Shop.APIs.Errors;
using Ai_Shop.APIs.Extentions;
using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Entities.Identity;
using Ai_Shop.Core.Model;
using Ai_Shop.Core.Services.contract;
using Ai_Shop.Service;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using System.Security.Claims;

namespace Ai_Shop.APIs.Controllers
{

    public class AuthTestController : APIBaseController
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;
        private readonly IUrlHelperFactory _urlHelperFactory;
        private readonly IEmailService _emailService;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IAuthService _authService;

        public AuthTestController(UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            ITokenService tokenService,
            IMapper mapper,
            IUrlHelperFactory urlHelperFactory,
            IEmailService emailService,
            RoleManager<IdentityRole> roleManager,
            IAuthService authService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _mapper = mapper;
            _urlHelperFactory = urlHelperFactory;
            _emailService = emailService;
            _roleManager = roleManager;
            _authService = authService;
        }
        //Register
        [HttpPost("Register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto model)
        {

            if (CheckEmailExists(model.Email).Result.Value)
                return BadRequest(new ApiResponse(400, "This Email Already Exists!"));

            var User = new AppUser()
            {
                DisplayName = model.DisplayName,
                Email = model.Email,
                UserName = model.Email.Split('@')[0],
                
            };
            var Result = await _userManager.CreateAsync(User, model.Password);
            if (!Result.Succeeded) return BadRequest(new ApiResponse(400));
            await _userManager.AddToRoleAsync(User, "User");

            var ReturnedUser = new UserDto()
            {
                DisplayName = User.DisplayName,
                Email = User.Email,
                Token = await _tokenService.CreateTokenAsync(User, _userManager),
                Roles = new List<string> { "User" }
            };
            return Ok(ReturnedUser);
        }

        //Login
        [HttpPost("Login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto model)
        {
            var User = await _userManager.FindByEmailAsync(model.Email);
            if (User is null) return Unauthorized(new ApiResponse(401));
            var Result = await _signInManager.CheckPasswordSignInAsync(User, model.Password, false);
            if (!Result.Succeeded) return Unauthorized(new ApiResponse(401));
            var rolesList = await _userManager.GetRolesAsync(User);
            
            return Ok(new UserDto()
            {
                DisplayName = User.DisplayName,
                Email = User.Email,
                Token = await _tokenService.CreateTokenAsync(User, _userManager),
                Roles = rolesList.ToList()  
            });
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("addrole")]
        public async Task<IActionResult> AddRoleAsync([FromBody] AddRoleModel model)
        {
            var result = await _authService.AddRoleAsync(model);

            if (!string.IsNullOrEmpty(result))
                return BadRequest(new ApiResponse(400, result));

            return Ok(model);
        }

        ////Get Current User
        //[Authorize]
        //[HttpGet("GetCurrentUser")]
        //public async Task<ActionResult<UserDto>> GetCurrentUser()
        //{
        //    var Email = User.FindFirstValue(ClaimTypes.Email);
        //    var user = await _userManager.FindByEmailAsync(Email);

        //    var ReturnedUser = new UserDto()
        //    {
        //        DisplayName = user.DisplayName,
        //        Email = user.Email,

        //        Token = await _tokenService.CreateTokenAsync(user, _userManager)
        //    };
        //    return Ok(ReturnedUser);
        //}

        //[Authorize]
        //[HttpGet("Address")]
        //public async Task<ActionResult<AddressDto>> GetCurrentUserAddress()
        //{
        //    var user = await _userManager.FindUserWithAddressAsync(User);
        //    var MappedAddress = _mapper.Map<Core.Entities.Identity.Address, AddressDto>(user.Address);
        //    return Ok(MappedAddress);
        //}


        //[Authorize]
        //[HttpPut("UpdateAddress")]
        //public async Task<ActionResult<AddressDto>> UpdateAddress(AddressDto UpdatedAddress)
        //{

        //    var user = await _userManager.FindUserWithAddressAsync(User);
        //    if (user is null) return Unauthorized(new ApiResponse(401));
        //    var address = _mapper.Map<AddressDto, Core.Entities.Identity.Address>(UpdatedAddress);
        //    address.Id = user.Address.Id;
        //    user.Address = address;
        //    var Result = await _userManager.UpdateAsync(user);

        //    if (!Result.Succeeded) return BadRequest(new ApiResponse(400));
        //    return Ok(UpdatedAddress);
        //}

        [HttpGet("EmailExists")]
        public async Task<ActionResult<bool>> CheckEmailExists(string Email)
        {
            return await _userManager.FindByEmailAsync(Email) is not null;
        }

        //[Authorize]
        //[HttpPost("ChangePassword")]
        //public async Task<ActionResult> ChangePassword(ChangePasswordDto model)
        //{
        //    var user = await _userManager.FindByEmailAsync(User.FindFirstValue(ClaimTypes.Email));
        //    if (user is null) return NotFound(new ApiResponse(404));

        //    var result = await _userManager.CheckPasswordAsync(user, model.CurrentPassword);
        //    if (!result) return BadRequest(new ApiResponse(400, "Incorrect current password"));

        //    var changePasswordResult = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        //    if (!changePasswordResult.Succeeded) return BadRequest(new ApiResponse(400, "Failed to change password"));

        //    return Ok(new ApiResponse(200, "Password changed successfully"));
        //}

        //[Authorize]
        //[HttpPost("SignOut")]
        //public async Task<ActionResult> Signout()
        //{
        //    await _signInManager.SignOutAsync();
        //    return Ok();
        //}

        //[HttpPost("ForgotPassword")]
        //public async Task<IActionResult> ForgotPassword(string Email)
        //{
        //    var user = await _userManager.FindByEmailAsync(Email);
        //    if (user is null) return NotFound(new ApiResponse(404, "User Not Found !"));
        //    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        //    var urlHelper = _urlHelperFactory.GetUrlHelper(ControllerContext);
        //    var resetpasswordurl = urlHelper.Link("ResetPassword", new { Email = user.Email, Token = token });
        //    var email = new Email()
        //    {
        //        Subject = "Reset Your Password",
        //        To = Email,
        //        Body = !string.IsNullOrEmpty(resetpasswordurl) ? resetpasswordurl : ""

        //    };
        //    await _emailService.SendEmailAsync(email);
        //    return Ok(new { ResetPasswordUrl = resetpasswordurl });
        //}

        //[HttpPost("ResetPassword", Name = "ResetPassword")]
        //public async Task<IActionResult> ResetPassword(string NewPassord, string token, string email)
        //{
        //    var user = await _userManager.FindByEmailAsync(email);

        //    var result = await _userManager.ResetPasswordAsync(user, token, NewPassord);

        //    if (result.Succeeded)
        //    {
        //        return Ok(StatusCodes.Status200OK);

        //    }
        //    else
        //        return BadRequest(new ApiResponse(400, "failed to reset password"));
        //}

    }
}
