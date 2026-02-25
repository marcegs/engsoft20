import apiClient from './apiClient';
import type { Ticket, CreateTicketRequest, UpdateTicketRequest, UpdateTicketStatusRequest, Comment, CreateCommentRequest } from '../types';

const client = apiClient.getClient();

export const ticketService = {
  // Get all tickets with filters
  getTickets: async (params?: {
    status?: string;
    priority?: string;
    categoryId?: number;
    page?: number;
    limit?: number;
  }) => {
    const response = await client.get<Ticket[]>('/tickets', { params });
    return response.data;
  },

  // Get single ticket
  getTicketById: async (id: number) => {
    const response = await client.get<Ticket>(`/tickets/${id}`);
    return response.data;
  },

  // Create new ticket
  createTicket: async (data: CreateTicketRequest) => {
    const response = await client.post<Ticket>('/tickets', data);
    return response.data;
  },

  // Update ticket (partial)
  updateTicket: async (id: number, data: UpdateTicketRequest) => {
    const response = await client.patch<Ticket>(`/tickets/${id}`, data);
    return response.data;
  },

  // Update ticket status
  updateTicketStatus: async (id: number, data: UpdateTicketStatusRequest) => {
    const response = await client.put<Ticket>(`/tickets/${id}/status`, data);
    return response.data;
  },

  // Get ticket comments
  getTicketComments: async (ticketId: number) => {
    const response = await client.get<Comment[]>(`/tickets/${ticketId}/comments`);
    return response.data;
  },

  // Add comment to ticket
  addCommentToTicket: async (ticketId: number, data: CreateCommentRequest) => {
    const response = await client.post<Comment>(`/tickets/${ticketId}/comments`, data);
    return response.data;
  },

  // Get ticket history
  getTicketHistory: async (ticketId: number) => {
    const response = await client.get(`/tickets/${ticketId}/history`);
    return response.data;
  },
};
