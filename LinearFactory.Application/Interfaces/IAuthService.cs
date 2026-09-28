using LinearFactory.Application.DTOs.Auth;

namespace LinearFactory.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<bool> VerifyEmailCodeAsync(VerifyCodeDto dto);
    Task ResendVerificationCodeAsync(ResendCodeDto dto);
    Task ForgotPasswordAsync(ForgotPasswordDto dto);
    Task<bool> VerifyPasswordResetCodeAsync(VerifyCodeDto dto);
    Task<bool> ResetPasswordAsync(ResetPasswordDto dto);
    Task<bool> ChangePasswordAsync(string userId, ChangePasswordDto dto);
    Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto dto);
}
