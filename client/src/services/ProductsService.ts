import apiClient from '../utils/axios';
import type { Product } from '../types/entities.types';

export const getProducts = async (): Promise<Product[]> => {
  const response = await apiClient.get<Product[]>('/api/test/getproducts');
  return response.data;
};
