using AIAgentCustomer.Accounts;
using AIAgentCustomer.Data;
using AIAgentCustomer.Dtos;
using AIAgentCustomer.Services.Interfaces;
using AIAgentCustomer.Utilities;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

namespace AIAgentCustomer.Services.Repository
{
    public class UsersRepo: IUsers
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<UserRegistration> _userManager;//to create user
        private readonly SignInManager<UserRegistration> _signInManager;//  to signin user
        private readonly RoleManager<UserRoles> _roleManager;    
        private readonly IMapper _Mapper;
        public UsersRepo(ApplicationDbContext context, UserManager<UserRegistration> userManager,
            SignInManager<UserRegistration> signInManager, RoleManager<UserRoles> roleManager, IMapper Mapper)
        {
            _context = context;
            _roleManager = roleManager;
            _userManager = userManager;
            _signInManager = signInManager;
            _Mapper=Mapper;
                
        }

        public async Task<ApiResponse> CreateUser(UserRegistrationDto users)
        {
            var newuser = _Mapper.Map<UserRegistration>(users);
            newuser.UserName = users.FirstName + users.LastName;
            newuser.NormalizedEmail = newuser.Email;
            newuser.NormalizedUserName = newuser.UserName;
           // newuser.UserType = "Student";
            newuser.UserRole = "Customer";
            //newuser.EmailConfirmed = true;

            //Use this module to create Admin or user
            ApiResponse RS = new ApiResponse();
            //check if email existed before

            try
            {
                var existed = await _userManager.FindByEmailAsync(users.Email);

                if (existed == null)
                {
                    var isCreated = await _userManager.CreateAsync(newuser, users.Password);
                    if (isCreated.Succeeded)
                    {
                        //Add user to default role
                        //string DefaultRole = "Applicant";

                        var roleCheck = await _roleManager.RoleExistsAsync(newuser.UserRole);
                        var role = new UserRoles();
                        role.Name = newuser.UserRole;// "Applicant";
                        if (!roleCheck)//if not exist
                        {
                            //create the roles and seed them to the database  
                            //await RoleManager.CreateAsync(role.RoleName);
                            await _roleManager.CreateAsync(role);
                        }
                        await _userManager.AddToRoleAsync(newuser, newuser.UserRole);

                        RS.IsSuccess = true;
                        RS.Message = "Customer Created Successfuly";
                    }
                    else
                    {
                        RS.Errors = isCreated.Errors.Select(x => x.Description).ToList();
                        RS.IsSuccess = false;
                        RS.Message = "Customer Not Created, Check Error message";
                    }
                }
                else
                {
                    RS.Errors = new List<string>()
                    {
                        "Email already in use"
                    };
                    RS.Message = "Email already in use";
                    RS.IsSuccess = false;


                }
            }
            catch (Exception ex)
            {

            }

            return RS;
        }

        public async Task<ApiResponse> DeleteUser(string UserId)
        {
            throw new NotImplementedException();
        }

        public async Task<ApiResponse> GetAllUsers()
        {
            throw new NotImplementedException();
        }

        public async Task<ApiResponse> GetUser(string Email)
        {
            ApiResponse RS = new ApiResponse();
            var existedUser = await _userManager.Users.Where(x=>x.Email==Email).FirstOrDefaultAsync();

            if (existedUser != null)
            {
                RS.Data = existedUser;
                RS.IsSuccess = true;
            }

            return RS;
        }

        public async Task<ApiResponse> UpdateUser(UserRegistrationDto userDetails)
        {
            throw new NotImplementedException();
        }
    }
}
