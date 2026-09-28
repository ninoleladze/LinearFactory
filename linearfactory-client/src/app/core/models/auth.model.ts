export interface RegisterDto {
  fullName: string;
  email: string;
  password: string;
  confirmPassword: string;
}
export interface VerifyCodeDto {
  email: string;
  code: string;
}
export interface ResendCodeDto {
  email: string;
}
export interface LoginDto {
  email: string;
  password: string;
}
export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiration: string;
  userId: string;
  email: string;
  fullName: string;
  roles: string[];
}
export interface ForgotPasswordDto {
  email: string;
}
export interface ResetPasswordDto {
  email: string;
  code: string;
  newPassword: string;
  confirmPassword: string;
}
export interface ChangePasswordDto {
  currentPassword: string;
  newPassword: string;
  confirmPassword: string;
}
export interface RefreshTokenDto {
  accessToken: string;
  refreshToken: string;
}
