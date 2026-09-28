using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using LinearFactory.Application.DTOs.Auth;
using LinearFactory.Application.Interfaces;

namespace LinearFactory.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtTokenGenerator _jwtTokenGenerator;
    private readonly IEmailService _emailService;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        JwtTokenGenerator jwtTokenGenerator,
        IEmailService emailService,
        IOptions<JwtSettings> jwtSettings)
    {
        _userManager = userManager;
        _jwtTokenGenerator = jwtTokenGenerator;
        _emailService = emailService;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        if (dto.Password != dto.ConfirmPassword)
            throw new Exception("Passwords do not match.");

        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
            throw new Exception("User with this email already exists.");

        var code = CodeGenerator.Generate6DigitCode();

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName,
            EmailConfirmed = false,
            VerificationCode = code,
            VerificationCodeExpiry = DateTime.UtcNow.AddMinutes(10)
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new Exception($"Registration failed: {errors}");
        }

        await _userManager.AddToRoleAsync(user, "Operator");

        await _emailService.SendEmailAsync(
            user.Email,
            "LinearFactory - Email Verification Code",
            $@"
            <div style='font-family:Arial,sans-serif;max-width:400px;margin:0 auto;padding:20px;'>
                <h2 style='color:#333;'>Welcome to LinearFactory!</h2>
                <p>Your verification code is:</p>
                <div style='background-color:#f4f4f4;padding:20px;text-align:center;border-radius:8px;margin:20px 0;'>
                    <span style='font-size:32px;font-weight:bold;letter-spacing:8px;color:#2196F3;'>{code}</span>
                </div>
                <p style='color:#666;font-size:14px;'>This code expires in 10 minutes.</p>
                <p style='color:#666;font-size:14px;'>If you didn't create an account, please ignore this email.</p>
            </div>"
        );

        return new AuthResponseDto
        {
            UserId = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            Roles = new List<string> { "Operator" }
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            throw new Exception("Invalid email or password.");

        if (!user.EmailConfirmed)
            throw new Exception("Email is not verified. Please enter your verification code.");

        var isPasswordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!isPasswordValid)
            throw new Exception("Invalid email or password.");

        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = _jwtTokenGenerator.GenerateAccessToken(user, roles);
        var refreshToken = _jwtTokenGenerator.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
        await _userManager.UpdateAsync(user);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            Expiration = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            UserId = user.Id,
            Email = user.Email!,
            FullName = user.FullName,
            Roles = roles
        };
    }

    public async Task<bool> VerifyEmailCodeAsync(VerifyCodeDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            throw new Exception("User not found.");

        if (user.EmailConfirmed)
            throw new Exception("Email is already verified.");

        if (user.VerificationCode != dto.Code)
            throw new Exception("Invalid verification code.");

        if (user.VerificationCodeExpiry < DateTime.UtcNow)
            throw new Exception("Verification code has expired. Please request a new one.");

        user.EmailConfirmed = true;
        user.VerificationCode = null;
        user.VerificationCodeExpiry = null;
        await _userManager.UpdateAsync(user);

        return true;
    }

    public async Task ResendVerificationCodeAsync(ResendCodeDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null || user.EmailConfirmed)
            return;

        var code = CodeGenerator.Generate6DigitCode();

        user.VerificationCode = code;
        user.VerificationCodeExpiry = DateTime.UtcNow.AddMinutes(10);
        await _userManager.UpdateAsync(user);

        await _emailService.SendEmailAsync(
            user.Email!,
            "LinearFactory - New Verification Code",
            $@"
            <div style='font-family:Arial,sans-serif;max-width:400px;margin:0 auto;padding:20px;'>
                <h2 style='color:#333;'>New Verification Code</h2>
                <p>Your new verification code is:</p>
                <div style='background-color:#f4f4f4;padding:20px;text-align:center;border-radius:8px;margin:20px 0;'>
                    <span style='font-size:32px;font-weight:bold;letter-spacing:8px;color:#2196F3;'>{code}</span>
                </div>
                <p style='color:#666;font-size:14px;'>This code expires in 10 minutes.</p>
            </div>"
        );
    }

    public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            return;

        var code = CodeGenerator.Generate6DigitCode();

        user.PasswordResetCode = code;
        user.PasswordResetCodeExpiry = DateTime.UtcNow.AddMinutes(10);
        await _userManager.UpdateAsync(user);

        await _emailService.SendEmailAsync(
            user.Email!,
            "LinearFactory - Password Reset Code",
            $@"
            <div style='font-family:Arial,sans-serif;max-width:400px;margin:0 auto;padding:20px;'>
                <h2 style='color:#333;'>Password Reset</h2>
                <p>Your password reset code is:</p>
                <div style='background-color:#f4f4f4;padding:20px;text-align:center;border-radius:8px;margin:20px 0;'>
                    <span style='font-size:32px;font-weight:bold;letter-spacing:8px;color:#e53935;'>{code}</span>
                </div>
                <p style='color:#666;font-size:14px;'>This code expires in 10 minutes.</p>
                <p style='color:#666;font-size:14px;'>If you didn't request this, please ignore this email.</p>
            </div>"
        );
    }

    public async Task<bool> VerifyPasswordResetCodeAsync(VerifyCodeDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            throw new Exception("User not found.");

        if (user.PasswordResetCode != dto.Code)
            throw new Exception("Invalid reset code.");

        if (user.PasswordResetCodeExpiry < DateTime.UtcNow)
            throw new Exception("Reset code has expired. Please request a new one.");

        return true;
    }

    public async Task<bool> ResetPasswordAsync(ResetPasswordDto dto)
    {
        if (dto.NewPassword != dto.ConfirmPassword)
            throw new Exception("Passwords do not match.");

        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            throw new Exception("User not found.");

        if (user.PasswordResetCode != dto.Code)
            throw new Exception("Invalid reset code.");

        if (user.PasswordResetCodeExpiry < DateTime.UtcNow)
            throw new Exception("Reset code has expired. Please request a new one.");

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, dto.NewPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new Exception($"Password reset failed: {errors}");
        }

        user.PasswordResetCode = null;
        user.PasswordResetCodeExpiry = null;
        await _userManager.UpdateAsync(user);

        return true;
    }

    public async Task<bool> ChangePasswordAsync(string userId, ChangePasswordDto dto)
    {
        if (dto.NewPassword != dto.ConfirmPassword)
            throw new Exception("Passwords do not match.");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            throw new Exception("User not found.");

        var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new Exception($"Password change failed: {errors}");
        }

        return true;
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto dto)
    {
        var principal = _jwtTokenGenerator.GetPrincipalFromExpiredToken(dto.AccessToken);
        if (principal == null)
            throw new Exception("Invalid access token.");

        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _userManager.FindByIdAsync(userId!);

        if (user == null || user.RefreshToken != dto.RefreshToken || user.RefreshTokenExpiryTime < DateTime.UtcNow)
            throw new Exception("Invalid or expired refresh token.");

        var roles = await _userManager.GetRolesAsync(user);
        var newAccessToken = _jwtTokenGenerator.GenerateAccessToken(user, roles);
        var newRefreshToken = _jwtTokenGenerator.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
        await _userManager.UpdateAsync(user);

        return new AuthResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            Expiration = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            UserId = user.Id,
            Email = user.Email!,
            FullName = user.FullName,
            Roles = roles
        };
    }
}
