export interface ILoginResponse {
  accessToken: string;
  refreshToken: string;
  expiration: string;
}

export interface IRegisterRequest{
  fullName: string;
  email: string;
  userName: string;
  password: string;
}