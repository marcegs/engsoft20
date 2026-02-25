import apiClient from './apiClient';
import type { Category } from '../types';

const client = apiClient.getClient();

export const categoryService = {
  // Get all categories
  getCategories: async (params?: { ativa?: boolean }) => {
    const response = await client.get<Category[]>('/categories', { params });
    return response.data;
  },

  // Get single category
  getCategoryById: async (id: number) => {
    const response = await client.get<Category>(`/categories/${id}`);
    return response.data;
  },

  // Create category
  createCategory: async (data: Omit<Category, 'id'>) => {
    const response = await client.post<Category>('/categories', data);
    return response.data;
  },

  // Update category
  updateCategory: async (id: number, data: Partial<Category>) => {
    const response = await client.patch<Category>(`/categories/${id}`, data);
    return response.data;
  },

  // Delete category
  deleteCategory: async (id: number) => {
    const response = await client.delete(`/categories/${id}`);
    return response.data;
  },
};
