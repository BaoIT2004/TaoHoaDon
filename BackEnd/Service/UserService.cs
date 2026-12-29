

using BackEnd.DTOs.ApiResponse;
using BackEnd.DTOs.Auth;
using BackEnd.Models;
using BackEnd.Repositories;
using WebApplication1.DTOs.Auth;

namespace BackEnd.Service
{
    public class UserService
    {
        private readonly UserRepository _userRepository;
        private readonly PassWordService _passWordService;

        private readonly JwtService _jwtService;

        public UserService(
            UserRepository userRepository,
            PassWordService passWordService,
            JwtService jwtService
        )
        {
            _userRepository = userRepository;
            _passWordService = passWordService;
            _jwtService = jwtService;
        }

        //Register
        public async Task<ApiResponse<RegisterResponseDto>> RegisterAsync(RegisterRequestDto request)
        {
            //1.Validate dữ liệu đầu vào
            var errors = new List<string>(); // tạo danh sách trống dạng chuỗi
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                errors.Add("Name is required");
            }
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                errors.Add("Email is required");
            }
            if (string.IsNullOrWhiteSpace(request.Password))
            {
                errors.Add("PassWord is required");
            }
            if (!request.IsAcceptedTerms)
            {
                errors.Add("You must accept the terms and conditions.");
            }

            if (errors.Count > 0)
            {
                return new ApiResponse<RegisterResponseDto>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Status = false,
                    Message = "Registration data is invalid",
                    Data = null!,
                    Errors = errors
                };
            }

            var email = request.Email.Trim().ToLowerInvariant();
            var user = await _userRepository.GetUSerByEmailAsync(email);

            if (user != null)
            {
                return new ApiResponse<RegisterResponseDto>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Status = false,
                    Message = "Email already exists",
                    Data = null!,
                    Errors = new List<string>
                    {
                        "Email already exists"
                    }
                };
            }

            //3.Nhập người dùng
            var newUser = new User
            {
                Name = request.Name.Trim(),
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                IsAcceptedTerms = request.IsAcceptedTerms
            };

            //4.Lưu người dùng
            await _userRepository.AddUserAsync(newUser);
            return new ApiResponse<RegisterResponseDto>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = "Registration successful",
                Data = new RegisterResponseDto
                {
                    Id = newUser.Id,
                    Name = newUser.Name,
                    Email = newUser.Email,
                }
            };
        }


        //Đăng nhập
        public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                errors.Add("Email is required");
            }
            if (string.IsNullOrWhiteSpace(request.PasswordHash))
            {
                errors.Add("PassWord is required");
            }

            if (errors.Count > 0)
            {
                return new ApiResponse<LoginResponseDto>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Status = false,
                    Message = "Registration data is invalid",
                    Data = null!,
                    Errors = errors
                };
            }

            var email = request.Email.Trim().ToLowerInvariant();
            var user = await _userRepository.GetUSerByEmailAsync(email);
            if (user == null || !_passWordService.VerifyPassword(request.PasswordHash, user.PasswordHash))
            {
                return new ApiResponse<LoginResponseDto>
                {
                    StatusCode = StatusCodes.Status401Unauthorized,
                    Status = false,
                    Message = "Email or Password not correct",
                    Data = null!,
                    Errors = new List<string> { "Email or Password not correct" }
                };
            }

            // Tạo cặp access token
            var token = await _jwtService.GenerateToken(user);
            return new ApiResponse<LoginResponseDto>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = "Đăng nhập thành công",
                Data = new LoginResponseDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    AccessToken = token.AccessToken,
                    RefreshToken = token.RefreshToken
                }
            };
        }

        public async Task<ApiResponse<LoginResponseDto>> RefreshAsync(string refreshToken)
        {
            var result = await _jwtService.ValidateToken(refreshToken);
            if (result == null)
            {
                return new ApiResponse<LoginResponseDto>
                {
                    StatusCode = StatusCodes.Status401Unauthorized,
                    Status = false,
                    Message = "Refresh token không hợp lệ",
                    Data = null!
                };
            }

            var user = result.Value.User;
            var token = result.Value.Token;
            return new ApiResponse<LoginResponseDto>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = "Làm mới token thành công",
                Data = new LoginResponseDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    AccessToken = token.AccessToken,
                    RefreshToken = token.RefreshToken
                }
            };
        }
    }
}