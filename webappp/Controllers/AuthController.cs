using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Services.Contracts;
using Services.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using webappp.DAL;
using webappp.Models;

namespace webappp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private IUserService userService;
        private IEmailContentService EmailContentService;
        private EmailUtility emailUtility;

        public AuthController(IUserService _userService, IEmailContentService _emailContentService, EmailUtility _emailUtility)
        {
            userService = _userService;
            EmailContentService = _emailContentService;
            emailUtility = _emailUtility;
        }


        [HttpPost("Signup")]

        public IActionResult Signup([FromBody] User model)
        {
            try
            {
                User _user = new User();
                _user = userService.GetUsers(x => x.Email == model.Email && x.IsActive == true).FirstOrDefault();
                if (_user != null)
                {
                    return Ok(0);
                }
                else if (_user == null)
                {
                    model.Password = EncryptUtil.EncryptString(model.Password);
                    model.ConfirmPassword = EncryptUtil.EncryptString(model.ConfirmPassword);
                    model.IsActive = true;
                    model.IsVerified = false;
                    model.EmailToken = GenerateEmailToken();
                    userService.InsertUser(model);

                    var verificationUrl = $"{Request.Scheme}://{Request.Host}/api/auth/verify?token={Uri.EscapeDataString(model.EmailToken)}";
                    SendVerificationEmail(model.Email, verificationUrl);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
            return Ok();
        }

        public static string GenerateEmailToken()
        {
            using (var random = RandomNumberGenerator.Create())
            {
                var tokenData = new byte[32];
                random.GetBytes(tokenData);
                return Convert.ToBase64String(tokenData);
            }
        }

        [HttpGet("SendVerificationEmail")]
        public void SendVerificationEmail(string EmailTo, string verificationUrl)
        {

            try
            {
                EmailContent emailContent = new EmailContent();
                emailContent = EmailContentService.GetEmailContents(x => x.EmailType == "SignupVerification" && x.IsActive == true).FirstOrDefault();
                //EmailType Column mein se signupverfication 
                //FirstOrDefault ka matlub k jb usay mil jaye ga wahi search krna rok de 
                if (emailContent != null)
                {
                    string userName = EmailTo.Split('@')[0];
                    string appName = "Student Management System";
                    string emailBody = emailContent.EmailBody
                    .Replace("{UserName}", userName)
                    .Replace("{VerificationLink}", verificationUrl)
                    .Replace("{AppName}", appName);
                    emailUtility.SendEmail(EmailTo, emailContent.EmailSubject, emailBody, null, null, null);

                }
            }
            catch (Exception ex)
            {
                throw;
            }


        }

        [HttpGet("verify")]
        public IActionResult verify(string token)
        {
            var user = userService.GetUsers(x => x.EmailToken == token).FirstOrDefault();
            if (user == null)
            {
                return NotFound("Email Is Already Verified");
            } //agar user null mila tou usay message show kr dou user not found ka agr mil gya tou is verfied true token 
            else
            {
                user.IsVerified = true;
                user.EmailToken = null;
                userService.UpdateUser(user);



            }
            return Ok("Hurray! Your Email Verified Successfully!");

        }


       
    [HttpPost("SignIn")]

        public IActionResult SignIn([FromBody] User model)
        {


            try
            {
                User _user = new User();
                _user = userService.GetUsers(x => x.Email == model.Email && x.IsActive == true).FirstOrDefault();
                if (_user != null)
                {
                    if (_user.IsVerified != true)
                    {

                        return NotFound("Your Email is not Verfied");
                    }
                    else
                    {

                        var DecryptedPassword = EncryptUtil.DecryptString(_user.Password);                         
                        if(model.Password == DecryptedPassword )
                        {
                            var tokenHandler = new JwtSecurityTokenHandler();
                            var key = Encoding.UTF8.GetBytes(HttpContext.RequestServices.GetRequiredService<IConfiguration>()["Jwt:Key"]);
                            var tokenDescriptor = new SecurityTokenDescriptor { 
                            
                                Subject= new ClaimsIdentity(new[]
                                {
                                new Claim(ClaimTypes.Email,_user.Email.ToString()),
                                new Claim(ClaimTypes.NameIdentifier,_user.SmsUserId.ToString())


                                }),

                                Expires= DateTime.UtcNow.AddHours(1),
                                Issuer= HttpContext.RequestServices.GetRequiredService<IConfiguration>()["Jwt:Issuer"],
                                Audience = HttpContext.RequestServices.GetRequiredService<IConfiguration>()["Jwt:Audience"],
                                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                            };

                            var token = tokenHandler.CreateToken(tokenDescriptor);
                            var jwtToken = tokenHandler.WriteToken(token);
                            return Ok(new
                            {
                                token = jwtToken,
                                email = _user.Email,
                                SmsUserId = _user.SmsUserId
                            });
                        }
                        else if (model.Password != DecryptedPassword)
                        {

                            if (_user.InvalidAttempts > 3)
                            {
                                _user.IsBlocked = true;
                                userService.UpdateUser(_user);

                            }
                            else if (_user.InvalidAttempts <= 3)
                            {
                                _user.InvalidAttempts = _user.InvalidAttempts + 1;
                                userService.UpdateUser(_user);

                            }


                        }
                    }
                }

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);

            }
        }
    }
}