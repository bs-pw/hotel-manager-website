import axios from 'axios';
const API_URL = '/api';

export interface Hotel {
  id: number;
  name: string;
  checkInTime: string;
}

export const getHotels = async (): Promise<Hotel[]> => {
  const response = await axios.get<Hotel[]>(`${API_URL}/message`);
  return response.data;
};