import apiClient from './apiClient';
import type { User } from '../types';

const client = apiClient.getClient();

export const userService = {
  // Get all users
  getUsers: async (params?: { role?: string; page?: number; limit?: number }) => {
    const response = await client.get<User[]>('/users', { params });
    return response.data;
  },

  // Get single user
  getUserById: async (id: string) => {
    const response = await client.get<User>(`/users/${id}`);
    return response.data;
  },

  // Get current user profile
  getCurrentUser: async () => {
    const response = await client.get<User>('/users/me');
    return response.data;
  },

  // Update user
  updateUser: async (id: string, data: Partial<User>) => {
    const response = await client.patch<User>(`/users/${id}`, data);
    return response.data;
  },

  // Delete user (deactivate)
  deactivateUser: async (id: string) => {
    const response = await client.delete(`/users/${id}`);
    return response.data;
  },
};
