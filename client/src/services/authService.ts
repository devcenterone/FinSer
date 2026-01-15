import apiClient from '../utils/axios';
import type { LoginRequest, LoginResponse, User } from '../types/auth.types';

export const loginUser = async (credentials: LoginRequest): Promise<LoginResponse> => {
  const response = await apiClient.post<LoginResponse>('/api/auth/login', credentials);
  return response.data;
};

export const registerUser = async (data: any): Promise<any> => {
  const response = await apiClient.post('/api/auth/register', data);
  return response.data;
};

export const getCurrentUser = async (): Promise<User> => {
  const response = await apiClient.get<User>('/api/auth/profile');
  return response.data;
};
